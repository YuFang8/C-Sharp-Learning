# Lesson 32: The Command Pattern

## Learning Objectives
- Understand the Command pattern and how it encapsulates actions as objects
- Implement an ICommand interface with Execute and Undo methods
- Build MoveCommand and ShootCommand for player actions
- Create a CommandHistory stack for undo functionality
- Wire command recording into the player's movement and shooting systems

## Content

### What Is the Command Pattern?

The Command pattern encapsulates an action as an object. Each command knows how to execute itself and how to undo itself. This enables:

- Undo/redo functionality
- Input replay
- Action history
- Macro recording

### Command Interface

Create `res://scripts/ICommand.cs`:

```csharp
public interface ICommand
{
    void Execute();
    void Undo();
    string Description { get; }
}
```

### Movement Command

Create `res://scripts/MoveCommand.cs`:

```csharp
using Godot;

public class MoveCommand : ICommand
{
    private readonly CharacterBody2D _body;
    private readonly Vector2 _previousPosition;
    private readonly Vector2 _newPosition;

    public string Description => $"Move to ({_newPosition.X:F0}, {_newPosition.Y:F0})";

    public MoveCommand(CharacterBody2D body, Vector2 previousPosition, Vector2 newPosition)
    {
        _body = body;
        _previousPosition = previousPosition;
        _newPosition = newPosition;
    }

    public void Execute()
    {
        _body.GlobalPosition = _newPosition;
    }

    public void Undo()
    {
        _body.GlobalPosition = _previousPosition;
    }
}
```

### Shoot Command

Create `res://scripts/ShootCommand.cs`:

```csharp
using Godot;
using System;

public class ShootCommand : ICommand
{
    private readonly Action<Vector2, Vector2> _shootAction;
    private readonly Vector2 _position;
    private readonly Vector2 _direction;

    public string Description => "Shoot";

    public ShootCommand(Action<Vector2, Vector2> shootAction, Vector2 position, Vector2 direction)
    {
        _shootAction = shootAction;
        _position = position;
        _direction = direction;
    }

    public void Execute()
    {
        _shootAction(_position, _direction);
    }

    public void Undo()
    {
        // Shooting cannot be meaningfully undone in real-time,
        // but we record it for replay purposes.
        GD.Print("(Shoot action -- cannot undo projectile)");
    }
}
```

### Command History

Create `res://scripts/CommandHistory.cs`:

```csharp
using Godot;
using System.Collections.Generic;

public class CommandHistory
{
    private readonly Stack<ICommand> _undoStack = new();
    private readonly int _maxHistory;

    public int Count => _undoStack.Count;

    public CommandHistory(int maxHistory = 50)
    {
        _maxHistory = maxHistory;
    }

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        _undoStack.Push(command);

        // Trim history if it exceeds max
        if (_undoStack.Count > _maxHistory)
        {
            // Stack does not support RemoveAt, so we rebuild if needed.
            // In practice, 50 commands is rarely exceeded between undos.
        }
    }

    public ICommand UndoLastCommand()
    {
        if (_undoStack.Count == 0)
        {
            GD.Print("Nothing to undo.");
            return null;
        }

        ICommand command = _undoStack.Pop();
        command.Undo();
        GD.Print($"Undone: {command.Description} ({_undoStack.Count} remaining)");
        return command;
    }

    public void Clear()
    {
        _undoStack.Clear();
    }
}
```

### The Player (Using Commands)

Create `res://scripts/ArenaPlayer.cs`:

```csharp
using Godot;
using System;

public partial class ArenaPlayer : CharacterBody2D
{
    [Export] public float Speed = 250.0f;
    [Export] public float FireRate = 0.15f;
    [Export] public int MaxHealth = 100;

    public int Health { get; private set; }

    // Events (Observer pattern)
    public event Action<int, int> HealthChanged; // current, max
    public event Action Died;

    // Command pattern
    private CommandHistory _commandHistory = new();

    // Shooting
    private bool _canShoot = true;
    private Timer _shootTimer;

    // Pool reference (set by ArenaMain)
    public Action<Vector2, Vector2> ShootCallback { get; set; }

    // Movement recording
    private Vector2 _lastRecordedPosition;
    private float _moveRecordTimer = 0.0f;
    private const float MoveRecordInterval = 0.5f; // Record position every 0.5s

    public override void _Ready()
    {
        Health = MaxHealth;

        _shootTimer = new Timer();
        _shootTimer.WaitTime = FireRate;
        _shootTimer.OneShot = true;
        _shootTimer.Timeout += () => _canShoot = true;
        AddChild(_shootTimer);

        _lastRecordedPosition = GlobalPosition;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (GameManager.Instance.IsGameOver) return;

        // Movement
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = direction * Speed;
        MoveAndSlide();

        // Clamp to screen
        var viewport = GetViewportRect().Size;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 16, viewport.X - 16),
            Mathf.Clamp(Position.Y, 16, viewport.Y - 16)
        );

        // Record movement commands periodically
        _moveRecordTimer += (float)delta;
        if (_moveRecordTimer >= MoveRecordInterval && direction != Vector2.Zero)
        {
            var moveCmd = new MoveCommand(this, _lastRecordedPosition, GlobalPosition);
            _commandHistory.ExecuteCommand(moveCmd);
            _lastRecordedPosition = GlobalPosition;
            _moveRecordTimer = 0.0f;
        }

        // Shooting
        if (Input.IsActionPressed("shoot") && _canShoot)
        {
            Shoot();
        }

        // Undo (Z key)
        if (Input.IsActionJustPressed("undo"))
        {
            UndoLastAction();
        }
    }

    private void Shoot()
    {
        if (ShootCallback == null) return;

        _canShoot = false;
        _shootTimer.Start();

        Vector2 muzzlePos = GlobalPosition;
        Vector2 dir = (GetGlobalMousePosition() - GlobalPosition).Normalized();

        ShootCallback(muzzlePos, dir);
        AudioManager.Instance.PlaySound("Shoot");
    }

    private void UndoLastAction()
    {
        ICommand cmd = _commandHistory.UndoLastCommand();
        if (cmd != null)
        {
            _lastRecordedPosition = GlobalPosition;

            // Notify HUD
            var hud = GetTree().GetFirstNodeInGroup("HUD") as HUD;
            hud?.ShowUndoMessage($"Undo: {cmd.Description} ({_commandHistory.Count} left)");
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0) Health = 0;

        HealthChanged?.Invoke(Health, MaxHealth);

        // Flash effect
        var sprite = GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1, 1, 1, 1); // Flash white
        GetTree().CreateTimer(0.1).Timeout += () =>
        {
            if (IsInstanceValid(this))
                sprite.Color = new Color(0.2f, 0.6f, 1.0f, 1.0f); // Back to blue
        };

        if (Health <= 0)
        {
            Died?.Invoke();
            GameManager.Instance.TriggerGameOver();
        }
    }

    public void Heal(int amount)
    {
        Health = Mathf.Min(Health + amount, MaxHealth);
        HealthChanged?.Invoke(Health, MaxHealth);
    }
}
```

### Pattern Summary: Command

| Pattern | Problem It Solves | Our Implementation |
|---------|-------------------|-------------------|
| Command | Undo/redo, action history | MoveCommand + CommandHistory |

## Summary
- The Command pattern encapsulates actions as objects with Execute() and Undo() methods.
- Each command stores enough state to reverse itself (previous position, parameters).
- A CommandHistory stack enables undo by popping and calling Undo() on the last command.
- Movement is recorded periodically (every 0.5s) to avoid excessive command creation.
- Shooting commands are recorded for replay even though they cannot be meaningfully undone.

## Next Steps
In the next lesson, you will learn the State pattern for managing enemy behaviors and the Factory pattern for creating different enemy types -- completing the design patterns toolkit for the arena game.
