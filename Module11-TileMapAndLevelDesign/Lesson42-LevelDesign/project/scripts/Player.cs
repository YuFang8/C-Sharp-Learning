using Godot;

/// <summary>
/// Simple player character for the TileMap demo.
/// Moves with WASD, collides with wall tiles.
/// </summary>
public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200.0f;

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = direction * Speed;
        MoveAndSlide();
    }
}
