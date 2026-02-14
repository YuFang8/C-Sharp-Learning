using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// High-level dungeon generator that orchestrates BSP generation,
/// map rendering, and entity placement.
/// </summary>
public partial class DungeonGenerator : Node2D
{
    [Export] public int DungeonWidth = 60;
    [Export] public int DungeonHeight = 40;
    [Export] public int MinRoomSize = 6;
    [Export] public int MaxRoomSize = 14;
    [Export] public int MaxSplits = 5;
    [Export] public int MaxEnemiesPerRoom = 3;
    [Export] public float ItemSpawnChance = 0.5f;
    [Export] public int TileSize = 16;

    private bool[,] _map;
    private List<Rect2I> _rooms = new();
    private RandomNumberGenerator _rng = new RandomNumberGenerator();
    private ulong _currentSeed;

    // Child node references
    private Node2D _tilesContainer;
    private Node2D _enemiesContainer;
    private Node2D _itemsContainer;

    [Signal]
    public delegate void DungeonGeneratedEventHandler(
        int roomCount, int enemyCount, int itemCount, ulong seed);

    public override void _Ready()
    {
        _tilesContainer = GetNode<Node2D>("TilesContainer");
        _enemiesContainer = GetNode<Node2D>("EnemiesContainer");
        _itemsContainer = GetNode<Node2D>("ItemsContainer");
    }

    /// <summary>
    /// Generates a complete new dungeon with rooms, corridors, enemies, and items.
    /// Returns the player spawn position in world coordinates.
    /// </summary>
    public Vector2 GenerateNewDungeon(ulong seed = 0)
    {
        // Clear previous dungeon
        ClearDungeon();

        // Set seed
        _currentSeed = seed == 0 ? GD.Randi() : seed;
        _rng.Seed = _currentSeed;

        // Generate rooms and corridors using BSP
        var bsp = new BspDungeonGenerator(MinRoomSize, MaxRoomSize);
        bsp.SetSeed(_currentSeed);

        var (rooms, corridors) = bsp.Generate(DungeonWidth, DungeonHeight, MaxSplits);
        _rooms = rooms;

        // Build the boolean map
        _map = new bool[DungeonWidth, DungeonHeight];
        CarveRooms(_map, rooms);
        CarveCorridors(_map, corridors);

        // Render the map using ColorRects
        RenderMap(_map);

        // Spawn enemies
        var enemyPositions = PlaceEnemies(rooms);
        int enemyCount = SpawnEnemies(enemyPositions);

        // Spawn items
        var itemPositions = PlaceItems(rooms);
        int itemCount = SpawnItems(itemPositions);

        // Player spawn in center of first room
        Vector2 playerSpawn = Vector2.Zero;
        if (rooms.Count > 0)
        {
            playerSpawn = GridToWorld(new Vector2I(
                rooms[0].Position.X + rooms[0].Size.X / 2,
                rooms[0].Position.Y + rooms[0].Size.Y / 2
            ));
        }

        EmitSignal(SignalName.DungeonGenerated,
                    rooms.Count, enemyCount, itemCount, _currentSeed);

        return playerSpawn;
    }

    private void ClearDungeon()
    {
        // Remove all tile visuals
        foreach (Node child in _tilesContainer.GetChildren())
        {
            child.QueueFree();
        }

        // Remove all enemies
        foreach (Node child in _enemiesContainer.GetChildren())
        {
            child.QueueFree();
        }

        // Remove all items
        foreach (Node child in _itemsContainer.GetChildren())
        {
            child.QueueFree();
        }
    }

    private void CarveRooms(bool[,] map, List<Rect2I> rooms)
    {
        foreach (var room in rooms)
        {
            for (int x = room.Position.X;
                 x < room.Position.X + room.Size.X; x++)
            {
                for (int y = room.Position.Y;
                     y < room.Position.Y + room.Size.Y; y++)
                {
                    if (x >= 0 && x < DungeonWidth &&
                        y >= 0 && y < DungeonHeight)
                    {
                        map[x, y] = true;
                    }
                }
            }
        }
    }

    private void CarveCorridors(bool[,] map,
                                 List<(Vector2I, Vector2I)> corridors)
    {
        foreach (var (start, end) in corridors)
        {
            var path = CreateLCorridor(start, end);
            foreach (var pos in path)
            {
                if (pos.X >= 0 && pos.X < DungeonWidth &&
                    pos.Y >= 0 && pos.Y < DungeonHeight)
                {
                    map[pos.X, pos.Y] = true;
                }
            }
        }
    }

    private List<Vector2I> CreateLCorridor(Vector2I start, Vector2I end)
    {
        var corridor = new List<Vector2I>();

        int x = start.X;
        int xDir = start.X < end.X ? 1 : -1;
        while (x != end.X)
        {
            corridor.Add(new Vector2I(x, start.Y));
            corridor.Add(new Vector2I(x, start.Y + 1));
            x += xDir;
        }

        int y = start.Y;
        int yDir = start.Y < end.Y ? 1 : -1;
        while (y != end.Y)
        {
            corridor.Add(new Vector2I(end.X, y));
            corridor.Add(new Vector2I(end.X + 1, y));
            y += yDir;
        }

        corridor.Add(new Vector2I(end.X, end.Y));

        return corridor;
    }

    private void RenderMap(bool[,] map)
    {
        Color wallColor = new Color(0.2f, 0.2f, 0.25f);
        Color floorColor = new Color(0.4f, 0.38f, 0.35f);
        Color floorAlt = new Color(0.42f, 0.4f, 0.37f);

        for (int x = 0; x < DungeonWidth; x++)
        {
            for (int y = 0; y < DungeonHeight; y++)
            {
                var rect = new ColorRect();
                rect.Size = new Vector2(TileSize, TileSize);
                rect.Position = new Vector2(x * TileSize, y * TileSize);

                if (map[x, y])
                {
                    // Checkerboard pattern for floor
                    rect.Color = (x + y) % 2 == 0 ? floorColor : floorAlt;
                }
                else
                {
                    rect.Color = wallColor;
                }

                _tilesContainer.AddChild(rect);
            }
        }
    }

    private List<Vector2I> PlaceEnemies(List<Rect2I> rooms)
    {
        var positions = new List<Vector2I>();

        // Skip room 0 (player spawn room)
        for (int i = 1; i < rooms.Count; i++)
        {
            int count = _rng.RandiRange(1, MaxEnemiesPerRoom);
            for (int e = 0; e < count; e++)
            {
                int ex = _rng.RandiRange(
                    rooms[i].Position.X + 1,
                    rooms[i].Position.X + rooms[i].Size.X - 2
                );
                int ey = _rng.RandiRange(
                    rooms[i].Position.Y + 1,
                    rooms[i].Position.Y + rooms[i].Size.Y - 2
                );
                positions.Add(new Vector2I(ex, ey));
            }
        }

        return positions;
    }

    private int SpawnEnemies(List<Vector2I> positions)
    {
        var enemyScene = GD.Load<PackedScene>("res://scenes/Enemy.tscn");
        if (enemyScene == null)
        {
            GD.PrintErr("Enemy scene not found");
            return 0;
        }

        foreach (var pos in positions)
        {
            var enemy = enemyScene.Instantiate<Node2D>();
            enemy.Position = GridToWorld(pos);
            _enemiesContainer.AddChild(enemy);
        }

        return positions.Count;
    }

    private List<Vector2I> PlaceItems(List<Rect2I> rooms)
    {
        var positions = new List<Vector2I>();

        for (int i = 1; i < rooms.Count; i++)
        {
            if (_rng.Randf() < ItemSpawnChance)
            {
                int ix = rooms[i].Position.X + rooms[i].Size.X / 2;
                int iy = rooms[i].Position.Y + rooms[i].Size.Y / 2;
                positions.Add(new Vector2I(ix, iy));
            }
        }

        return positions;
    }

    private int SpawnItems(List<Vector2I> positions)
    {
        var itemScene = GD.Load<PackedScene>("res://scenes/Collectible.tscn");
        if (itemScene == null)
        {
            GD.PrintErr("Collectible scene not found");
            return 0;
        }

        foreach (var pos in positions)
        {
            var item = itemScene.Instantiate<Node2D>();
            item.Position = GridToWorld(pos);
            _itemsContainer.AddChild(item);
        }

        return positions.Count;
    }

    public Vector2 GridToWorld(Vector2I gridPos)
    {
        return new Vector2(
            gridPos.X * TileSize + TileSize / 2.0f,
            gridPos.Y * TileSize + TileSize / 2.0f
        );
    }

    public Vector2I WorldToGrid(Vector2 worldPos)
    {
        return new Vector2I(
            (int)(worldPos.X / TileSize),
            (int)(worldPos.Y / TileSize)
        );
    }

    public bool IsWalkable(Vector2 worldPos)
    {
        var gridPos = WorldToGrid(worldPos);
        if (gridPos.X < 0 || gridPos.X >= DungeonWidth ||
            gridPos.Y < 0 || gridPos.Y >= DungeonHeight)
            return false;
        return _map[gridPos.X, gridPos.Y];
    }

    public ulong GetCurrentSeed()
    {
        return _currentSeed;
    }

    public List<Rect2I> GetRooms()
    {
        return _rooms;
    }

    public int GetPixelWidth()
    {
        return DungeonWidth * TileSize;
    }

    public int GetPixelHeight()
    {
        return DungeonHeight * TileSize;
    }
}
