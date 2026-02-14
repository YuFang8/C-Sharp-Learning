using Godot;

/// <summary>
/// Chaser enemy: always follows the player directly using NavigationAgent2D.
/// The simplest and most aggressive enemy type.
/// </summary>
public partial class EnemyChaser : CharacterBody2D
{
    [Export]
    public float Speed = 150.0f;

    [Export]
    public float MaxForce = 8.0f;

    private NavigationAgent2D _navAgent;
    private Vector2 _steeringVelocity = Vector2.Zero;
    private bool _navigationReady = false;

    public override void _Ready()
    {
        _navAgent = GetNode<NavigationAgent2D>("NavigationAgent2D");
        _navAgent.PathDesiredDistance = 4.0f;
        _navAgent.TargetDesiredDistance = 4.0f;
        _navAgent.MaxSpeed = Speed;

        // Navigation is not available until after the first frame
        CallDeferred(MethodName.InitializeNavigation);
    }

    private void InitializeNavigation()
    {
        _navigationReady = true;
        UpdateTarget();
    }

    private void UpdateTarget()
    {
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        if (player != null)
        {
            _navAgent.TargetPosition = player.GlobalPosition;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!_navigationReady)
            return;

        // Update the target position to the player every frame
        UpdateTarget();

        if (_navAgent.IsNavigationFinished())
        {
            _steeringVelocity = _steeringVelocity.MoveToward(Vector2.Zero, MaxForce);
            Velocity = _steeringVelocity;
            MoveAndSlide();
            return;
        }

        // Get the next point on the navigation path
        Vector2 nextPosition = _navAgent.GetNextPathPosition();

        // Use arrive steering toward the next position
        Vector2 toTarget = nextPosition - GlobalPosition;
        float distance = toTarget.Length();

        float desiredSpeed = Speed;
        if (distance < 50.0f)
        {
            desiredSpeed = Speed * (distance / 50.0f);
        }

        Vector2 desired = distance > 0.1f
            ? toTarget.Normalized() * desiredSpeed
            : Vector2.Zero;

        Vector2 steering = desired - _steeringVelocity;
        if (steering.Length() > MaxForce)
        {
            steering = steering.Normalized() * MaxForce;
        }

        _steeringVelocity += steering;
        if (_steeringVelocity.Length() > Speed)
        {
            _steeringVelocity = _steeringVelocity.Normalized() * Speed;
        }

        Velocity = _steeringVelocity;
        MoveAndSlide();

        // Debug drawing
        DrawDebugPath();
    }

    private void DrawDebugPath()
    {
        var debugDraw = GetTree().Root.FindChild("DebugDraw", true, false) as DebugDraw;
        if (debugDraw == null)
            return;

        // Draw a line from the enemy to its next nav point
        Vector2 nextPos = _navAgent.GetNextPathPosition();
        debugDraw.AddPath(
            new Vector2[] { GlobalPosition, nextPos },
            new Color(1, 0, 0) // Red for chaser
        );

        debugDraw.AddCircle(GlobalPosition, 8.0f, new Color(1, 0, 0));
    }
}
