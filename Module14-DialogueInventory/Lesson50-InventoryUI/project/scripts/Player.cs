using Godot;

/// <summary>
/// Player character with WASD top-down movement.
/// Movement is disabled while dialogue is active.
/// </summary>
public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed = 200.0f;

    public override void _PhysicsProcess(double delta)
    {
        // Disable movement while dialogue is active
        var dm = GetNode<DialogueManager>("/root/DialogueManager");
        if (dm != null && dm.IsActive)
        {
            Velocity = Vector2.Zero;
            MoveAndSlide();
            return;
        }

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

        // Clamp to screen
        Vector2 viewportSize = GetViewportRect().Size;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 16, viewportSize.X - 16),
            Mathf.Clamp(Position.Y, 16, viewportSize.Y - 16)
        );
    }
}
