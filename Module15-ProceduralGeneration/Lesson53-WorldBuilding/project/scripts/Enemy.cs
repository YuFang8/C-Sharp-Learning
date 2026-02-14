using Godot;

/// <summary>
/// Simple enemy that wanders randomly within the dungeon.
/// When the player gets close, it chases.
/// </summary>
public partial class Enemy : Area2D
{
    [Export]
    public float WanderSpeed = 30.0f;

    [Export]
    public float ChaseSpeed = 60.0f;

    [Export]
    public float DetectionRange = 80.0f;

    private Vector2 _velocity = Vector2.Zero;
    private float _wanderTimer = 0.0f;
    private float _wanderInterval = 2.0f;
    private RandomNumberGenerator _rng = new RandomNumberGenerator();

    private static readonly Vector2[] WanderDirections = new Vector2[]
    {
        new Vector2(1, 0),
        new Vector2(-1, 0),
        new Vector2(0, 1),
        new Vector2(0, -1),
        Vector2.Zero, // Idle
    };

    public override void _Ready()
    {
        _rng.Randomize();
        _wanderTimer = _rng.RandfRange(0, _wanderInterval);
    }

    public override void _Process(double delta)
    {
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;

        if (player != null)
        {
            float distance = GlobalPosition.DistanceTo(player.GlobalPosition);

            if (distance < DetectionRange)
            {
                // Chase the player
                Vector2 direction = (player.GlobalPosition - GlobalPosition)
                    .Normalized();
                _velocity = direction * ChaseSpeed;
            }
            else
            {
                // Wander randomly
                _wanderTimer -= (float)delta;
                if (_wanderTimer <= 0)
                {
                    _wanderTimer = _wanderInterval;
                    int dirIndex = _rng.RandiRange(0, WanderDirections.Length - 1);
                    _velocity = WanderDirections[dirIndex] * WanderSpeed;
                }
            }
        }

        Position += _velocity * (float)delta;
    }
}
