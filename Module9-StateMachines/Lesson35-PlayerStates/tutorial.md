# Lesson 35: Player State Machine

## Learning Objectives
- Implement four concrete player states: Idle, Run, Jump, Attack
- Use constructor injection to pass dependencies to state classes
- Understand transition logic and priority ordering with early return
- Create dynamic hitboxes for attack states
- Wire states into a CharacterBody2D Player script
- Debug state machines with visible labels and console output

## Content

### Player States Overview

The player has four states, each with specific transitions:

| From | To | Condition |
|------|-----|-----------|
| Idle | Run | Movement input detected |
| Idle | Jump | Jump action pressed |
| Idle | Attack | Attack action pressed |
| Run | Idle | No movement input |
| Run | Jump | Jump action pressed |
| Run | Attack | Attack action pressed |
| Jump | Idle | Jump timer expires, no input |
| Jump | Run | Jump timer expires, movement input |
| Attack | Idle | Attack timer expires, no input |
| Attack | Run | Attack timer expires, movement input |

### IdleState

Create `res://scripts/PlayerStates/IdleState.cs`:

```csharp
using Godot;

public class PlayerIdleState : IState
{
    private readonly Player _player;
    private readonly StateMachine _stateMachine;

    public PlayerIdleState(Player player, StateMachine stateMachine)
    {
        _player = player;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _player.Velocity = Vector2.Zero;

        // Visual feedback: normal blue color
        var sprite = _player.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(0.2f, 0.6f, 1.0f, 1.0f);
    }

    public void Exit() { }

    public void Update(double delta)
    {
        if (Input.IsActionJustPressed("attack"))
        {
            _stateMachine.TransitionTo("Attack");
            return;
        }

        if (Input.IsActionJustPressed("jump"))
        {
            _stateMachine.TransitionTo("Jump");
            return;
        }

        Vector2 direction = Input.GetVector(
            "move_left", "move_right", "move_up", "move_down");
        if (direction != Vector2.Zero)
        {
            _stateMachine.TransitionTo("Run");
        }
    }

    public void PhysicsUpdate(double delta)
    {
        _player.MoveAndSlide();
    }
}
```

#### Key Concepts: Constructor Injection

```csharp
public PlayerIdleState(Player player, StateMachine stateMachine)
```
Each state receives references to the player (for accessing movement, sprites, etc.) and the state machine (for triggering transitions). This is **dependency injection** -- the state does not find these objects itself; they are provided.

The `readonly` keyword prevents accidental reassignment after construction.

### RunState

Create `res://scripts/PlayerStates/RunState.cs`:

```csharp
using Godot;

public class PlayerRunState : IState
{
    private readonly Player _player;
    private readonly StateMachine _stateMachine;

    public PlayerRunState(Player player, StateMachine stateMachine)
    {
        _player = player;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        var sprite = _player.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(0.3f, 0.7f, 1.0f, 1.0f); // Brighter blue
    }

    public void Exit() { }

    public void Update(double delta)
    {
        if (Input.IsActionJustPressed("attack"))
        {
            _stateMachine.TransitionTo("Attack");
            return;
        }

        if (Input.IsActionJustPressed("jump"))
        {
            _stateMachine.TransitionTo("Jump");
            return;
        }

        Vector2 direction = Input.GetVector(
            "move_left", "move_right", "move_up", "move_down");
        if (direction == Vector2.Zero)
        {
            _stateMachine.TransitionTo("Idle");
        }
    }

    public void PhysicsUpdate(double delta)
    {
        Vector2 direction = Input.GetVector(
            "move_left", "move_right", "move_up", "move_down");
        _player.Velocity = direction * _player.Speed;
        _player.MoveAndSlide();
    }
}
```

### JumpState

Create `res://scripts/PlayerStates/JumpState.cs`:

```csharp
using Godot;

public class PlayerJumpState : IState
{
    private readonly Player _player;
    private readonly StateMachine _stateMachine;

    private float _jumpTimer;
    private float _jumpDuration = 0.4f;
    private Vector2 _moveDirection;

    public PlayerJumpState(Player player, StateMachine stateMachine)
    {
        _player = player;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _jumpTimer = 0.0f;
        _moveDirection = Input.GetVector(
            "move_left", "move_right", "move_up", "move_down");

        var sprite = _player.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(0.0f, 1.0f, 1.0f, 1.0f); // Cyan

        // Scale tween to simulate vertical jump
        var tween = _player.CreateTween();
        tween.TweenProperty(_player, "scale",
            new Vector2(1.3f, 1.3f), _jumpDuration * 0.5f);
        tween.TweenProperty(_player, "scale",
            new Vector2(1.0f, 1.0f), _jumpDuration * 0.5f);
    }

    public void Exit()
    {
        _player.Scale = Vector2.One;
    }

    public void Update(double delta)
    {
        _jumpTimer += (float)delta;

        if (_jumpTimer >= _jumpDuration)
        {
            Vector2 direction = Input.GetVector(
                "move_left", "move_right", "move_up", "move_down");
            _stateMachine.TransitionTo(
                direction != Vector2.Zero ? "Run" : "Idle");
        }
    }

    public void PhysicsUpdate(double delta)
    {
        _player.Velocity = _moveDirection * _player.Speed * 1.5f;
        _player.MoveAndSlide();
    }
}
```

#### Key Concepts for JumpState

**Capturing direction on Enter** -- We capture the movement direction at the moment of the jump. During the jump, the player continues in that direction.

**Tween for visual feedback** -- Since this is a top-down 2D game, we scale the player up and back down to simulate rising and falling. Chained tweens play in sequence.

**Timer-based state duration** -- The jump lasts exactly `_jumpDuration` seconds. When the timer expires, we check input to decide the next state.

### AttackState

Create `res://scripts/PlayerStates/AttackState.cs`:

```csharp
using Godot;

public class PlayerAttackState : IState
{
    private readonly Player _player;
    private readonly StateMachine _stateMachine;

    private float _attackTimer;
    private float _attackDuration = 0.3f;
    private Area2D _hitbox;

    public PlayerAttackState(Player player, StateMachine stateMachine)
    {
        _player = player;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _attackTimer = 0.0f;

        var sprite = _player.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1.0f, 1.0f, 1.0f, 1.0f); // White flash

        _player.Velocity = Vector2.Zero;

        // Create temporary attack hitbox
        _hitbox = new Area2D();
        _hitbox.CollisionLayer = 0;
        _hitbox.CollisionMask = 2; // Detect enemies

        var shape = new CollisionShape2D();
        var rect = new RectangleShape2D();
        rect.Size = new Vector2(40, 30);
        shape.Shape = rect;
        shape.Position = new Vector2(30, 0);
        _hitbox.AddChild(shape);

        // Visual indicator
        var attackVisual = new ColorRect();
        attackVisual.OffsetLeft = 10;
        attackVisual.OffsetTop = -15;
        attackVisual.OffsetRight = 50;
        attackVisual.OffsetBottom = 15;
        attackVisual.Color = new Color(1.0f, 1.0f, 0.5f, 0.7f);
        _hitbox.AddChild(attackVisual);

        _hitbox.BodyEntered += OnAttackBodyEntered;
        _player.AddChild(_hitbox);
    }

    public void Exit()
    {
        if (_hitbox != null && GodotObject.IsInstanceValid(_hitbox))
        {
            _hitbox.QueueFree();
            _hitbox = null;
        }
    }

    public void Update(double delta)
    {
        _attackTimer += (float)delta;

        if (_attackTimer >= _attackDuration)
        {
            Vector2 direction = Input.GetVector(
                "move_left", "move_right", "move_up", "move_down");
            _stateMachine.TransitionTo(
                direction != Vector2.Zero ? "Run" : "Idle");
        }
    }

    public void PhysicsUpdate(double delta)
    {
        _player.MoveAndSlide();
    }

    private void OnAttackBodyEntered(Node2D body)
    {
        if (body.HasMethod("TakeDamage"))
        {
            body.Call("TakeDamage", 20);
            GD.Print($"Player attacked {body.Name} for 20 damage!");
        }
    }
}
```

#### Key Concepts for AttackState

**Dynamic hitbox creation** -- The attack creates a temporary `Area2D` with a `CollisionShape2D` in `Enter()` and removes it in `Exit()`. The hitbox only exists while the attack state is active.

**`GodotObject.IsInstanceValid()`** -- Before calling `QueueFree()` on the hitbox in `Exit()`, we check if it is still valid.

**Movement stops during attack** -- Setting velocity to zero in Enter() means the player is locked in place during the attack.

### Wiring Into the Player CharacterBody2D

Create `res://scripts/Player.cs`:

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200.0f;
    [Export] public int Health = 100;

    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    [Signal]
    public delegate void DiedEventHandler();

    private StateMachine _stateMachine;
    private Label _stateLabel;

    public override void _Ready()
    {
        // Create the state machine and add as child node
        _stateMachine = new StateMachine();
        AddChild(_stateMachine);

        // Register all states
        _stateMachine.AddState("Idle",
            new PlayerIdleState(this, _stateMachine));
        _stateMachine.AddState("Run",
            new PlayerRunState(this, _stateMachine));
        _stateMachine.AddState("Jump",
            new PlayerJumpState(this, _stateMachine));
        _stateMachine.AddState("Attack",
            new PlayerAttackState(this, _stateMachine));

        // Start in Idle
        _stateMachine.SetInitialState("Idle");

        // Debug label to show current state
        _stateLabel = new Label();
        _stateLabel.Position = new Vector2(-30, -40);
        _stateLabel.AddThemeColorOverride("font_color",
            new Color(1, 1, 1, 1));
        AddChild(_stateLabel);
    }

    public override void _Process(double delta)
    {
        _stateLabel.Text = _stateMachine.CurrentStateName;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        EmitSignal(SignalName.HealthChanged, Health);

        // Brief red flash
        var sprite = GetNode<ColorRect>("Sprite");
        var originalColor = sprite.Color;
        sprite.Color = new Color(1, 0, 0, 1);
        GetTree().CreateTimer(0.15).Timeout += () =>
        {
            if (IsInstanceValid(this))
                sprite.Color = originalColor;
        };

        if (Health <= 0)
        {
            EmitSignal(SignalName.Died);
            QueueFree();
        }
    }
}
```

#### Key Concepts

**State machine as a child node** -- Because `StateMachine` extends `Node`, adding it as a child means Godot will automatically call its `_Process()` and `_PhysicsProcess()` methods.

**The player does not contain movement logic** -- All movement logic lives in the states. The player only provides shared data (`Speed`, `Health`) and shared methods (`TakeDamage`).

### Transition Priority

In each state's `Update()` method, transitions are checked in order using `return` statements:

```csharp
if (Input.IsActionJustPressed("attack"))
{
    _stateMachine.TransitionTo("Attack");
    return;  // Stop checking further transitions
}

if (Input.IsActionJustPressed("jump"))
{
    _stateMachine.TransitionTo("Jump");
    return;  // Stop checking further transitions
}
```

The `return` after each transition prevents multiple transitions in the same frame. The order determines priority: attack takes priority over jump, which takes priority over movement.

### Debugging States

**State Label** -- A Label node displays the current state name above the character.

**Console Output** -- `StateMachine.TransitionTo()` prints every transition:
```
[StateMachine] Initial state: Idle
[StateMachine] Transitioned to: Run
[StateMachine] Transitioned to: Jump
[StateMachine] Transitioned to: Idle
```

**Visual Color Feedback** -- Each state changes the character's color on `Enter()`:
- **Idle**: Blue `(0.2, 0.6, 1.0)`
- **Run**: Brighter blue `(0.3, 0.7, 1.0)`
- **Jump**: Cyan `(0.0, 1.0, 1.0)`
- **Attack**: White `(1.0, 1.0, 1.0)`

### Creating the Player Scene

1. Create a new scene with **CharacterBody2D** root. Name it `Player`.
2. Add to group `Player`.
3. Collision Layer: 1 (player), Collision Mask: 2 (enemies).
4. Add **CollisionShape2D** child: RectangleShape2D, size 32x32.
5. Add **ColorRect** child named `Sprite`: offsets -16/-16/16/16, blue color.
6. Attach `res://scripts/Player.cs` to the root node.
7. Save as `res://scenes/Player.tscn`.

## Summary
- Each player state is a self-contained class with its own Enter, Exit, Update, and PhysicsUpdate logic.
- Constructor injection provides states with references to the player and state machine.
- Transition priority is controlled by the order of checks with early `return` statements.
- Dynamic hitboxes can be created in Enter() and destroyed in Exit() for temporary effects.
- Debug labels and console output make state transitions easy to trace.
- The Player script delegates all behavior to its state machine.

## Next Steps
In the next lesson, you will implement enemy AI using the same state machine system, with Patrol, Chase, and Attack states that create intelligent enemy behavior.
