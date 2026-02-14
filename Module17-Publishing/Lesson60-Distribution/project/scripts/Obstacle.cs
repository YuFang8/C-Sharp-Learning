using Godot;

public partial class Obstacle : Area2D
{
    [Export]
    public float FallSpeed = 200.0f;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += new Vector2(0, FallSpeed * (float)delta);

        // Remove when off screen
        if (Position.Y > 800)
        {
            QueueFree();
        }
    }

    public void SetColor(Color color)
    {
        var sprite = GetNodeOrNull<ColorRect>("Sprite");
        if (sprite != null)
        {
            sprite.Color = color;
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            player.Die();
            QueueFree();
        }
    }
}
