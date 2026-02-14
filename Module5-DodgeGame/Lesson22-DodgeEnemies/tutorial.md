# Lesson 22: Dodge Game -- Enemies, Spawning, and Game Flow

## Learning Objectives
- Create enemy scenes using RigidBody2D with physics-based movement
- Use VisibleOnScreenNotifier2D to clean up off-screen objects
- Build a Main scene that coordinates game flow with timers
- Implement Path2D/PathFollow2D for edge-of-screen spawning
- Connect signals between scenes using C# event syntax (`+=`)
- Use `PackedScene.Instantiate()` to create enemy instances at runtime
- Understand `GetTree().CallGroup()` for bulk node operations

## Content

In this lesson, you will create the enemy scene, build the Main scene that ties the game together, and implement the core game loop: spawning enemies from screen edges, tracking score, and handling game over.

---

### Step 4: Create the Enemy Scene

Enemies use **RigidBody2D** because they need physics-based movement (linear velocity) to fly across the screen.

1. Create a new scene with a **RigidBody2D** root node. Rename it to `Enemy`.
2. Set **Gravity Scale** to `0` in the Inspector (enemies float, they do not fall).
3. Add a **ColorRect** child:
   - Set offsets: `left=-14, top=-14, right=14, bottom=14` (28x28 square).
   - Set **Color** to red: `Color(1, 0.2, 0.2, 1)`.
   - Rename to `Sprite`.
4. Add a **CollisionShape2D** child:
   - Create a **RectangleShape2D** with size `28 x 28`.
5. Add a **VisibleOnScreenNotifier2D** child node. This detects when the enemy leaves the screen so we can delete it.
6. Add the Enemy node to a group called `enemies`:
   - Select the Enemy root node, go to the **Node** tab (next to Inspector), click **Groups**, type `enemies`, and click Add.
7. Save as `res://scenes/Enemy.tscn`.

Scene tree:
```
Enemy (RigidBody2D)  [Group: enemies]
  +-- Sprite (ColorRect)
  +-- CollisionShape2D
  +-- VisibleOnScreenNotifier2D
```

---

### Step 5: Enemy Script

1. Attach a script to the Enemy node, save as `res://scripts/Enemy.cs`.
2. Replace contents with:

```csharp
using Godot;

public partial class Enemy : RigidBody2D
{
    public override void _Ready()
    {
        var notifier = GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D");
        notifier.ScreenExited += OnScreenExited;
    }

    private void OnScreenExited()
    {
        QueueFree();
    }
}
```

### Key Concepts Explained

**`QueueFree()`**
This marks the node for deletion at the end of the current frame. It is the safe way to remove nodes in Godot. Never use `Free()` directly as it can cause issues if the node is still being processed.

**`VisibleOnScreenNotifier2D`**
This node emits a `ScreenExited` signal when it leaves the visible screen area. This is perfect for cleaning up enemies that have flown off screen, preventing memory leaks from accumulating off-screen objects.

---

### Step 6: Create the Main Scene

The Main scene ties everything together. It contains the spawn path, timers, and coordinates the game flow.

1. Create a new scene with a **Node** root (not Node2D). Rename it to `Main`.
2. Add a **ColorRect** child for the background:
   - Set it to fill the screen: `offset_right = 480, offset_bottom = 720`.
   - Set **Color** to dark blue-gray: `Color(0.15, 0.15, 0.2, 1)`.
   - Rename to `Background`.
3. Instance the Player scene: **Scene > Instantiate Child Scene** and pick `Player.tscn`.
   - Set its **Position** to `(240, 450)` (center-bottom of screen).
4. Add a **Marker2D** child to Main:
   - Set Position to `(240, 450)`.
   - Rename to `StartPosition`.
5. Add a **Path2D** child to Main. Rename to `EnemyPath`.
   - With the Path2D selected, use the path tool in the 2D editor to draw a rectangle around the screen edges:
     - Point 1: `(0, 0)` (top-left)
     - Point 2: `(480, 0)` (top-right)
     - Point 3: `(480, 720)` (bottom-right)
     - Point 4: `(0, 720)` (bottom-left)
     - Close the path back to `(0, 0)`.
   - This creates a spawn ring around the entire screen.
6. Add a **PathFollow2D** child to EnemyPath. Rename to `EnemySpawnLocation`.
7. Add three **Timer** children to Main:
   - `EnemyTimer` -- Wait Time: `0.5`, One Shot: off
   - `ScoreTimer` -- Wait Time: `1.0`, One Shot: off
   - `StartTimer` -- Wait Time: `2.0`, One Shot: on
8. Instance the HUD scene (created in the next lesson).
9. Save as `res://scenes/Main.tscn`.

Scene tree:
```
Main (Node)
  +-- Background (ColorRect)
  +-- Player (instanced)
  +-- StartPosition (Marker2D)
  +-- EnemyPath (Path2D)
  |     +-- EnemySpawnLocation (PathFollow2D)
  +-- EnemyTimer (Timer)
  +-- ScoreTimer (Timer)
  +-- StartTimer (Timer)
  +-- HUD (instanced)
```

---

### Step 7: Main Script

1. Attach a script to Main, save as `res://scripts/Main.cs`.
2. Replace contents with:

```csharp
using Godot;

public partial class Main : Node
{
    [Export]
    public PackedScene EnemyScene { get; set; }

    private int _score;

    public override void _Ready()
    {
        // Connect timer signals
        GetNode<Timer>("ScoreTimer").Timeout += OnScoreTimerTimeout;
        GetNode<Timer>("StartTimer").Timeout += OnStartTimerTimeout;
        GetNode<Timer>("EnemyTimer").Timeout += OnEnemyTimerTimeout;

        // Connect player hit signal
        GetNode<Player>("Player").Hit += GameOver;

        // Connect HUD start signal
        GetNode<HUD>("HUD").StartGame += NewGame;
    }

    public void GameOver()
    {
        GetNode<Timer>("ScoreTimer").Stop();
        GetNode<Timer>("EnemyTimer").Stop();
        GetNode<HUD>("HUD").ShowGameOver();
    }

    public void NewGame()
    {
        // Remove any remaining enemies
        GetTree().CallGroup("enemies", Node.MethodName.QueueFree);

        _score = 0;
        var player = GetNode<Player>("Player");
        var startPosition = GetNode<Marker2D>("StartPosition");
        player.Start(startPosition.Position);
        GetNode<Timer>("StartTimer").Start();
        GetNode<HUD>("HUD").UpdateScore(_score);
        GetNode<HUD>("HUD").ShowMessage("Get Ready!");
    }

    private void OnScoreTimerTimeout()
    {
        _score++;
        GetNode<HUD>("HUD").UpdateScore(_score);
    }

    private void OnStartTimerTimeout()
    {
        GetNode<Timer>("EnemyTimer").Start();
        GetNode<Timer>("ScoreTimer").Start();
    }

    private void OnEnemyTimerTimeout()
    {
        var enemy = EnemyScene.Instantiate<RigidBody2D>();

        var spawnLocation = GetNode<PathFollow2D>("EnemyPath/EnemySpawnLocation");
        spawnLocation.ProgressRatio = GD.Randf();

        float direction = spawnLocation.Rotation + Mathf.Pi / 2;
        direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);

        enemy.Position = spawnLocation.Position;
        enemy.Rotation = direction;

        var velocity = new Vector2((float)GD.RandRange(150.0, 250.0), 0);
        enemy.LinearVelocity = velocity.Rotated(direction);

        AddChild(enemy);
    }
}
```

### Key Concepts Explained

**`[Export] public PackedScene EnemyScene`**
This exposes a field in the Godot Inspector where you can drag-and-drop the Enemy.tscn scene. At runtime, we call `Instantiate()` to create new enemy instances from this template.

**`GetTree().CallGroup("enemies", Node.MethodName.QueueFree)`**
This calls `QueueFree()` on every node in the "enemies" group. We use this to clean up all remaining enemies when starting a new game.

**PathFollow2D Spawning Pattern:**
- `spawnLocation.ProgressRatio = GD.Randf()` moves the spawn point to a random position along the path (0.0 to 1.0 = full loop around screen edges).
- `spawnLocation.Rotation + Pi/2` gives us the direction pointing inward from the edge.
- Adding random offset `(-Pi/4 to Pi/4)` adds variety to the angle.

**Enemy Velocity:**
- We create a velocity vector with random speed (150-250).
- `.Rotated(direction)` points it in the calculated direction.
- Setting `LinearVelocity` on a RigidBody2D makes it move at that velocity using the physics engine.

---

## Summary
- Enemies are RigidBody2D nodes with gravity disabled, using LinearVelocity for movement.
- VisibleOnScreenNotifier2D automatically cleans up enemies that leave the screen.
- The Main scene uses Path2D/PathFollow2D for edge-spawning and three Timers for game flow.
- `PackedScene.Instantiate()` creates new enemy instances from a scene template at runtime.
- `GetTree().CallGroup()` performs bulk operations on all nodes sharing a group name.

## Next Steps
In the next lesson, you will create the HUD (Heads-Up Display) with CanvasLayer for score display, messages, and a start button. You will also connect everything together and test the complete game.
