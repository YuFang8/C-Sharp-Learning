using Godot;

public class Room
{
    public Vector2I Position { get; set; }
    public Vector2I Size { get; set; }
    public bool HasStairs { get; set; }
    public bool HasLockedDoor { get; set; }
    public bool IsStartRoom { get; set; }

    public Vector2I Center => Position + Size / 2;

    public Rect2I Bounds => new Rect2I(Position, Size);

    public Room(Vector2I position, Vector2I size)
    {
        Position = position;
        Size = size;
    }
}
