# Lesson 14: Your First C# Script

## Overview

In this lesson, you will create your first Godot scene, attach a C# script, and
make a player character that moves around the screen. You will learn about script
lifecycle methods, exported variables, delta time, and basic input handling.

---

## 14.1 Creating the Scene

### Step 1: Create the Main Scene

1. Open your Godot project (or create a new one)
2. Click **Scene > New Scene**
3. Click **"Other Node"** and search for **Node2D**
4. Select Node2D and click **Create**
5. This is your root node. Rename it to **"Main"** by double-clicking its name

### Step 2: Add the Player Node

1. Right-click the Main node in the Scene panel
2. Click **"Add Child Node"**
3. Search for **Node2D** and add it
4. Rename it to **"Player"**
5. Set its position to **(400, 300)** in the Inspector -- this centers it in our
   800x600 viewport

### Step 3: Add a Visual to the Player

Since we are not using sprite images, we will use a ColorRect as our player's visual:

1. Right-click the Player node
2. **Add Child Node** > search for **ColorRect**
3. In the Inspector, set:
   - **Size**: `32 x 32` (in the Layout section, or under Control > Size)
   - **Color**: Pick a bright blue (e.g., `#4488ff`)
   - **Position**: `-16, -16` (this centers the rect on the Player's origin)

### Step 4: Save the Scene

Press `Cmd+S` and save as `res://scenes/Main.tscn`.

Your scene tree should look like:

```
Main (Node2D)
  +-- Player (Node2D)
        +-- ColorRect
```

---

## 14.2 Attaching a C# Script

1. Select the **Player** node in the Scene panel
2. Right-click and select **"Attach Script"**
3. In the dialog:
   - Language: **C#**
   - Path: `res://scripts/Player.cs`
4. Click **Create**

Godot generates a basic script template:

```csharp
using Godot;

public partial class Player : Node2D
{
    public override void _Ready()
    {
    }

    public override void _Process(double delta)
    {
    }
}
```

Notice:
- The class must be `partial` (required by Godot's source generator)
- It extends `Node2D` because that is the type of node we attached it to
- `_Ready()` and `_Process()` are lifecycle methods that Godot calls automatically

---

## 14.3 Script Lifecycle Methods

Godot calls these methods on your script at specific times:

### _Ready()

Called **once** when the node enters the scene tree for the first time. Use it for
initialization.

```csharp
public override void _Ready()
{
    GD.Print("Player has entered the scene!");
    // Set initial values, get node references, etc.
}
```

### _Process(double delta)

Called **every frame**. The frame rate is variable (could be 60fps, 120fps, etc.).
Use it for visual updates and non-physics logic.

```csharp
public override void _Process(double delta)
{
    // delta = time since last frame, in seconds
    // At 60fps, delta is approximately 0.0167
}
```

### _PhysicsProcess(double delta)

Called at **fixed intervals** (default: 60 times per second, regardless of frame
rate). Use it for physics-related code like movement and collision.

```csharp
public override void _PhysicsProcess(double delta)
{
    // delta is always the same value (1/60 = 0.0167 by default)
    // Use this for consistent physics behavior
}
```

### When to Use Which?

| Method | Frame Rate | Use For |
|--------|-----------|---------|
| `_Process` | Variable (matches display) | UI updates, visual effects, non-physics input |
| `_PhysicsProcess` | Fixed (default 60/sec) | Movement, collision, physics calculations |

For our simple first script, we will use `_Process()` since we are just moving a
Node2D without physics.

---

## 14.4 Export Variables

The `[Export]` attribute makes a variable editable in Godot's Inspector panel.
This is extremely useful for tweaking values without changing code.

```csharp
[Export]
public float Speed = 200.0f;

[Export]
public Color PlayerColor = new Color(0.27f, 0.53f, 1.0f);

[Export]
public int MaxHealth = 100;
```

When you save this script and go back to Godot, these variables appear in the
Inspector under the "Script Variables" section. You can change them per-instance:
the same script can have different speed values on different nodes.

**Important**: After adding or removing `[Export]` variables, you need to rebuild
the project in Godot (**Build > Rebuild Project** or `Alt+B`) for the changes to
appear in the Inspector.

---

## 14.5 Delta Time Explained

**Delta time** (`delta`) is the time elapsed since the previous frame, measured in
seconds.

Why does it matter? Without delta time, movement speed depends on frame rate:

```csharp
// BAD: moves 5 pixels per frame
// At 60fps = 300 pixels/sec, at 120fps = 600 pixels/sec
Position += new Vector2(5, 0);

// GOOD: moves 200 pixels per second regardless of frame rate
// At 60fps: 200 * 0.0167 = 3.33 pixels/frame
// At 120fps: 200 * 0.0083 = 1.67 pixels/frame
// Both result in 200 pixels/sec
Position += new Vector2(200, 0) * (float)delta;
```

**Always multiply movement by `(float)delta`** to make it frame-rate independent.

Note: `delta` is a `double` in Godot C#, but `Vector2` operations use `float`,
so you need to cast it with `(float)delta`.

---

## 14.6 Moving with Arrow Keys

Now let's write the actual movement code. Replace your Player.cs with:

```csharp
using Godot;

public partial class Player : Node2D
{
    [Export]
    public float Speed = 200.0f;

    public override void _Ready()
    {
        GD.Print("Player Ready!");
    }

    public override void _Process(double delta)
    {
        // Build a direction vector from input
        Vector2 direction = Vector2.Zero;

        if (Input.IsActionPressed("ui_right"))
            direction.X += 1;
        if (Input.IsActionPressed("ui_left"))
            direction.X -= 1;
        if (Input.IsActionPressed("ui_down"))
            direction.Y += 1;
        if (Input.IsActionPressed("ui_up"))
            direction.Y -= 1;

        // Normalize so diagonal movement is not faster
        if (direction != Vector2.Zero)
            direction = direction.Normalized();

        // Move the player (multiply by delta for frame-rate independence)
        Position += direction * Speed * (float)delta;
    }
}
```

### How This Works

1. We check which arrow keys are pressed using Godot's built-in `ui_` actions
2. We build a direction vector: `(1,0)` for right, `(-1,0)` for left, etc.
3. We **normalize** the vector so diagonal movement (e.g., right+down) has the
   same speed as cardinal movement
4. We multiply by `Speed` and `delta` to get smooth, frame-rate-independent movement
5. We add the result to `Position` to move the node

### Understanding Normalization

Without normalization, pressing right+down gives direction `(1, 1)`. The length
of this vector is `sqrt(1*1 + 1*1) = 1.414`, meaning diagonal movement is 41%
faster than horizontal or vertical movement.

`Normalized()` scales the vector to length 1.0, so `(1, 1)` becomes
`(0.707, 0.707)`. Now all directions move at the same speed.

---

## 14.7 Running the Project

1. Set `res://scenes/Main.tscn` as the main scene:
   - **Project > Project Settings > Application > Run > Main Scene**
2. Click **Play** (or press `F5`)
3. Use the arrow keys to move the blue square around

You should see the blue rectangle moving smoothly in all 8 directions.

---

## 14.8 Complete Project Structure

```
project/
  project.godot         <- Project settings
  Lesson14.csproj       <- C# build configuration
  scenes/
    Main.tscn           <- Main scene with Player node
  scripts/
    Player.cs           <- Player movement script
```

Check the `project/` folder included with this lesson for the complete runnable
project. Open it in Godot and press Play to see it in action.

---

## Summary

In this lesson you learned:

1. How to create a scene with Node2D nodes
2. How to attach a C# script to a node
3. The three main lifecycle methods: `_Ready()`, `_Process()`, `_PhysicsProcess()`
4. How `[Export]` makes variables editable in the Inspector
5. Why delta time matters and how to use it
6. How to read input and move a node

Next up: Lesson 15, where you will learn about signals and collision detection.
