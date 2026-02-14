using Godot;

/// <summary>
/// Player character for the procedural dungeon.
/// WASD movement with camera follow.
/// </summary>
public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed = 150.0f;

    private Camera2D _camera;

    public override void _Ready()
    {
        _camera = GetNode<Camera2D>("Camera2D");
    }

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
    }

    /// <summary>
    /// Sets camera limits based on dungeon size.
    /// </summary>
    public void SetCameraLimits(int pixelWidth, int pixelHeight)
    {
        if (_camera == null)
            return;

        _camera.LimitLeft = 0;
        _camera.LimitTop = 0;
        _camera.LimitRight = pixelWidth;
        _camera.LimitBottom = pixelHeight;
    }
}
