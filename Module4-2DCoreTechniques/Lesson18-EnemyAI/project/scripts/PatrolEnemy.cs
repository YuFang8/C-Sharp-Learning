using Godot;

/// <summary>
/// Simple patrol enemy that walks back and forth between two points.
/// Uses horizontal movement only (top-down style, no gravity).
/// </summary>
public partial class PatrolEnemy : CharacterBody2D
{
    [Export] public float Speed = 100.0f;
    [Export] public float PatrolDistance = 150.0f;

    private Vector2 _startPosition;
    private int _direction = 1;

    public override void _Ready()
    {
        _startPosition = Position;
    }

    public override void _PhysicsProcess(double delta)
    {
        // Move horizontally
        Velocity = new Vector2(_direction * Speed, 0);

        // Check if we need to turn around
        float distanceFromStart = Position.X - _startPosition.X;
        if (Mathf.Abs(distanceFromStart) > PatrolDistance)
        {
            _direction *= -1;
        }

        // Turn around on wall collision
        if (IsOnWall())
        {
            _direction *= -1;
        }

        MoveAndSlide();
    }
}
