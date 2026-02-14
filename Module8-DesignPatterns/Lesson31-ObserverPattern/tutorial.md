# Lesson 31: The Observer Pattern

## Learning Objectives
- Understand the Observer pattern and why it promotes loose coupling
- Compare C# events with Godot signals and know when to use each
- Implement UI observers that react to game events automatically
- Build the Object Pool pattern for high-performance bullet management
- Use the pool pattern to avoid garbage collection spikes

## Content

### What Is the Observer Pattern?

The Observer pattern lets objects subscribe to events and get notified when something happens, without the event source knowing who is listening.

### C# Events vs Godot Signals

| Feature | C# Events | Godot Signals |
|---------|-----------|---------------|
| Syntax | `event Action<int> ScoreChanged` | `[Signal] delegate void ScoreChangedEventHandler(int score)` |
| Subscribe | `ScoreChanged += OnScoreChanged` | `Connect("ScoreChanged", ...)` |
| Emit | `ScoreChanged?.Invoke(score)` | `EmitSignal(SignalName.ScoreChanged, score)` |
| Cross-language | C# only | Works with GDScript too |

For this project, we use C# events in the GameManager (since everything is C#) and Godot signals on nodes (for scene tree integration).

### UI Observer: The HUD

The HUD subscribes to GameManager events and updates labels automatically.

Create `res://scripts/HUD.cs`:

```csharp
using Godot;

public partial class HUD : CanvasLayer
{
    private Label _scoreLabel;
    private Label _waveLabel;
    private Label _healthLabel;
    private Label _gameOverLabel;
    private Label _undoLabel;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("ScoreLabel");
        _waveLabel = GetNode<Label>("WaveLabel");
        _healthLabel = GetNode<Label>("HealthLabel");
        _gameOverLabel = GetNode<Label>("GameOverLabel");
        _undoLabel = GetNode<Label>("UndoLabel");

        _gameOverLabel.Visible = false;
        _undoLabel.Visible = false;

        // Subscribe to GameManager events (Observer pattern)
        GameManager.Instance.ScoreChanged += OnScoreChanged;
        GameManager.Instance.WaveChanged += OnWaveChanged;
        GameManager.Instance.GameOverTriggered += OnGameOver;
    }

    private void OnScoreChanged(int newScore)
    {
        _scoreLabel.Text = $"Score: {newScore}";
    }

    private void OnWaveChanged(int newWave)
    {
        _waveLabel.Text = $"Wave: {newWave}";
    }

    public void UpdateHealth(int current, int max)
    {
        _healthLabel.Text = $"HP: {current}/{max}";
    }

    private void OnGameOver()
    {
        _gameOverLabel.Text = $"GAME OVER -- Score: {GameManager.Instance.Score}";
        _gameOverLabel.Visible = true;
    }

    public void ShowUndoMessage(string message)
    {
        _undoLabel.Text = message;
        _undoLabel.Visible = true;

        // Hide after 2 seconds
        var tween = CreateTween();
        tween.TweenInterval(2.0);
        tween.TweenCallback(Callable.From(() => _undoLabel.Visible = false));
    }
}
```

The HUD never directly accesses the player or enemies. It only reacts to events. This is the Observer pattern in action -- the HUD is decoupled from the game logic.

### The Object Pool Pattern

#### What Is Object Pooling?

Instead of calling `new`/`Instantiate()` and `QueueFree()` every frame, you pre-create a pool of objects, activate them when needed, and deactivate them when done. This avoids garbage collection spikes and improves performance.

#### When to Use It

- Bullets (created and destroyed very frequently)
- Enemies (spawned in waves)
- Particles and effects
- Any object created/destroyed more than a few times per second

#### Generic Object Pool

Create `res://scripts/ObjectPool.cs`:

```csharp
using Godot;
using System.Collections.Generic;

public partial class ObjectPool<T> where T : Node2D
{
    private readonly PackedScene _scene;
    private readonly Node _parent;
    private readonly Queue<T> _available = new();
    private readonly List<T> _allInstances = new();

    public ObjectPool(PackedScene scene, Node parent, int initialSize)
    {
        _scene = scene;
        _parent = parent;

        // Pre-create instances
        for (int i = 0; i < initialSize; i++)
        {
            T instance = CreateInstance();
            Deactivate(instance);
            _available.Enqueue(instance);
        }

        GD.Print($"Pool created with {initialSize} instances of {typeof(T).Name}");
    }

    public T Get()
    {
        T instance;

        if (_available.Count > 0)
        {
            instance = _available.Dequeue();
        }
        else
        {
            // Pool exhausted -- create a new one
            instance = CreateInstance();
            GD.Print($"Pool expanded: new {typeof(T).Name} created");
        }

        Activate(instance);
        return instance;
    }

    public void Return(T instance)
    {
        Deactivate(instance);
        _available.Enqueue(instance);
    }

    public int AvailableCount => _available.Count;
    public int TotalCount => _allInstances.Count;

    private T CreateInstance()
    {
        T instance = _scene.Instantiate<T>();
        _parent.AddChild(instance);
        _allInstances.Add(instance);
        return instance;
    }

    private void Activate(Node2D instance)
    {
        instance.Visible = true;
        instance.ProcessMode = Node.ProcessModeEnum.Inherit;

        // Re-enable collision
        instance.SetDeferred("monitoring", true);
        instance.SetDeferred("monitorable", true);
    }

    private void Deactivate(Node2D instance)
    {
        instance.Visible = false;
        instance.ProcessMode = Node.ProcessModeEnum.Disabled;
        instance.Position = new Vector2(-9999, -9999);

        // Disable collision
        instance.SetDeferred("monitoring", false);
        instance.SetDeferred("monitorable", false);
    }
}
```

#### Using the Bullet Pool

Instead of:

```csharp
// BAD: Creates garbage every shot
var bullet = BulletScene.Instantiate<Bullet>();
GetTree().Root.AddChild(bullet);
// ... later ...
bullet.QueueFree(); // Creates garbage
```

We do:

```csharp
// GOOD: Reuses existing instances
var bullet = _bulletPool.Get();
bullet.Position = muzzlePosition;
bullet.Activate(direction);
// ... later, when bullet hits or expires ...
_bulletPool.Return(bullet);
```

### The Bullet (Pooled)

Create `res://scripts/Bullet.cs`:

```csharp
using Godot;
using System;

public partial class Bullet : Area2D
{
    [Export] public float Speed = 800.0f;
    [Export] public int Damage = 10;

    public Vector2 Direction = Vector2.Right;

    // Event to notify the pool manager
    public event Action<Bullet> Expired;

    private float _lifetime = 3.0f;
    private float _timer = 0.0f;
    private bool _active = false;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public void Activate(Vector2 position, Vector2 direction)
    {
        GlobalPosition = position;
        Direction = direction;
        Rotation = direction.Angle();
        _timer = 0.0f;
        _active = true;
    }

    public override void _Process(double delta)
    {
        if (!_active) return;

        Position += Direction * Speed * (float)delta;

        _timer += (float)delta;
        if (_timer >= _lifetime)
        {
            Deactivate();
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!_active) return;

        if (body.HasMethod("TakeDamage"))
        {
            body.Call("TakeDamage", Damage);
        }

        Deactivate();
    }

    private void Deactivate()
    {
        _active = false;
        Expired?.Invoke(this);
    }
}
```

### Pattern Summary: Observer and Object Pool

| Pattern | Problem It Solves | Our Implementation |
|---------|-------------------|-------------------|
| Observer | Loose coupling between systems | C# events for score, health, death |
| Object Pool | Performance from frequent spawning | Bullet pool with Get/Return |

## Summary
- The Observer pattern decouples event producers from consumers using events and signals.
- C# events (`event Action<T>`) are ideal for pure C# systems; Godot signals work cross-language.
- The HUD subscribes to GameManager events and updates UI automatically.
- The Object Pool pre-creates reusable instances to avoid runtime allocation and garbage collection.
- Pool objects are activated/deactivated rather than created/destroyed.

## Next Steps
In the next lesson, you will learn the Command pattern for encapsulating player actions as objects, enabling undo/redo functionality and action replay.
