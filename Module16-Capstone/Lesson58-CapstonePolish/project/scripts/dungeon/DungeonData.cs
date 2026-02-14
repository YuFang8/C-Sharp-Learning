using Godot;
using System.Collections.Generic;

public class DungeonData
{
    public enum TileType
    {
        Wall = 0,
        Floor = 1,
        Door = 2,
        LockedDoor = 3,
        Stairs = 4,
    }

    public int Width { get; set; }
    public int Height { get; set; }
    public TileType[,] Tiles { get; set; }
    public List<Room> Rooms { get; set; } = new();
    public Vector2I PlayerSpawn { get; set; }
    public Vector2I StairsPosition { get; set; }
    public List<Vector2I> EnemySpawns { get; set; } = new();
    public List<Vector2I> ItemSpawns { get; set; } = new();

    public DungeonData(int width, int height)
    {
        Width = width;
        Height = height;
        Tiles = new TileType[width, height];
    }
}
