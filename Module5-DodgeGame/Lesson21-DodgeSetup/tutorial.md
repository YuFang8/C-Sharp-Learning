# Lesson 21: Dodge Game -- Project Setup and Player Movement

## Learning Objectives
- Set up a Godot 4.6 C# project with proper display and input configuration
- Understand the difference between Area2D and CharacterBody2D
- Create a player scene using Area2D with ColorRect visuals
- Implement 4-directional movement with screen clamping
- Declare custom signals in C# using the `[Signal]` attribute
- Use `Input.GetVector()` to combine directional inputs

## Content

In this lesson, you will begin building a complete **Dodge Game** from scratch using Godot 4.6 and C#. The player controls a blue square that must avoid red enemies spawning from screen edges. Your score increases every second you survive.

This first lesson focuses on the project foundation: setting up the project, creating the player scene, and writing the player movement script.

---

### Step 1: Project Setup

1. Open Godot 4.6 and create a new project called **DodgeGame**.
2. Choose a location on your computer and make sure **C#** is selected as the language.
3. After the project opens, go to **Project > Project Settings > Display > Window**:
   - Set **Viewport Width** to `480`
   - Set **Viewport Height** to `720`
4. Go to **Project > Project Settings > Input Map** and add four custom actions:
   - `move_left` -- bind to **A** key and **Left Arrow**
   - `move_right` -- bind to **D** key and **Right Arrow**
   - `move_up` -- bind to **W** key and **Up Arrow**
   - `move_down` -- bind to **S** key and **Down Arrow**

> **Tip:** In the Input Map tab, type the action name in the "Add New Action" field, click Add, then click the "+" button next to the action to bind keys.

---

### Step 2: Create the Player Scene

The player is an **Area2D** node. We use Area2D (instead of CharacterBody2D) because the player does not need physics -- it just needs to detect when something touches it.

1. Create a new scene: **Scene > New Scene**.
2. Click **Other Node** and choose **Area2D**. Rename it to `Player`.
3. Add a **ColorRect** child node to Player:
   - In the Inspector, set **Size** to `32 x 32` (under "Layout/Transform" or by setting the offsets).
   - Actually, for centered positioning, set the offset properties:
     - `offset_left` = `-16`
     - `offset_top` = `-16`
     - `offset_right` = `16`
     - `offset_bottom` = `16`
   - Set **Color** to a bright blue: `Color(0.2, 0.4, 1, 1)`
   - Rename it to `Sprite`.
4. Add a **CollisionShape2D** child node to Player:
   - In the Inspector, create a new **RectangleShape2D** for the Shape property.
   - Set the rectangle size to `32 x 32`.
5. Save the scene as `res://scenes/Player.tscn`.

Your scene tree should look like:
```
Player (Area2D)
  +-- Sprite (ColorRect)
  +-- CollisionShape2D
```

---

### Step 3: Player Script

1. Select the Player node and click the scroll icon to attach a new script.
2. Save it as `res://scripts/Player.cs`.
3. Replace the contents with:

```csharp
using Godot;

public partial class Player : Area2D
{
    [Signal]
    public delegate void HitEventHandler();

    [Export]
    public float Speed = 400.0f;

    private Vector2 _screenSize;
    private ColorRect _sprite;

    public override void _Ready()
    {
        _screenSize = GetViewportRect().Size;
        _sprite = GetNode<ColorRect>("Sprite");
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        Vector2 velocity = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        if (velocity.Length() > 0)
        {
            velocity = velocity.Normalized() * Speed;
        }

        Position += velocity * (float)delta;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 0, _screenSize.X),
            Mathf.Clamp(Position.Y, 0, _screenSize.Y)
        );
    }

    private void OnBodyEntered(Node2D body)
    {
        Hide();
        EmitSignal(SignalName.Hit);
        GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("disabled", true);
    }

    public void Start(Vector2 position)
    {
        Position = position;
        Show();
        GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
    }
}
```

### Key Concepts Explained

**`[Signal] public delegate void HitEventHandler();`**
This declares a custom signal called `Hit`. Other nodes can listen for this signal to know when the player was hit. In Godot C#, signals are declared as delegate types ending in `EventHandler`.

**`Input.GetVector("move_left", "move_right", "move_up", "move_down")`**
This returns a Vector2 combining all four direction inputs. If you press W and D at the same time, it returns a diagonal vector. The `.Normalized()` call ensures diagonal movement is not faster than cardinal movement.

**`Mathf.Clamp(Position.X, 0, _screenSize.X)`**
This keeps the player within the screen boundaries. The X position cannot go below 0 or above the screen width.

**`SetDeferred("disabled", true)`**
We must use `SetDeferred` instead of directly setting `Disabled = true` because we are inside a physics callback. Changing collision properties during a collision callback would cause an error.

**`BodyEntered` signal**
Area2D emits `BodyEntered` when a physics body (like a RigidBody2D enemy) enters its collision area. We connect it in code using the `+=` operator.

---

## Summary
- A Godot project was created at 480x720 with C# support and four directional input actions.
- The player is an Area2D node with a blue ColorRect and a matching CollisionShape2D.
- Movement uses `Input.GetVector()` for clean directional input and `Mathf.Clamp()` for screen boundaries.
- A custom `Hit` signal is declared so other scenes can react when the player is hit.
- `SetDeferred()` is used for safe collision property changes during physics callbacks.

## Next Steps
In the next lesson, you will create the enemy scene with RigidBody2D physics, set up the Main scene with Path2D-based spawning, and wire up timers to control enemy spawning and score tracking.
