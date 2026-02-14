using Godot;

public partial class PatrolEnemy : CharacterBody2D
{
    [Export] public float Speed = 60.0f;
    [Export] public float PatrolDistance = 100.0f;
    [Export] public float Gravity = 800.0f;

    private float _direction = 1.0f;
    private Vector2 _startPosition;
    private ColorRect _sprite;

    public override void _Ready()
    {
        _startPosition = GlobalPosition;
        _sprite = GetNode<ColorRect>("Sprite");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Apply gravity
        if (!IsOnFloor())
        {
            velocity.Y += Gravity * (float)delta;
        }

        // Patrol back and forth
        velocity.X = _direction * Speed;

        // Reverse direction at patrol boundaries
        if (GlobalPosition.X > _startPosition.X + PatrolDistance)
        {
            _direction = -1.0f;
        }
        else if (GlobalPosition.X < _startPosition.X - PatrolDistance)
        {
            _direction = 1.0f;
        }

        Velocity = velocity;
        MoveAndSlide();
    }
}
