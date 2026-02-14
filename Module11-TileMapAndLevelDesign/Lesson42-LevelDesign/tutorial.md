# Lesson 42: Level Design Principles

## Learning Objectives
- Apply procedural level generation using cellular automata to build complete playable levels
- Set up a Camera2D that follows the player with smooth scrolling and level boundary limits
- Implement level boundaries and coordinate conversion between grid and world space
- Use level regeneration to create replayable procedural content
- Understand the complete scene structure for a tile-based game

## Content

### Procedural Level Generation with Code

This is the core of our project: generating a cave-like level using **cellular automata**.

#### How Cellular Automata Works

1. **Initialize**: Fill a grid randomly with walls (based on `WallDensity`, e.g., 45% chance of wall).
2. **Smooth**: For each cell, count its wall neighbors (in all 8 directions). If a cell has 5 or more wall neighbors, it becomes a wall. Otherwise, it becomes a floor.
3. **Repeat**: Apply the smoothing step multiple times (e.g., 4 iterations). Each iteration makes the caves more natural-looking.
4. **Borders**: Ensure all edge cells are walls.

#### The Level Generator

Create `res://scripts/LevelGenerator.cs`:

```csharp
public partial class LevelGenerator : Node2D
{
    [Export] public int GridWidth = 40;
    [Export] public int GridHeight = 22;
    [Export] public int CellSize = 32;
    [Export] public float WallDensity = 0.45f;
    [Export] public int SmoothIterations = 4;
    [Export] public int WallThreshold = 5;

    private int[,] _grid;
    private Node2D _floorLayer;
    private Node2D _wallLayer;

    public Vector2 PlayerSpawnPosition { get; private set; }
```

#### Regeneration

We add an `_UnhandledInput` handler so pressing R regenerates the level:

```csharp
public override void _UnhandledInput(InputEvent @event)
{
    if (@event is InputEventKey keyEvent && keyEvent.Pressed
        && keyEvent.PhysicalKeycode == Key.R)
    {
        GenerateLevel();
        MovePlayerToSpawn();
    }
}
```

`_UnhandledInput` receives input events that were not consumed by any other node. The `@` prefix on `@event` is needed because `event` is a reserved keyword in C#.

---

### Camera2D That Follows the Player with Limits

Create `res://scripts/Camera.cs`:

```csharp
public partial class Camera : Camera2D
{
    [Export] public float SmoothSpeed = 5.0f;

    private Node2D _target;
    private float _levelWidth;
    private float _levelHeight;

    public override void _Ready()
    {
        PositionSmoothingEnabled = true;
        PositionSmoothingSpeed = SmoothSpeed;

        _target = GetTree().GetFirstNodeInGroup("Player") as Node2D;

        // Get level dimensions from the LevelGenerator
        var levelGen = GetTree().Root.FindChild("LevelGenerator",
            true, false) as LevelGenerator;
        if (levelGen != null)
        {
            _levelWidth = levelGen.GridWidth * levelGen.CellSize;
            _levelHeight = levelGen.GridHeight * levelGen.CellSize;

            LimitLeft = 0;
            LimitTop = 0;
            LimitRight = (int)_levelWidth;
            LimitBottom = (int)_levelHeight;
        }

        if (_target != null)
            GlobalPosition = _target.GlobalPosition;
    }

    public override void _Process(double delta)
    {
        if (_target == null || !IsInstanceValid(_target))
        {
            _target = GetTree().GetFirstNodeInGroup("Player") as Node2D;
            return;
        }

        GlobalPosition = _target.GlobalPosition;
    }
}
```

#### Key Concepts

**`PositionSmoothingEnabled`**
When true, the camera does not instantly snap to the target position. Instead, it smoothly interpolates, creating a "lagging" effect that feels more natural.

**Camera Limits**
```csharp
LimitLeft = 0;
LimitTop = 0;
LimitRight = (int)_levelWidth;
LimitBottom = (int)_levelHeight;
```
These limits prevent the camera from showing empty space beyond the level boundaries. The camera will stop scrolling at the edges.

---

### Level Boundaries

#### The Border Wall

Our level generator ensures all border cells are walls:

```csharp
private void EnsureBorders()
{
    for (int x = 0; x < GridWidth; x++)
    {
        _grid[x, 0] = 1;                    // Top row
        _grid[x, GridHeight - 1] = 1;       // Bottom row
    }
    for (int y = 0; y < GridHeight; y++)
    {
        _grid[0, y] = 1;                    // Left column
        _grid[GridWidth - 1, y] = 1;        // Right column
    }
}
```

This creates a solid wall around the entire level, preventing the player from walking off the map.

#### Coordinate Conversion

The `LevelGenerator` provides utility methods for converting between coordinate systems:

```csharp
// World position (pixels) to grid position (cell indices)
public Vector2I WorldToGrid(Vector2 worldPos)
{
    return new Vector2I(
        (int)(worldPos.X / CellSize),
        (int)(worldPos.Y / CellSize));
}

// Grid position to world position (center of cell)
public Vector2 GridToWorld(int gridX, int gridY)
{
    return new Vector2(
        gridX * CellSize + CellSize / 2.0f,
        gridY * CellSize + CellSize / 2.0f);
}
```

These are essential for any tile-based game. For example, to check if the player is standing on a wall:

```csharp
Vector2I gridPos = levelGen.WorldToGrid(player.GlobalPosition);
bool onWall = levelGen.IsWall(gridPos.X, gridPos.Y);
```

---

### Setting Up the Main Scene

1. Create a new scene with **Node2D** root. Name it `Main`.
2. Add a **ColorRect** child named `Background`:
   - Size: 2560 x 1440 (larger than viewport to fill behind the level).
   - Color: very dark `(0.05, 0.05, 0.08, 1)`.
3. Add a **Node2D** child named `LevelGenerator`:
   - Attach `res://scripts/LevelGenerator.cs`.
   - Set exports: GridWidth=40, GridHeight=22, CellSize=32.
4. Add a **CharacterBody2D** child named `Player`:
   - Add to group `Player`.
   - Collision Layer: 1, Collision Mask: 2.
   - Add a **CollisionShape2D**: RectangleShape2D, size 24x24.
   - Add a **ColorRect** named `Sprite`: offsets -12/-12/12/12, green `(0.2, 0.8, 0.3, 1)`.
   - Attach `res://scripts/Player.cs`.
   - Add a **Camera2D** child. Attach `res://scripts/Camera.cs`.
5. Add a **CanvasLayer** named `UI` with instruction labels.
6. Save as `res://scenes/Main.tscn`.

Scene tree:
```
Main (Node2D)
  +-- Background (ColorRect)
  +-- LevelGenerator (Node2D) -- generates floor and wall tiles
  +-- Player (CharacterBody2D)
       +-- CollisionShape2D
       +-- Sprite (ColorRect)
       +-- Camera2D
  +-- UI (CanvasLayer)
       +-- InstructionLabel
       +-- RegenerateLabel
```

### Test

Press **F5** and verify:
- A cave-like level is generated with brown walls and green-tinted floors.
- The player (green square) can move through floor tiles but is blocked by walls.
- The camera follows the player smoothly and stops at level edges.
- Pressing **R** regenerates the level with a new random layout.
- The player is teleported to a valid floor tile near the center.
- Each regeneration produces a different cave layout.

---

### Summary of C# Concepts Used

| Concept | Where Used | Description |
|---------|-----------|-------------|
| 2D arrays `int[,]` | LevelGenerator | Grid representation of the level |
| Nested for loops | Grid operations | Iterating over all cells |
| `GD.Randf()` | InitializeGrid | Random float [0,1] for procedural generation |
| `GD.RandRange()` | Tile colors | Random float in a range for visual variety |
| `Mathf.Clamp()` | PatrolTarget | Keep values within bounds |
| `Vector2I` | WorldToGrid | Integer vector for grid coordinates |
| `StaticBody2D` | Wall tiles | Physics body for collision |
| `RectangleShape2D` | Collision shapes | Rectangular collision area |
| `FindChild()` | Camera | Find node by name in the scene tree |
| `GetFirstNodeInGroup()` | Camera | Find player by group |
| `_UnhandledInput` | LevelGenerator | Handle input not consumed by other nodes |
| `is` pattern matching | Input handling | Check event type and cast in one step |
| Property getter | PlayerSpawnPosition | Public read-only property with private setter |
| `@event` parameter | _UnhandledInput | Escape reserved keyword with @ prefix |

---

### Complete File List

```
project/
  project.godot          -- Project config (input map, physics layers)
  TileMapDemo.csproj     -- C# project file
  scenes/
    Main.tscn            -- Main scene with level generator, player, camera
  scripts/
    Player.cs            -- Simple WASD movement with wall collision
    LevelGenerator.cs    -- Cellular automata cave generation
    Camera.cs            -- Smooth camera following with limits
```

## Summary
- Cellular automata produces natural cave layouts through iterative neighbor-based smoothing.
- Camera2D with position smoothing and boundary limits creates a polished scrolling experience.
- Coordinate conversion between world space and grid space is fundamental to tile-based games.
- Level regeneration with a single keypress enables rapid iteration and replayability.
- The complete project combines grid data, programmatic tile creation, player movement, and camera following.

## Next Steps
In Module 12, you will learn how to save and load game state, including player position, scores, and collected items, using C# file I/O and JSON serialization.
