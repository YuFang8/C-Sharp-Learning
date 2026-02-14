# Lesson 46: The A* Algorithm

## Learning Objectives
- Understand how the A* algorithm finds shortest paths efficiently
- Learn the G cost, H cost, and F cost concepts
- Implement A* from scratch in C# with a grid-based world
- Choose appropriate heuristic functions for different movement types
- Compare A* to simpler algorithms like BFS

## Content

### What is A*?

A* (pronounced "A-star") is the most widely used pathfinding algorithm in games. It finds the shortest path between two points efficiently by combining two ideas:

1. **Dijkstra's algorithm**: Explores outward from the start, always expanding the cheapest known path first.
2. **Greedy best-first search**: Moves toward the goal using a heuristic estimate.

A* combines both: it uses the **actual cost from the start** plus an **estimated cost to the goal** to decide which cell to explore next.

### Key Concepts

For each cell being evaluated, A* tracks three values:

- **G cost**: The actual distance from the start to this cell (accumulated as we walk the path).
- **H cost** (heuristic): The estimated distance from this cell to the goal.
- **F cost**: G + H. The lower the F cost, the more promising the cell.

### The Heuristic Function

The heuristic estimates how far a cell is from the goal. For a grid, common heuristics are:

**Manhattan distance** (for 4-directional movement):
```csharp
public static int ManhattanDistance(Vector2I a, Vector2I b)
{
    return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
}
```

**Chebyshev distance** (for 8-directional movement):
```csharp
public static int ChebyshevDistance(Vector2I a, Vector2I b)
{
    return Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));
}
```

---

### A* Algorithm Step by Step

Here is the algorithm broken down:

1. Create an **open list** (cells to evaluate) and a **closed list** (cells already evaluated).
2. Add the start cell to the open list.
3. Loop:
   a. Pick the cell with the lowest F cost from the open list. This is the **current cell**.
   b. Move the current cell from the open list to the closed list.
   c. If the current cell is the goal, reconstruct the path and return it.
   d. For each neighbor of the current cell:
      - If the neighbor is not walkable or is in the closed list, skip it.
      - Calculate the tentative G cost (current cell's G + cost to move to neighbor).
      - If the neighbor is not in the open list, add it. Record its G, H, F costs and set its parent to the current cell.
      - If the neighbor is already in the open list but the new G cost is lower, update its G, F costs and parent.
4. If the open list is empty and we never reached the goal, there is no valid path.

---

### Complete A* Implementation in C#

```csharp
using Godot;
using System;
using System.Collections.Generic;

public class AStarPathfinder
{
    private class Node
    {
        public Vector2I Position;
        public int GCost;      // Cost from start
        public int HCost;      // Heuristic cost to end
        public int FCost => GCost + HCost;
        public Node Parent;

        public Node(Vector2I position)
        {
            Position = position;
            GCost = int.MaxValue;
            HCost = 0;
            Parent = null;
        }
    }

    private bool[,] _walkable;
    private int _width;
    private int _height;

    private static readonly Vector2I[] Directions = new Vector2I[]
    {
        new Vector2I(0, -1),
        new Vector2I(0, 1),
        new Vector2I(-1, 0),
        new Vector2I(1, 0),
        new Vector2I(-1, -1),
        new Vector2I(1, -1),
        new Vector2I(-1, 1),
        new Vector2I(1, 1),
    };

    public AStarPathfinder(bool[,] walkableGrid)
    {
        _width = walkableGrid.GetLength(0);
        _height = walkableGrid.GetLength(1);
        _walkable = walkableGrid;
    }

    public List<Vector2I> FindPath(Vector2I start, Vector2I end)
    {
        if (!IsValid(start) || !IsValid(end))
            return new List<Vector2I>();

        if (!_walkable[start.X, start.Y] || !_walkable[end.X, end.Y])
            return new List<Vector2I>();

        var openList = new List<Node>();
        var closedSet = new HashSet<Vector2I>();
        var nodeMap = new Dictionary<Vector2I, Node>();

        var startNode = new Node(start);
        startNode.GCost = 0;
        startNode.HCost = Heuristic(start, end);

        openList.Add(startNode);
        nodeMap[start] = startNode;

        while (openList.Count > 0)
        {
            // Find node with lowest F cost
            Node current = openList[0];
            for (int i = 1; i < openList.Count; i++)
            {
                if (openList[i].FCost < current.FCost ||
                    (openList[i].FCost == current.FCost &&
                     openList[i].HCost < current.HCost))
                {
                    current = openList[i];
                }
            }

            openList.Remove(current);
            closedSet.Add(current.Position);

            // Reached the goal
            if (current.Position == end)
            {
                return ReconstructPath(current);
            }

            // Check each neighbor
            foreach (var dir in Directions)
            {
                Vector2I neighborPos = current.Position + dir;

                if (!IsValid(neighborPos) ||
                    !_walkable[neighborPos.X, neighborPos.Y] ||
                    closedSet.Contains(neighborPos))
                {
                    continue;
                }

                // Diagonal movement costs more (14 vs 10, approximating sqrt(2))
                int moveCost = (dir.X != 0 && dir.Y != 0) ? 14 : 10;
                int tentativeG = current.GCost + moveCost;

                if (!nodeMap.ContainsKey(neighborPos))
                {
                    var neighborNode = new Node(neighborPos);
                    neighborNode.GCost = tentativeG;
                    neighborNode.HCost = Heuristic(neighborPos, end);
                    neighborNode.Parent = current;

                    nodeMap[neighborPos] = neighborNode;
                    openList.Add(neighborNode);
                }
                else
                {
                    var neighborNode = nodeMap[neighborPos];
                    if (tentativeG < neighborNode.GCost)
                    {
                        neighborNode.GCost = tentativeG;
                        neighborNode.Parent = current;

                        if (!openList.Contains(neighborNode))
                        {
                            openList.Add(neighborNode);
                        }
                    }
                }
            }
        }

        // No path found
        return new List<Vector2I>();
    }

    private int Heuristic(Vector2I a, Vector2I b)
    {
        // Using diagonal distance heuristic
        int dx = Math.Abs(a.X - b.X);
        int dy = Math.Abs(a.Y - b.Y);
        return 10 * (dx + dy) + (14 - 2 * 10) * Math.Min(dx, dy);
    }

    private bool IsValid(Vector2I pos)
    {
        return pos.X >= 0 && pos.X < _width &&
               pos.Y >= 0 && pos.Y < _height;
    }

    private List<Vector2I> ReconstructPath(Node endNode)
    {
        var path = new List<Vector2I>();
        Node current = endNode;

        while (current != null)
        {
            path.Add(current.Position);
            current = current.Parent;
        }

        path.Reverse();
        return path;
    }
}
```

---

### Understanding the Cost Values

Why 10 and 14 for movement costs? These are integer approximations:
- Moving horizontally or vertically: cost = 10 (represents 1.0)
- Moving diagonally: cost = 14 (represents approximately 1.414, which is sqrt(2))

Using integers instead of floats avoids floating-point comparison issues and is faster.

---

### Combining Pathfinding with Steering

The best approach is to use pathfinding (NavigationAgent2D) to find the overall route, then use steering behaviors to follow that route smoothly:

```csharp
public partial class SmartEnemy : CharacterBody2D
{
    [Export] public float MaxSpeed = 200.0f;
    [Export] public float MaxForce = 10.0f;

    private NavigationAgent2D _navAgent;
    private Vector2 _velocity = Vector2.Zero;

    public override void _Ready()
    {
        _navAgent = GetNode<NavigationAgent2D>("NavigationAgent2D");
        _navAgent.PathDesiredDistance = 4.0f;
        _navAgent.TargetDesiredDistance = 4.0f;
        CallDeferred(MethodName.InitializeNavigation);
    }

    private void InitializeNavigation()
    {
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        if (player != null)
        {
            _navAgent.TargetPosition = player.GlobalPosition;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        // Update target to player position
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        if (player != null)
        {
            _navAgent.TargetPosition = player.GlobalPosition;
        }

        if (_navAgent.IsNavigationFinished())
        {
            _velocity = _velocity.MoveToward(Vector2.Zero, MaxForce);
            Velocity = _velocity;
            MoveAndSlide();
            return;
        }

        // Get the next waypoint from NavigationAgent2D
        Vector2 nextPos = _navAgent.GetNextPathPosition();

        // Use Arrive steering toward the waypoint
        Vector2 steering = Arrive(nextPos, 50.0f);

        // Apply steering
        _velocity += steering;
        if (_velocity.Length() > MaxSpeed)
        {
            _velocity = _velocity.Normalized() * MaxSpeed;
        }

        Velocity = _velocity;
        MoveAndSlide();
    }

    private Vector2 Arrive(Vector2 target, float slowingRadius)
    {
        Vector2 toTarget = target - GlobalPosition;
        float distance = toTarget.Length();

        if (distance < 1.0f)
            return -_velocity;

        float desiredSpeed = distance < slowingRadius
            ? MaxSpeed * (distance / slowingRadius)
            : MaxSpeed;

        Vector2 desired = toTarget.Normalized() * desiredSpeed;
        Vector2 steer = desired - _velocity;

        if (steer.Length() > MaxForce)
            steer = steer.Normalized() * MaxForce;

        return steer;
    }
}
```

## Summary
- A* finds the shortest path by combining actual distance (G cost) with an estimated distance to the goal (H cost).
- The F cost (G + H) determines which cell to explore next -- lower F cost cells are explored first.
- The heuristic function must never overestimate the actual distance to guarantee an optimal path.
- Integer costs (10 for cardinal, 14 for diagonal) avoid floating-point issues.
- Path reconstruction traces parent references from the goal back to the start.
- Combining A* or NavigationAgent2D with steering behaviors produces smooth, natural movement.

## Next Steps
In Lesson 47, you will learn about advanced navigation techniques including obstacle avoidance with raycasts, steering behaviors (seek, flee, arrive, wander), enemy behavior patterns, and debug visualization.
