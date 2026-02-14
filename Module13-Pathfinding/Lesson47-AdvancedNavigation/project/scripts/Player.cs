using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed = 250.0f;

    public override void _PhysicsProcess(double delta)
    {
        Vector2 inputDirection = Vector2.Zero;

        if (Input.IsActionPressed("move_left"))
            inputDirection.X -= 1;
        if (Input.IsActionPressed("move_right"))
            inputDirection.X += 1;
        if (Input.IsActionPressed("move_up"))
            inputDirection.Y -= 1;
        if (Input.IsActionPressed("move_down"))
            inputDirection.Y += 1;

        if (inputDirection.Length() > 0)
        {
            inputDirection = inputDirection.Normalized();
        }

        Velocity = inputDirection * Speed;
        MoveAndSlide();

        // Clamp to screen bounds
        Vector2 viewportSize = GetViewportRect().Size;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 16, viewportSize.X - 16),
            Mathf.Clamp(Position.Y, 16, viewportSize.Y - 16)
        );
    }
}
