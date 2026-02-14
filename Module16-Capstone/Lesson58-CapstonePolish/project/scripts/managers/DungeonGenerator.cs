using Godot;
using System.Collections.Generic;

public partial class DungeonGenerator : Node
{
    public const int TileSize = 32;
    public const int DungeonWidth = 60;
    public const int DungeonHeight = 40;
    public const int MinRoomSize = 5;
    public const int MaxRoomSize = 10;
    public const int MinRooms = 5;
    public const int MaxRooms = 9;
    public const int MaxPlacementAttempts = 100;

    private RandomNumberGenerator _rng = new();

    public DungeonData Generate(int floor)
    {
        _rng.Randomize();

        var data = new DungeonData(DungeonWidth, DungeonHeight);

        // Fill with walls
        for (int x = 0; x < DungeonWidth; x++)
        {
            for (int y = 0; y < DungeonHeight; y++)
            {
                data.Tiles[x, y] = DungeonData.TileType.Wall;
            }
        }

        // Generate rooms
        int targetRooms = _rng.RandiRange(MinRooms, MaxRooms);
        for (int i = 0; i < MaxPlacementAttempts && data.Rooms.Count < targetRooms; i++)
        {
            TryPlaceRoom(data);
        }

        if (data.Rooms.Count < 2)
        {
            ForcePlaceRooms(data, 2 - data.Rooms.Count);
        }

        // Connect rooms with corridors
        for (int i = 0; i < data.Rooms.Count - 1; i++)
        {
            ConnectRooms(data, data.Rooms[i], data.Rooms[i + 1]);
        }

        // Set start and stairs
        data.Rooms[0].IsStartRoom = true;
        data.Rooms[data.Rooms.Count - 1].HasStairs = true;

        data.PlayerSpawn = data.Rooms[0].Center;

        Vector2I stairsCenter = data.Rooms[data.Rooms.Count - 1].Center;
        data.StairsPosition = stairsCenter;
        data.Tiles[stairsCenter.X, stairsCenter.Y] = DungeonData.TileType.Stairs;

        // Place enemies
        int enemyCount = 3 + floor * 2;
        PlaceEnemies(data, enemyCount);

        // Place items
        int itemCount = 2 + floor;
        PlaceItems(data, Mathf.Min(itemCount, 8));

        // Locked door on every 3rd floor
        if (floor % 3 == 0 && data.Rooms.Count >= 4)
        {
            PlaceLockedDoor(data);
        }

        return data;
    }

    private void TryPlaceRoom(DungeonData data)
    {
        int width = _rng.RandiRange(MinRoomSize, MaxRoomSize);
        int height = _rng.RandiRange(MinRoomSize, MaxRoomSize);
        int x = _rng.RandiRange(1, DungeonWidth - width - 1);
        int y = _rng.RandiRange(1, DungeonHeight - height - 1);

        var newRoom = new Room(new Vector2I(x, y), new Vector2I(width, height));

        foreach (Room existing in data.Rooms)
        {
            Rect2I paddedExisting = new Rect2I(
                existing.Position - new Vector2I(1, 1),
                existing.Size + new Vector2I(2, 2)
            );

            if (paddedExisting.Intersects(newRoom.Bounds))
            {
                return;
            }
        }

        for (int rx = x; rx < x + width; rx++)
        {
            for (int ry = y; ry < y + height; ry++)
            {
                data.Tiles[rx, ry] = DungeonData.TileType.Floor;
            }
        }

        data.Rooms.Add(newRoom);
    }

    private void ForcePlaceRooms(DungeonData data, int count)
    {
        for (int i = 0; i < count; i++)
        {
            int x = 2 + i * 15;
            int y = 2;
            int width = 6;
            int height = 6;

            var room = new Room(new Vector2I(x, y), new Vector2I(width, height));

            for (int rx = x; rx < x + width; rx++)
            {
                for (int ry = y; ry < y + height; ry++)
                {
                    if (rx < DungeonWidth && ry < DungeonHeight)
                    {
                        data.Tiles[rx, ry] = DungeonData.TileType.Floor;
                    }
                }
            }

            data.Rooms.Add(room);
        }
    }

    private void ConnectRooms(DungeonData data, Room a, Room b)
    {
        Vector2I start = a.Center;
        Vector2I end = b.Center;

        int x = start.X;
        int step = x < end.X ? 1 : -1;

        while (x != end.X)
        {
            if (x >= 0 && x < DungeonWidth && start.Y >= 0 && start.Y < DungeonHeight)
            {
                if (data.Tiles[x, start.Y] == DungeonData.TileType.Wall)
                {
                    data.Tiles[x, start.Y] = DungeonData.TileType.Floor;
                }
            }
            x += step;
        }

        int y = start.Y;
        step = y < end.Y ? 1 : -1;

        while (y != end.Y)
        {
            if (end.X >= 0 && end.X < DungeonWidth && y >= 0 && y < DungeonHeight)
            {
                if (data.Tiles[end.X, y] == DungeonData.TileType.Wall)
                {
                    data.Tiles[end.X, y] = DungeonData.TileType.Floor;
                }
            }
            y += step;
        }
    }

    private void PlaceEnemies(DungeonData data, int count)
    {
        List<Vector2I> floorTiles = GetFloorTiles(data);
        floorTiles.RemoveAll(t => (t - data.PlayerSpawn).Length() < 5);

        for (int i = 0; i < count && floorTiles.Count > 0; i++)
        {
            int index = _rng.RandiRange(0, floorTiles.Count - 1);
            data.EnemySpawns.Add(floorTiles[index]);
            floorTiles.RemoveAt(index);
        }
    }

    private void PlaceItems(DungeonData data, int count)
    {
        List<Vector2I> floorTiles = GetFloorTiles(data);
        floorTiles.RemoveAll(t => data.EnemySpawns.Contains(t));

        for (int i = 0; i < count && floorTiles.Count > 0; i++)
        {
            int index = _rng.RandiRange(0, floorTiles.Count - 1);
            data.ItemSpawns.Add(floorTiles[index]);
            floorTiles.RemoveAt(index);
        }
    }

    private void PlaceLockedDoor(DungeonData data)
    {
        if (data.Rooms.Count < 4) return;

        Room doorRoom = data.Rooms[2];
        Vector2I doorPos = doorRoom.Position + new Vector2I(doorRoom.Size.X / 2, 0);

        if (doorPos.X >= 0 && doorPos.X < DungeonWidth
            && doorPos.Y >= 0 && doorPos.Y < DungeonHeight)
        {
            data.Tiles[doorPos.X, doorPos.Y] = DungeonData.TileType.LockedDoor;
        }
    }

    private List<Vector2I> GetFloorTiles(DungeonData data)
    {
        var tiles = new List<Vector2I>();
        for (int x = 0; x < data.Width; x++)
        {
            for (int y = 0; y < data.Height; y++)
            {
                if (data.Tiles[x, y] == DungeonData.TileType.Floor)
                {
                    tiles.Add(new Vector2I(x, y));
                }
            }
        }
        return tiles;
    }
}
