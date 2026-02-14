using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200.0f;
    [Export] public float JumpVelocity = -350.0f;
    [Export] public float Gravity = 800.0f;

    [Signal]
    public delegate void DiedEventHandler();

    private ColorRect _sprite;
    private Vector2 _startPosition;

    public override void _Ready()
    {
        _sprite = GetNode<ColorRect>("Sprite");
        _startPosition = GlobalPosition;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Apply gravity
        if (!IsOnFloor())
        {
            velocity.Y += Gravity * (float)delta;
        }

        // Handle jump
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
        }

        // Horizontal movement
        float direction = Input.GetAxis("move_left", "move_right");
        if (direction != 0)
        {
            velocity.X = direction * Speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0, Speed * 0.5f);
        }

        // Simple color feedback: blue on ground, lighter blue in air
        if (IsOnFloor())
        {
            _sprite.Color = new Color(0.2f, 0.4f, 1.0f, 1.0f);
        }
        else
        {
            _sprite.Color = new Color(0.4f, 0.6f, 1.0f, 1.0f);
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    public void Respawn()
    {
        GlobalPosition = _startPosition;
        Velocity = Vector2.Zero;
    }

    public void SetStartPosition(Vector2 position)
    {
        _startPosition = position;
    }
}
