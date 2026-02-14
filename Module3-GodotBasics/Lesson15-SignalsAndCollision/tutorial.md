# Lesson 15: Signals and Collision

## Overview

Signals are Godot's event system. They let nodes communicate with each other without
tight coupling. In this lesson, you will learn about built-in signals, custom signals,
and how to use collision detection to create a simple pickup system.

---

## 15.1 What Are Signals?

Think of signals like a public announcement system:

- A node **emits** a signal (makes an announcement)
- Other nodes **connect** to that signal (listen for the announcement)
- When the signal fires, connected nodes run a callback method

This is the **Observer pattern** applied to game development. The emitting node does
not need to know who is listening, and listeners do not need to know the internals
of the emitter.

### Real-World Analogy

Imagine a doorbell:
- The doorbell button is the **emitter** (it broadcasts "someone is at the door")
- The chime inside the house is the **receiver** (it plays a sound when triggered)
- The wire between them is the **connection**

The button does not know or care what happens when it is pressed. The chime does not
know who pressed the button. They communicate through a simple signal.

---

## 15.2 Built-In Signals

Many Godot nodes come with pre-defined signals. Here are the most commonly used ones:

### Physics Body Signals

| Signal | Emitted By | When |
|--------|-----------|------|
| `body_entered(Node2D body)` | Area2D, RigidBody2D | A physics body enters the area/body |
| `body_exited(Node2D body)` | Area2D, RigidBody2D | A physics body exits the area/body |
| `area_entered(Area2D area)` | Area2D | Another Area2D enters this area |
| `area_exited(Area2D area)` | Area2D | Another Area2D exits this area |

### UI Signals

| Signal | Emitted By | When |
|--------|-----------|------|
| `pressed()` | Button | The button is clicked |
| `text_changed(string text)` | LineEdit | Text in the field changes |
| `value_changed(float value)` | Slider, SpinBox | The value changes |

### Timer Signals

| Signal | Emitted By | When |
|--------|-----------|------|
| `timeout()` | Timer | The timer reaches zero |

### Node Lifecycle Signals

| Signal | Emitted By | When |
|--------|-----------|------|
| `ready()` | Node | The node has entered the scene tree |
| `tree_exited()` | Node | The node has been removed from the scene tree |

---

## 15.3 Connecting Signals in Code

There are two ways to connect signals: through the editor or through code. We will
focus on the **code approach** because it is more flexible and easier to maintain.

### C# Event Syntax (Recommended)

In Godot C#, built-in signals are exposed as C# events using the `+=` operator:

```csharp
public override void _Ready()
{
    // Get a reference to the Area2D child node
    var hitBox = GetNode<Area2D>("HitBox");

    // Connect the AreaEntered signal to our handler method
    hitBox.AreaEntered += OnHitBoxAreaEntered;
}

// This method runs whenever an Area2D enters our HitBox
private void OnHitBoxAreaEntered(Area2D area)
{
    GD.Print($"Something entered: {area.Name}");
}
```

### Disconnecting Signals

You can also disconnect when needed:

```csharp
hitBox.AreaEntered -= OnHitBoxAreaEntered;
```

### Connecting with the Connect Method (Alternative)

For custom signals or when you need more control:

```csharp
node.Connect("MyCustomSignal", new Callable(this, nameof(OnMyCustomSignal)));
```

---

## 15.4 Custom Signals

You can define your own signals using the `[Signal]` attribute:

```csharp
public partial class Player : CharacterBody2D
{
    // Define a custom signal that passes the new health value
    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    // Define a signal with no parameters
    [Signal]
    public delegate void DiedEventHandler();

    private int _health = 100;

    public void TakeDamage(int damage)
    {
        _health -= damage;

        // Emit the signal -- all connected listeners will be notified
        EmitSignal(SignalName.HealthChanged, _health);

        if (_health <= 0)
        {
            EmitSignal(SignalName.Died);
        }
    }
}
```

### Signal Naming Convention

- The delegate name must end with `EventHandler`
- The signal name in Godot is the delegate name minus "EventHandler"
- `HealthChangedEventHandler` becomes signal `HealthChanged`
- `DiedEventHandler` becomes signal `Died`

### Connecting to Custom Signals

From another node (e.g., a UI script):

```csharp
public override void _Ready()
{
    var player = GetNode<CharacterBody2D>("/root/Main/Player");

    // Connect using the Connect method for custom signals
    player.Connect("HealthChanged", new Callable(this, nameof(OnHealthChanged)));
    player.Connect("Died", new Callable(this, nameof(OnPlayerDied)));
}

private void OnHealthChanged(int newHealth)
{
    GD.Print($"Player health is now: {newHealth}");
}

private void OnPlayerDied()
{
    GD.Print("Player has died!");
}
```

---

## 15.5 Collision Layers and Masks

Godot uses a **layer/mask** system to control which objects can detect each other.
Every physics body and Area2D has:

- **Collision Layer**: Which layer(s) this object **exists on** (what it IS)
- **Collision Mask**: Which layer(s) this object **scans for** (what it DETECTS)

### How It Works

Think of layers as "teams" and masks as "who you can see":

```
Layer 1: Player
Layer 2: Enemies
Layer 3: Pickups
Layer 4: Walls
```

| Object | Layer (it IS on) | Mask (it DETECTS) | Result |
|--------|-----------------|-------------------|--------|
| Player | 1 | 2, 3, 4 | Player collides with enemies, pickups, and walls |
| Enemy | 2 | 1, 4 | Enemy collides with player and walls |
| Pickup | 3 | 1 | Pickup detects player only |
| Wall | 4 | (none needed) | Wall is detected but does not detect others |

### Setting Layers in the Inspector

1. Select a CollisionShape2D's parent (e.g., CharacterBody2D or Area2D)
2. In the Inspector, expand **Collision**
3. Click the **Layer** squares to toggle which layers the object is on
4. Click the **Mask** squares to toggle which layers the object detects

### Setting Layers in Code

```csharp
// Set collision layer (bit 1 = layer 1)
CollisionLayer = 1;   // Layer 1 only

// Set collision mask (bits 2 and 3 = layers 2 and 3)
CollisionMask = 6;    // Binary: 110 = layers 2 and 3

// Or use helper methods
SetCollisionLayerValue(1, true);   // Enable layer 1
SetCollisionMaskValue(2, true);    // Detect layer 2
SetCollisionMaskValue(3, true);    // Detect layer 3
```

---

## 15.6 Area2D for Triggers

Area2D nodes detect when other physics bodies or areas enter them, but they do not
block movement. This makes them perfect for:

- Pickups (coins, health items)
- Damage zones (lava, spikes)
- Trigger zones (start a cutscene when the player walks here)
- Detection ranges (enemy sees the player)

### Setting Up an Area2D

Every Area2D needs a CollisionShape2D child to define its detection region:

```
Pickup (Area2D)
  +-- CollisionShape2D    <- defines the detection area
  +-- ColorRect           <- visual representation
```

The CollisionShape2D needs a **Shape** resource. For rectangles, use
**RectangleShape2D**:

1. Select the CollisionShape2D
2. In the Inspector, click the **Shape** dropdown
3. Select **New RectangleShape2D**
4. Set the size (e.g., 16x16)

---

## 15.7 Practical Example: Player Collecting Pickups

Let's build a complete example where a player moves around and collects pickup items.

### Scene Structure

```
Main (Node2D)
  +-- Player (CharacterBody2D)       <- Layer 1
  |     +-- CollisionShape2D         <- RectangleShape2D (16x16)
  |     +-- ColorRect                <- Blue, 32x32, centered
  +-- Pickup1 (Area2D)               <- Layer 3, Mask 1
  |     +-- CollisionShape2D         <- RectangleShape2D (8x8)
  |     +-- ColorRect                <- Yellow, 16x16, centered
  +-- Pickup2 (Area2D)
  |     +-- CollisionShape2D
  |     +-- ColorRect
  +-- ScoreLabel (Label)
```

### Player Script

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed = 300.0f;

    [Export]
    public int Health = 100;

    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    [Signal]
    public delegate void DiedEventHandler();

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        Velocity = direction * Speed;
        MoveAndSlide();
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        GD.Print($"Took {damage} damage! Health: {Health}");
        EmitSignal(SignalName.HealthChanged, Health);

        if (Health <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        Health = Mathf.Min(Health + amount, 100);
        GD.Print($"Healed {amount}! Health: {Health}");
        EmitSignal(SignalName.HealthChanged, Health);
    }

    private void Die()
    {
        GD.Print("Player died!");
        EmitSignal(SignalName.Died);
    }
}
```

### Pickup Script

```csharp
using Godot;

public partial class Pickup : Area2D
{
    [Signal]
    public delegate void CollectedEventHandler();

    public override void _Ready()
    {
        // Connect the body_entered signal
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            GD.Print($"Pickup collected: {Name}");
            EmitSignal(SignalName.Collected);
            QueueFree();  // Remove the pickup from the scene
        }
    }
}
```

### Key Points

1. The **Player** is a `CharacterBody2D` so it interacts with physics
2. The **Pickup** is an `Area2D` so it detects bodies without blocking them
3. When a `CharacterBody2D` enters the `Area2D`, the `BodyEntered` signal fires
4. We check if the body is a `Player` using `is` pattern matching
5. `QueueFree()` safely removes the pickup node at the end of the frame

---

## 15.8 Groups

Groups are a way to tag nodes. Any node can belong to zero or more groups. Groups
are useful for identifying types of nodes:

```csharp
// Add a node to a group (in _Ready or the editor)
AddToGroup("enemies");
AddToGroup("damageable");

// Check if a node is in a group
if (body.IsInGroup("player"))
{
    GD.Print("The player touched me!");
}

// Get all nodes in a group
var enemies = GetTree().GetNodesInGroup("enemies");
foreach (Node enemy in enemies)
{
    GD.Print(enemy.Name);
}

// Get the first node in a group
var player = GetTree().GetFirstNodeInGroup("player") as CharacterBody2D;
```

You can also add nodes to groups in the editor:
1. Select a node
2. Click the **Node** tab (next to Inspector)
3. Click the **Groups** tab
4. Type a group name and click **Add**

---

## Summary

Key takeaways:

1. **Signals** are Godot's event system -- emitters broadcast, receivers listen
2. Built-in signals cover physics, UI, and node lifecycle events
3. **Custom signals** use `[Signal]` delegate attributes and `EmitSignal()`
4. **Collision layers/masks** control which objects can interact
5. **Area2D** nodes detect overlaps without blocking movement -- ideal for pickups and triggers
6. **Groups** let you tag and find nodes by category
7. Always connect signals in `_Ready()` and use typed references

Next up: Module 4, Lesson 16 -- Movement patterns for platformers and top-down games.
