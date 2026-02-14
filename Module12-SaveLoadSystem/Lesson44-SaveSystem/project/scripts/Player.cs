using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200.0f;
    [Export] public int Health = 100;
    [Export] public int MaxHealth = 100;

    public override void _PhysicsProcess(double delta)
    {
        // Movement: WASD
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = direction * Speed;
        MoveAndSlide();

        // Clamp to screen bounds
        var viewport = GetViewportRect().Size;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 16, viewport.X - 16),
            Mathf.Clamp(Position.Y, 16, viewport.Y - 16)
        );
    }
}
