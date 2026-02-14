# Lesson 16: Movement Patterns

## Overview

Movement is fundamental to any 2D game. This lesson covers the two most common
movement styles: **platform** (side-scrolling with gravity) and **top-down**
(8-directional). You will learn about the different physics body types, how gravity
works, jumping mechanics, and how to use Godot's built-in movement methods.

---

## 16.1 Physics Body Types: When to Use Which

Godot offers three physics body types for 2D. Choosing the right one is critical:

### CharacterBody2D

**Use for**: Player characters, NPCs, enemies -- anything you control directly.

- You write the movement code manually
- You decide exactly how it moves
- Has `MoveAndSlide()` for automatic collision response
- Can detect `IsOnFloor()`, `IsOnWall()`, `IsOnCeiling()`
- Does NOT respond to physics forces automatically

```csharp
public partial class Player : CharacterBody2D
{
    public override void _PhysicsProcess(double delta)
    {
        // You manually apply gravity, input, etc.
        Velocity = new Vector2(100, 0);
        MoveAndSlide();  // Handles collisions for you
    }
}
```

### RigidBody2D

**Use for**: Objects that should obey physics -- crates, balls, ragdolls, projectiles.

- The physics engine moves it automatically
- Responds to gravity, forces, and collisions
- You apply forces rather than setting velocity directly
- Less predictable, more "realistic" feel

```csharp
public partial class Crate : RigidBody2D
{
    public override void _Ready()
    {
        // Apply an impulse (one-time push)
        ApplyImpulse(new Vector2(200, -300));
    }
}
```

### Area2D

**Use for**: Detection zones that do not block movement -- triggers, pickups, damage zones.

- Does NOT collide or block other bodies
- Only detects overlaps (BodyEntered/AreaEntered signals)
- No movement methods

### Quick Reference

| Feature | CharacterBody2D | RigidBody2D | Area2D |
|---------|-----------------|-------------|--------|
| Blocks other bodies | Yes | Yes | No |
| Manual movement | Yes (MoveAndSlide) | No (use forces) | No |
| Physics-driven | No | Yes | No |
| Floor/wall detection | Yes | No | No |
| Best for | Player, NPCs | Crates, balls | Triggers, pickups |

---

## 16.2 Platform Movement

Platform movement involves horizontal control plus gravity and jumping. This is
the standard for side-scrolling games (Mario, Celeste, Hollow Knight).

### The Core Loop

Every physics frame:
1. Apply gravity (if not on floor)
2. Check for jump input (if on floor)
3. Get horizontal input
4. Set velocity
5. Call MoveAndSlide()

### Basic Platform Player

```csharp
using Godot;

public partial class PlatformPlayer : CharacterBody2D
{
    [Export] public float Speed = 300.0f;
    [Export] public float JumpVelocity = -400.0f;
    [Export] public float Gravity = 980.0f;

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Step 1: Apply gravity when in the air
        if (!IsOnFloor())
        {
            velocity.Y += Gravity * (float)delta;
        }

        // Step 2: Jump (only when on the floor)
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
        }

        // Step 3: Horizontal movement
        float direction = Input.GetAxis("move_left", "move_right");
        velocity.X = direction * Speed;

        // Step 4: Apply velocity and handle collisions
        Velocity = velocity;
        MoveAndSlide();
    }
}
```

### Understanding Gravity

In Godot's 2D coordinate system, **Y increases downward**. So:
- Gravity is a **positive** Y value (pushes downward)
- Jump velocity is a **negative** Y value (pushes upward)

Each frame, gravity adds to the Y velocity:

```
Frame 1: velocity.Y = -400 (just jumped)
Frame 2: velocity.Y = -400 + 980 * 0.0167 = -383.6 (still going up)
...
Frame N: velocity.Y = 0 (apex of jump)
...
Frame M: velocity.Y = +400 (falling at the same speed we jumped)
```

### Understanding IsOnFloor()

`IsOnFloor()` returns `true` when the CharacterBody2D is resting on a surface.
It only works **after** calling `MoveAndSlide()`, because MoveAndSlide is what
detects floor contact.

**Important**: `IsOnFloor()` relies on the `floor_direction` property, which
defaults to `Vector2.Up` (meaning floors are below). If your game has unusual
gravity, you may need to change this.

### Understanding MoveAndSlide()

`MoveAndSlide()` does three things:
1. Moves the body by its `Velocity`
2. Detects and resolves collisions
3. Updates internal state (`IsOnFloor()`, `IsOnWall()`, etc.)

It also handles **sliding** along surfaces: if you hit a wall while moving
diagonally, you will slide along the wall instead of stopping completely.

---

## 16.3 Top-Down 8-Direction Movement

Top-down movement has no gravity. The player moves freely in all directions. This
is common in RPGs, twin-stick shooters, and adventure games.

### Basic Top-Down Player

```csharp
using Godot;

public partial class TopDownPlayer : CharacterBody2D
{
    [Export] public float Speed = 200.0f;

    public override void _PhysicsProcess(double delta)
    {
        // GetVector returns a normalized Vector2 from four input actions
        Vector2 direction = Input.GetVector(
            "move_left", "move_right",
            "move_up", "move_down"
        );

        Velocity = direction * Speed;
        MoveAndSlide();
    }
}
```

### Input.GetVector() Explained

`Input.GetVector()` is a convenience method that:
1. Reads four directional input actions
2. Combines them into a single Vector2
3. **Automatically normalizes** the result

This means you get proper 8-directional movement (diagonals are not faster) in
a single line of code.

Parameters: `GetVector(negativeX, positiveX, negativeY, positiveY)`

```csharp
// These are equivalent:
Vector2 dir1 = Input.GetVector("move_left", "move_right", "move_up", "move_down");

// Manual equivalent:
Vector2 dir2 = Vector2.Zero;
dir2.X = Input.GetAxis("move_left", "move_right");  // -1, 0, or 1
dir2.Y = Input.GetAxis("move_up", "move_down");      // -1, 0, or 1
if (dir2 != Vector2.Zero)
    dir2 = dir2.Normalized();
```

### Input.GetAxis() Explained

`Input.GetAxis()` returns a float between -1 and 1:
- Returns -1 if the negative action is pressed
- Returns +1 if the positive action is pressed
- Returns 0 if neither or both are pressed

```csharp
float horizontal = Input.GetAxis("move_left", "move_right");
// Pressing A (move_left) returns -1
// Pressing D (move_right) returns +1
// Pressing neither returns 0
// Pressing both returns 0
```

---

## 16.4 Velocity and MoveAndSlide()

### Why Use Velocity Instead of Position?

In Lesson 14, we moved by directly modifying `Position`. With CharacterBody2D,
we set `Velocity` and call `MoveAndSlide()` instead. Why?

| Approach | Pros | Cons |
|----------|------|------|
| Modify `Position` | Simple, direct | Ignores collisions, teleports through walls |
| Set `Velocity` + `MoveAndSlide()` | Handles collisions, sliding, floor detection | Requires CharacterBody2D |

`MoveAndSlide()` internally:
1. Converts `Velocity` (pixels/second) into a frame movement using delta time
2. Moves the body step by step, checking for collisions
3. Adjusts the remaining velocity after each collision (sliding)
4. Updates `Velocity` to reflect the post-collision velocity

After calling `MoveAndSlide()`, `Velocity` is updated to the actual velocity after
collision handling. This means if you hit a wall while moving right, `Velocity.X`
will be set to 0.

---

## 16.5 Coyote Time (Brief Concept)

"Coyote time" is a game-feel technique named after Wile E. Coyote, who can run
off a cliff and stay in the air for a moment before falling.

In game terms: after walking off a ledge, the player has a short grace period
(typically 80-150 milliseconds) during which they can still jump.

### Why It Matters

Without coyote time, players who press jump one frame too late after leaving a
platform will fall instead of jumping. This feels frustrating and unresponsive.

### Basic Implementation Concept

```csharp
private float _coyoteTimer = 0f;
private const float CoyoteTime = 0.1f;  // 100ms grace period

public override void _PhysicsProcess(double delta)
{
    if (IsOnFloor())
    {
        _coyoteTimer = CoyoteTime;  // Reset timer when on floor
    }
    else
    {
        _coyoteTimer -= (float)delta;  // Count down when in air
    }

    // Allow jumping if on floor OR within coyote time
    bool canJump = IsOnFloor() || _coyoteTimer > 0;

    if (Input.IsActionJustPressed("jump") && canJump)
    {
        velocity.Y = JumpVelocity;
        _coyoteTimer = 0;  // Consume the coyote time
    }
}
```

This is a polish technique you will implement in the exercises.

---

## 16.6 Scene Setup for Platform Movement

Here is the recommended scene structure for testing platform movement:

```
Main (Node2D)
  +-- Player (CharacterBody2D)
  |     +-- CollisionShape2D (RectangleShape2D, 28x28)
  |     +-- ColorRect (32x32, blue, centered)
  +-- Ground (StaticBody2D)
  |     +-- CollisionShape2D (RectangleShape2D, 800x20)
  |     +-- ColorRect (800x20, gray)
  +-- Platform1 (StaticBody2D)
  |     +-- CollisionShape2D (RectangleShape2D, 150x20)
  |     +-- ColorRect (150x20, gray)
  +-- Platform2 (StaticBody2D)
        +-- CollisionShape2D (RectangleShape2D, 150x20)
        +-- ColorRect (150x20, gray)
```

**StaticBody2D** is used for ground and platforms because:
- It has collision (blocks the player)
- It does not move (no velocity, no physics)
- It is the simplest body type for static geometry

---

## Summary

Key takeaways:

1. Use **CharacterBody2D** for characters you control, **RigidBody2D** for physics
   objects, **Area2D** for detection zones
2. Platform movement = gravity + jump + horizontal input + MoveAndSlide()
3. Top-down movement = Input.GetVector() + MoveAndSlide()
4. Always use `_PhysicsProcess()` for movement code
5. `MoveAndSlide()` handles collision, sliding, and floor detection
6. `Input.GetVector()` and `Input.GetAxis()` simplify directional input
7. Coyote time improves game feel by allowing late jumps

Next up: Lesson 17 -- Animation.
