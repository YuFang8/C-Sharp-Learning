# Lesson 52: Dungeon Generation

## Learning Objectives
- Understand Binary Space Partition (BSP) and how it creates structured dungeon layouts
- Implement a BSP tree that recursively splits space into leaf nodes
- Place randomly sized rooms within each BSP leaf
- Connect rooms with L-shaped corridors by linking sibling leaves
- Render the dungeon using Godot's TileMapLayer
- Convert between grid coordinates and world coordinates

## Content

### Binary Space Partition (BSP) for Dungeons

BSP is the most popular algorithm for generating dungeon rooms. It works by recursively splitting a space into smaller sections, then placing a room inside each section.

#### How BSP Works

1. Start with one large rectangle (the entire dungeon).
2. Split it randomly either horizontally or vertically into two smaller rectangles.
3. Repeat the splitting on each sub-rectangle until they reach a minimum size.
4. Place a room inside each leaf (final) rectangle.
5. Connect rooms with corridors by linking sibling leaves.

#### BSP Implementation

```csharp
using System;
using System.Collections.Generic;

public class BspNode
{
    public int X, Y, Width, Height;
    public BspNode Left, Right;
    public Rect2I Room;
    public bool HasRoom = false;

    public BspNode(int x, int y, int width, int height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public bool IsLeaf => Left == null && Right == null;
}

public class BspDungeonGenerator
{
    private int _minRoomSize;
    private int _maxRoomSize;
    private int _minLeafSize;
    private RandomNumberGenerator _rng;
    private List<Rect2I> _rooms = new();
    private List<(Vector2I, Vector2I)> _corridors = new();

    public BspDungeonGenerator(int minRoomSize = 6, int maxRoomSize = 14,
                                int minLeafSize = 10)
    {
        _minRoomSize = minRoomSize;
        _maxRoomSize = maxRoomSize;
        _minLeafSize = minLeafSize;
        _rng = new RandomNumberGenerator();
    }

    public void SetSeed(ulong seed)
    {
        _rng.Seed = seed;
    }

    public (List<Rect2I> rooms, List<(Vector2I, Vector2I)> corridors)
        Generate(int width, int height, int maxSplits)
    {
        _rooms.Clear();
        _corridors.Clear();

        var root = new BspNode(1, 1, width - 2, height - 2);
        SplitNode(root, maxSplits);
        CreateRooms(root);
        CreateCorridors(root);

        return (_rooms, _corridors);
    }

    private void SplitNode(BspNode node, int remainingSplits)
    {
        if (remainingSplits <= 0)
            return;

        // Do not split if already too small
        if (node.Width < _minLeafSize * 2 && node.Height < _minLeafSize * 2)
            return;

        // Choose split direction
        bool splitHorizontal;
        if (node.Width < _minLeafSize * 2)
            splitHorizontal = true;
        else if (node.Height < _minLeafSize * 2)
            splitHorizontal = false;
        else
            splitHorizontal = _rng.Randf() > 0.5f;

        if (splitHorizontal)
        {
            if (node.Height < _minLeafSize * 2) return;

            int splitY = _rng.RandiRange(
                node.Y + _minLeafSize,
                node.Y + node.Height - _minLeafSize
            );

            node.Left = new BspNode(node.X, node.Y,
                                     node.Width, splitY - node.Y);
            node.Right = new BspNode(node.X, splitY,
                                      node.Width,
                                      node.Y + node.Height - splitY);
        }
        else
        {
            if (node.Width < _minLeafSize * 2) return;

            int splitX = _rng.RandiRange(
                node.X + _minLeafSize,
                node.X + node.Width - _minLeafSize
            );

            node.Left = new BspNode(node.X, node.Y,
                                     splitX - node.X, node.Height);
            node.Right = new BspNode(splitX, node.Y,
                                      node.X + node.Width - splitX,
                                      node.Height);
        }

        SplitNode(node.Left, remainingSplits - 1);
        SplitNode(node.Right, remainingSplits - 1);
    }

    private void CreateRooms(BspNode node)
    {
        if (node.IsLeaf)
        {
            // Create a room within this leaf
            int roomWidth = _rng.RandiRange(
                _minRoomSize,
                Math.Min(_maxRoomSize, node.Width - 2)
            );
            int roomHeight = _rng.RandiRange(
                _minRoomSize,
                Math.Min(_maxRoomSize, node.Height - 2)
            );

            int roomX = _rng.RandiRange(node.X + 1,
                                         node.X + node.Width - roomWidth - 1);
            int roomY = _rng.RandiRange(node.Y + 1,
                                         node.Y + node.Height - roomHeight - 1);

            node.Room = new Rect2I(roomX, roomY, roomWidth, roomHeight);
            node.HasRoom = true;
            _rooms.Add(node.Room);
            return;
        }

        if (node.Left != null)
            CreateRooms(node.Left);
        if (node.Right != null)
            CreateRooms(node.Right);
    }

    private void CreateCorridors(BspNode node)
    {
        if (node.IsLeaf)
            return;

        if (node.Left != null && node.Right != null)
        {
            // Get a room from each side
            var leftRoom = GetRoom(node.Left);
            var rightRoom = GetRoom(node.Right);

            if (leftRoom.HasValue && rightRoom.HasValue)
            {
                // Get the center of each room
                var leftCenter = new Vector2I(
                    leftRoom.Value.Position.X + leftRoom.Value.Size.X / 2,
                    leftRoom.Value.Position.Y + leftRoom.Value.Size.Y / 2
                );
                var rightCenter = new Vector2I(
                    rightRoom.Value.Position.X + rightRoom.Value.Size.X / 2,
                    rightRoom.Value.Position.Y + rightRoom.Value.Size.Y / 2
                );

                _corridors.Add((leftCenter, rightCenter));
            }
        }

        if (node.Left != null)
            CreateCorridors(node.Left);
        if (node.Right != null)
            CreateCorridors(node.Right);
    }

    private Rect2I? GetRoom(BspNode node)
    {
        if (node.HasRoom)
            return node.Room;

        Rect2I? leftRoom = node.Left != null ? GetRoom(node.Left) : null;
        Rect2I? rightRoom = node.Right != null ? GetRoom(node.Right) : null;

        if (leftRoom.HasValue && rightRoom.HasValue)
            return _rng.Randf() > 0.5f ? leftRoom : rightRoom;

        return leftRoom ?? rightRoom;
    }
}
```

#### Understanding the BSP Tree

```
                  Root (full dungeon)
                 /                   \
           Left Half              Right Half
          /         \            /           \
      Room A     Room B     Room C       Room D
```

Each pair of siblings gets connected by a corridor, ensuring the entire dungeon is connected.

---

### Connecting Rooms with Corridors

When BSP generates rooms, corridors connect them. The most common pattern is the L-shaped corridor.

#### L-Shaped Corridors

An L-shaped corridor goes horizontally first, then vertically (or vice versa):

```csharp
public List<Vector2I> CreateLCorridor(Vector2I start, Vector2I end)
{
    var corridor = new List<Vector2I>();

    // Go horizontal first
    int xDir = start.X < end.X ? 1 : -1;
    int x = start.X;
    while (x != end.X)
    {
        corridor.Add(new Vector2I(x, start.Y));
        // Make corridor 2 cells wide
        corridor.Add(new Vector2I(x, start.Y + 1));
        x += xDir;
    }

    // Then go vertical
    int yDir = start.Y < end.Y ? 1 : -1;
    int y = start.Y;
    while (y != end.Y)
    {
        corridor.Add(new Vector2I(end.X, y));
        corridor.Add(new Vector2I(end.X + 1, y));
        y += yDir;
    }

    return corridor;
}
```

#### Applying Corridors to the Map

```csharp
public void CarveCorridors(bool[,] map, List<(Vector2I, Vector2I)> corridors)
{
    foreach (var (start, end) in corridors)
    {
        var path = CreateLCorridor(start, end);
        foreach (var pos in path)
        {
            if (pos.X >= 0 && pos.X < map.GetLength(0) &&
                pos.Y >= 0 && pos.Y < map.GetLength(1))
            {
                map[pos.X, pos.Y] = true; // Carve floor
            }
        }
    }
}
```

---

### Rendering with TileMapLayer

Godot's `TileMapLayer` is ideal for rendering procedurally generated levels. Each cell in your dungeon map corresponds to a tile.

#### Setting Up a TileSet

For this project, we will use a simple TileSet with two tile types:
- Tile 0: Wall (dark color)
- Tile 1: Floor (lighter color)

You can create tiles programmatically in a TileSet resource.

#### Rendering the Dungeon

```csharp
public partial class DungeonRenderer : Node2D
{
    private TileMapLayer _tileMap;
    private int _tileSize = 32;

    // Source IDs for the tile set
    private const int WallTile = 0;
    private const int FloorTile = 1;

    public void RenderDungeon(bool[,] map, int width, int height)
    {
        _tileMap = GetNode<TileMapLayer>("TileMapLayer");

        _tileMap.Clear();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2I cellPos = new Vector2I(x, y);

                if (map[x, y])
                {
                    // Floor
                    _tileMap.SetCell(cellPos, 0, new Vector2I(FloorTile, 0));
                }
                else
                {
                    // Wall
                    _tileMap.SetCell(cellPos, 0, new Vector2I(WallTile, 0));
                }
            }
        }
    }
}
```

#### Converting Grid Coordinates to World Coordinates

```csharp
// Grid position to world position
public Vector2 GridToWorld(Vector2I gridPos)
{
    return new Vector2(gridPos.X * _tileSize + _tileSize / 2,
                        gridPos.Y * _tileSize + _tileSize / 2);
}

// World position to grid position
public Vector2I WorldToGrid(Vector2 worldPos)
{
    return new Vector2I(
        (int)(worldPos.X / _tileSize),
        (int)(worldPos.Y / _tileSize)
    );
}
```

## Summary
- **BSP (Binary Space Partition)** recursively divides space into smaller rectangles, then places rooms inside the leaves.
- **Split direction** is chosen based on the node's aspect ratio and randomness.
- **Room placement** creates a randomly sized room within each leaf, respecting minimum and maximum size constraints.
- **Corridor creation** connects sibling rooms by finding a room on each side of a split and linking their centers.
- **L-shaped corridors** carve a horizontal-then-vertical path between two points.
- **TileMapLayer** renders the boolean grid as tiles, using `SetCell` to assign wall or floor tiles.
- **Coordinate conversion** translates between grid indices and pixel positions.

## Next Steps
In the next lesson, you will learn how to populate the generated dungeon with enemies, items, and stairs, and add a minimap and configurable parameters.
