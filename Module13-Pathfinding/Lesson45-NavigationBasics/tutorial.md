# Lesson 45: Navigation Basics

## Learning Objectives
- Understand why pathfinding matters in game AI
- Learn how grid-based world representation works for navigation
- Set up Godot's built-in NavigationRegion2D and NavigationAgent2D
- Build an enemy that navigates around obstacles to chase the player
- Handle navigation initialization timing in Godot

## Content

### Why Pathfinding Matters

In many 2D games, enemies need to navigate around walls, furniture, trees, or other obstacles to reach the player. Without pathfinding, an enemy would simply move in a straight line toward its target and get stuck against the first wall it encounters.

Pathfinding algorithms solve this problem by analyzing the game world and finding a valid route from point A to point B.

### The Grid Representation

The simplest way to represent a navigable world is as a **grid**. Each cell in the grid is either walkable or blocked:

```
. . . . . . . .
. . # # # . . .
. . . . # . . .
. S . . # . . .
. . . . . . # .
. . . # . . # .
. . . # . . . .
. . . . . . . E
```

In this grid:
- `.` = walkable cell
- `#` = wall/obstacle
- `S` = start position
- `E` = end position

We can represent this in C# with a 2D array:

```csharp
public class PathGrid
{
    private bool[,] _walkable;
    private int _width;
    private int _height;

    public PathGrid(int width, int height)
    {
        _width = width;
        _height = height;
        _walkable = new bool[width, height];

        // Initialize all cells as walkable
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                _walkable[x, y] = true;
            }
        }
    }

    public bool IsWalkable(int x, int y)
    {
        if (x < 0 || x >= _width || y < 0 || y >= _height)
            return false;
        return _walkable[x, y];
    }

    public void SetWall(int x, int y)
    {
        if (x >= 0 && x < _width && y >= 0 && y < _height)
            _walkable[x, y] = false;
    }
}
```

### Neighbors

For grid-based pathfinding, each cell has **neighbors** -- the adjacent cells it can reach. There are two common approaches:

- **4-directional** (cardinal only): up, down, left, right
- **8-directional** (including diagonals): adds northeast, northwest, southeast, southwest

```csharp
// 4-directional neighbors
private static readonly Vector2I[] CardinalDirections = new Vector2I[]
{
    new Vector2I(0, -1),  // Up
    new Vector2I(0, 1),   // Down
    new Vector2I(-1, 0),  // Left
    new Vector2I(1, 0),   // Right
};

// 8-directional neighbors (add diagonals)
private static readonly Vector2I[] AllDirections = new Vector2I[]
{
    new Vector2I(0, -1),   // Up
    new Vector2I(0, 1),    // Down
    new Vector2I(-1, 0),   // Left
    new Vector2I(1, 0),    // Right
    new Vector2I(-1, -1),  // Up-Left
    new Vector2I(1, -1),   // Up-Right
    new Vector2I(-1, 1),   // Down-Left
    new Vector2I(1, 1),    // Down-Right
};
```

---

### Godot's Built-In Navigation System

While implementing pathfinding algorithms from scratch is educational, Godot provides a powerful built-in navigation system that handles pathfinding automatically. For most games, you should use this built-in system.

#### Key Components

**NavigationRegion2D**: Defines the navigable area using a NavigationPolygon. Think of it as telling Godot "characters can walk here."

**NavigationAgent2D**: Attached to a character (like an enemy). It calculates paths through the navigation region and provides the next position to move toward.

#### Setting Up NavigationRegion2D

1. Add a `NavigationRegion2D` node to your scene.
2. Create a `NavigationPolygon` resource for it.
3. Draw the polygon outline that defines the walkable area.
4. Cut out holes where obstacles exist.

In code, you can create a navigation polygon programmatically:

```csharp
public partial class NavigationSetup : Node2D
{
    public override void _Ready()
    {
        var navRegion = GetNode<NavigationRegion2D>("NavigationRegion2D");
        var navPoly = new NavigationPolygon();

        // Define the outer boundary (walkable area)
        var outline = new Vector2[]
        {
            new Vector2(0, 0),
            new Vector2(1280, 0),
            new Vector2(1280, 720),
            new Vector2(0, 720),
        };
        navPoly.AddOutline(outline);

        // Add an obstacle (hole in the navigation mesh)
        // Obstacle outlines must be wound in the opposite direction
        var obstacle = new Vector2[]
        {
            new Vector2(300, 200),
            new Vector2(300, 400),
            new Vector2(500, 400),
            new Vector2(500, 200),
        };
        navPoly.AddOutline(obstacle);

        // Build the navigation mesh from the outlines
        navPoly.MakePolygonsFromOutlines();

        navRegion.NavigationPolygon = navPoly;
    }
}
```

---

### Using NavigationAgent2D

The `NavigationAgent2D` node is added as a child of a `CharacterBody2D`. It handles path calculation and provides movement targets.

```csharp
using Godot;

public partial class NavigatingEnemy : CharacterBody2D
{
    [Export]
    public float Speed = 150.0f;

    private NavigationAgent2D _navAgent;

    public override void _Ready()
    {
        _navAgent = GetNode<NavigationAgent2D>("NavigationAgent2D");

        // Configure the agent
        _navAgent.PathDesiredDistance = 4.0f;   // How close to path points
        _navAgent.TargetDesiredDistance = 4.0f;  // How close to final target

        // Wait one frame for navigation to be ready
        CallDeferred(MethodName.SetupNavigation);
    }

    private void SetupNavigation()
    {
        // Set the target position
        _navAgent.TargetPosition = new Vector2(800, 400);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_navAgent.IsNavigationFinished())
            return;

        // Get the next position on the path
        Vector2 nextPosition = _navAgent.GetNextPathPosition();

        // Calculate direction and move
        Vector2 direction = (nextPosition - GlobalPosition).Normalized();
        Velocity = direction * Speed;
        MoveAndSlide();
    }
}
```

#### Important: Navigation Initialization Timing

Navigation in Godot is not available immediately in `_Ready()`. The navigation server needs one frame to set up. That is why we use `CallDeferred()` to set the target position after the first frame.

```csharp
public override void _Ready()
{
    _navAgent = GetNode<NavigationAgent2D>("NavigationAgent2D");
    // Defer the initial target setup
    CallDeferred(MethodName.InitializeNavigation);
}

private void InitializeNavigation()
{
    _navAgent.TargetPosition = _targetPos;
}
```

---

### Updating the Target Dynamically

To make an enemy chase the player, update the target position regularly:

```csharp
public override void _PhysicsProcess(double delta)
{
    // Update target to player position
    var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
    if (player != null)
    {
        _navAgent.TargetPosition = player.GlobalPosition;
    }

    if (_navAgent.IsNavigationFinished())
        return;

    Vector2 nextPosition = _navAgent.GetNextPathPosition();
    Vector2 direction = (nextPosition - GlobalPosition).Normalized();
    Velocity = direction * Speed;
    MoveAndSlide();
}
```

## Summary
- Pathfinding lets game characters navigate intelligently around obstacles.
- Grid-based world representation uses a 2D array of walkable/blocked cells.
- NavigationRegion2D defines the walkable area in Godot using navigation polygons.
- NavigationAgent2D handles path calculation and provides next-position targets for characters.
- Navigation initialization must be deferred by one frame using `CallDeferred()`.
- Dynamically updating the target position creates chasing behavior.

## Next Steps
In Lesson 46, you will learn the A* algorithm in depth -- how it works step by step, how to implement it from scratch in C#, and how it compares to simpler pathfinding approaches like BFS.
