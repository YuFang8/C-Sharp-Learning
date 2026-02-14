# Lesson 28: Shooter Game -- Enemy AI and Combat Systems

## Learning Objectives
- Create chase-AI enemies that follow the player using `GetFirstNodeInGroup()`
- Implement a `TakeDamage()` method for a health and damage system
- Use `IsInstanceValid()` for null-safe node references
- Create visual damage feedback with color flash effects
- Declare signals with parameters (`DiedEventHandler(int scoreValue)`)
- Use `CreateTimer()` for delayed visual effects

## Content

In this lesson, you will create the enemy scene with chase AI, implement health and damage systems, and add visual feedback when enemies take damage. The enemy will chase the player across the screen and die when its health reaches zero.

---

### Step 6: Create the Enemy Scene

Enemies are **CharacterBody2D** nodes that chase the player.

1. Create a new scene with a **CharacterBody2D** root. Rename to `Enemy`.
2. Set physics layers:
   - **Collision Layer**: 2 (enemies)
   - **Collision Mask**: 1 (player)
3. Add a **CollisionShape2D** child:
   - Shape: **RectangleShape2D**, size `28 x 28`.
4. Add a **ColorRect** child. Rename to `Sprite`.
   - Offsets: `left=-14, top=-14, right=14, bottom=14`.
   - Color: red `Color(1, 0.2, 0.2, 1)`.
5. Save as `res://scenes/Enemy.tscn`.

Scene tree:
```
Enemy (CharacterBody2D) [Layer: 2, Mask: 1]
  +-- CollisionShape2D    -- 28x28 shape
  +-- Sprite (ColorRect)  -- 28x28 red square
```

---

### Step 7: Enemy Script

1. Attach a script to Enemy, save as `res://scripts/Enemy.cs`.
2. Replace contents with:

```csharp
using Godot;

public partial class Enemy : CharacterBody2D
{
    [Export] public float Speed = 80.0f;
    [Export] public int Health = 30;
    [Export] public int ScoreValue = 100;

    [Signal]
    public delegate void DiedEventHandler(int scoreValue);

    private Node2D _player;

    public override void _Ready()
    {
        _player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_player == null || !IsInstanceValid(_player))
            return;

        // Move toward player
        Vector2 direction = (_player.GlobalPosition - GlobalPosition).Normalized();
        Velocity = direction * Speed;
        MoveAndSlide();
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        GD.Print($"{Name} took {damage} damage! HP: {Health}");

        // Flash red briefly
        var sprite = GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1, 0, 0, 1);

        // Reset color after short delay
        GetTree().CreateTimer(0.1).Timeout += () =>
        {
            if (IsInstanceValid(this))
                sprite.Color = new Color(1, 0.2f, 0.2f, 1);
        };

        if (Health <= 0)
        {
            EmitSignal(SignalName.Died, ScoreValue);
            QueueFree();
        }
    }
}
```

### Key Concepts Explained

**`GetTree().GetFirstNodeInGroup("Player") as Node2D`**
This finds the first node in the "Player" group and casts it to `Node2D`. The `as` keyword returns `null` if the cast fails, rather than throwing an exception.

**`IsInstanceValid(_player)`**
Always check if a referenced node is still valid before using it. If the player dies and is freed, the `_player` reference becomes invalid. Without this check, accessing `_player.GlobalPosition` would crash.

**Chase AI**
```csharp
Vector2 direction = (_player.GlobalPosition - GlobalPosition).Normalized();
Velocity = direction * Speed;
```
Every physics frame, the enemy recalculates the direction to the player and moves toward them. This creates a simple but effective chase behavior.

**Damage Flash Effect**
When hit, the sprite turns fully red (`Color(1, 0, 0, 1)`), then after 0.1 seconds, returns to its normal red tint. The `IsInstanceValid(this)` check prevents errors if the enemy is destroyed during the flash delay.

**`Died` Signal with Parameter**
```csharp
public delegate void DiedEventHandler(int scoreValue);
```
This signal includes the enemy's score value as a parameter, so the GameManager knows how many points to award.

---

## Summary
- Enemies use `GetFirstNodeInGroup()` to find the player and chase them every physics frame.
- `IsInstanceValid()` prevents crashes when referencing nodes that may have been freed.
- The `TakeDamage()` method provides a standardized damage interface that works with the bullet's duck-typing system.
- `CreateTimer()` creates short-lived timers for visual effects like damage flashing.
- Signals with parameters (`DiedEventHandler(int scoreValue)`) pass data to listeners when the enemy dies.

## Next Steps
In the next lesson, you will create the Main scene with wave-based spawning, UI elements for score and wave tracking, and connect everything together for the complete shooter game.
