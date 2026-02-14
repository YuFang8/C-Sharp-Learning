# Lesson 24: Platformer -- Project Setup and Player Movement

## Learning Objectives
- Set up a Godot 4.6 C# platformer project with proper display and input configuration
- Understand CharacterBody2D and how it differs from Area2D and RigidBody2D
- Implement gravity, jumping, and horizontal movement using `_PhysicsProcess`
- Use `MoveAndSlide()` and `IsOnFloor()` for platformer physics
- Understand the difference between `_PhysicsProcess` and `_Process`
- Build a level with StaticBody2D platforms

## Content

In this lesson, you will begin building a **side-scrolling platformer** using Godot 4.6 and C#. The player jumps between platforms, collects coins, avoids patrol enemies, and must not fall off the bottom of the screen.

This first lesson focuses on the project setup, player scene, player movement with gravity and jumping, and building the level layout with platforms.

---

### Step 1: Project Setup

1. Open Godot 4.6, create a new project called **Platformer** with C# support.
2. Go to **Project > Project Settings > Display > Window**:
   - **Viewport Width**: `1280`
   - **Viewport Height**: `720`
3. Go to **Project > Project Settings > Input Map** and add:
   - `move_left` -- **A** key and **Left Arrow**
   - `move_right` -- **D** key and **Right Arrow**
   - `jump` -- **Space** key, **W** key, and **Up Arrow**

---

### Step 2: Create the Player Scene

The player uses **CharacterBody2D** which provides built-in movement functions like `MoveAndSlide()` and `IsOnFloor()`.

1. Create a new scene with a **CharacterBody2D** root. Rename to `Player`.
2. Add to group `Player`:
   - Select the Player node, go to **Node > Groups**, type `Player`, click Add.
3. Add a **ColorRect** child. Rename to `Sprite`.
   - Offsets: `left=-12, top=-16, right=12, bottom=16` (24x32 rectangle).
   - Color: blue `Color(0.2, 0.4, 1, 1)`.
4. Add a **CollisionShape2D** child.
   - Shape: **RectangleShape2D**, size `24 x 32`.
5. Save as `res://scenes/Player.tscn`.

Scene tree:
```
Player (CharacterBody2D) [Group: Player]
  +-- Sprite (ColorRect) -- 24x32 blue rectangle
  +-- CollisionShape2D   -- matching 24x32 shape
```

---

### Step 3: Player Script

1. Attach a script to Player, save as `res://scripts/Player.cs`.
2. Replace contents with:

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200.0f;
    [Export] public float JumpVelocity = -350.0f;
    [Export] public float Gravity = 800.0f;

    [Signal]
    public delegate void DiedEventHandler();

    private ColorRect _sprite;
    private Vector2 _startPosition;

    public override void _Ready()
    {
        _sprite = GetNode<ColorRect>("Sprite");
        _startPosition = GlobalPosition;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Apply gravity
        if (!IsOnFloor())
        {
            velocity.Y += Gravity * (float)delta;
        }

        // Handle jump
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
        }

        // Horizontal movement
        float direction = Input.GetAxis("move_left", "move_right");
        if (direction != 0)
        {
            velocity.X = direction * Speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0, Speed * 0.5f);
        }

        // Simple color feedback: blue on ground, lighter blue in air
        if (IsOnFloor())
        {
            _sprite.Color = new Color(0.2f, 0.4f, 1.0f, 1.0f);
        }
        else
        {
            _sprite.Color = new Color(0.4f, 0.6f, 1.0f, 1.0f);
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    public void Respawn()
    {
        GlobalPosition = _startPosition;
        Velocity = Vector2.Zero;
    }

    public void SetStartPosition(Vector2 position)
    {
        _startPosition = position;
    }
}
```

### Key Concepts Explained

**`_PhysicsProcess` vs `_Process`**
We use `_PhysicsProcess` for movement because it runs at a fixed rate (60 times per second by default), ensuring consistent physics behavior. `_Process` runs every frame and can vary with framerate.

**Gravity**
```csharp
if (!IsOnFloor())
{
    velocity.Y += Gravity * (float)delta;
}
```
Gravity is added every physics frame when the player is not on the floor. This creates the falling effect. Multiplying by `delta` ensures frame-rate independent movement.

**Jump Velocity**
```csharp
velocity.Y = JumpVelocity; // -350.0f (negative = upward)
```
In Godot, Y increases downward. A negative Y velocity moves the player up. We only allow jumping when `IsOnFloor()` returns true.

**`Input.GetAxis("move_left", "move_right")`**
Returns a float from -1.0 to 1.0. If left is pressed, returns -1. If right is pressed, returns 1. If both or neither, returns 0.

**`Mathf.MoveToward(velocity.X, 0, Speed * 0.5f)`**
Gradually moves the X velocity toward 0, creating a slight deceleration when no key is pressed. This feels smoother than instantly stopping.

**`MoveAndSlide()`**
This CharacterBody2D method moves the body by the `Velocity` property, automatically handling collisions. It slides along surfaces and updates `IsOnFloor()`.

---

### Step 4: Build the Level with Platforms

Platforms use **StaticBody2D** -- they have collision but do not move.

1. Create a new scene with a **Node2D** root. Rename to `Main`.
2. Add a **ColorRect** child for the background:
   - Size: `2000 x 720` (wider than screen for scrolling).
   - Color: dark blue `Color(0.1, 0.12, 0.2, 1)`.
   - Rename to `Background`.

#### Create the Ground

3. Add a **StaticBody2D** child. Rename to `Ground`.
   - Position: `(700, 688)`.
4. Add a **CollisionShape2D** child to Ground:
   - Shape: **RectangleShape2D**, size `1400 x 32`.
5. Add a **ColorRect** child to Ground:
   - Offsets: `left=-700, top=-16, right=700, bottom=16`.
   - Color: green `Color(0.3, 0.5, 0.2, 1)`.
   - Rename to `GroundSprite`.

#### Create Platforms

For each platform, repeat this pattern:

6. Add a **StaticBody2D** child to Main. Name it `Platform1`, `Platform2`, etc.
7. Add a **CollisionShape2D** with **RectangleShape2D** size `200 x 16`.
8. Add a **ColorRect** with offsets `left=-100, top=-8, right=100, bottom=8`.
   - Color: brown `Color(0.4, 0.35, 0.3, 1)`.

Place platforms at these positions (creating a path upward):

| Platform | Position |
|----------|----------|
| Platform1 | (300, 560) |
| Platform2 | (600, 450) |
| Platform3 | (950, 350) |
| Platform4 | (200, 350) |
| Platform5 | (580, 230) |
| Platform6 | (1200, 560) |

This creates a layout where the player can jump up a series of platforms, with some at different heights and horizontal positions.

---

## Summary
- The Platformer project uses a 1280x720 viewport with three input actions (move_left, move_right, jump).
- The player is a CharacterBody2D with gravity, jumping, and horizontal movement handled in `_PhysicsProcess`.
- `MoveAndSlide()` handles collision response and updates `IsOnFloor()` for ground detection.
- StaticBody2D platforms provide solid surfaces for the player to land on.
- The level layout uses multiple StaticBody2D nodes at various positions to create jumping challenges.

## Next Steps
In the next lesson, you will add collectible coins using Area2D, create patrol enemies with back-and-forth AI, build a death zone for falling off screen, and write the GameManager to coordinate scoring and collisions.
