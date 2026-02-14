using Godot;

/// <summary>
/// Patrol enemy: walks between waypoints in sequence.
/// When the player enters detection range, switches to chase mode.
/// Returns to patrol when the player leaves detection range.
/// </summary>
public partial class EnemyPatrol : CharacterBody2D
{
    [Export]
    public float PatrolSpeed = 80.0f;

    [Export]
    public float ChaseSpeed = 160.0f;

    [Export]
    public float DetectionRange = 200.0f;

    [Export]
    public float MaxForce = 6.0f;

    [Export]
    public Vector2[] Waypoints = new Vector2[]
    {
        new Vector2(100, 100),
        new Vector2(400, 100),
        new Vector2(400, 300),
        new Vector2(100, 300),
    };

    private enum PatrolState
    {
        Patrolling,
        Chasing,
        Returning,
    }

    private NavigationAgent2D _navAgent;
    private Vector2 _steeringVelocity = Vector2.Zero;
    private PatrolState _state = PatrolState.Patrolling;
    private int _currentWaypointIndex = 0;
    private bool _navigationReady = false;
    private float _waitTimer = 0.0f;
    private float _waitDuration = 1.0f;
    private bool _waiting = false;

    public override void _Ready()
    {
        _navAgent = GetNode<NavigationAgent2D>("NavigationAgent2D");
        _navAgent.PathDesiredDistance = 4.0f;
        _navAgent.TargetDesiredDistance = 10.0f;
        _navAgent.MaxSpeed = ChaseSpeed;

        CallDeferred(MethodName.InitializeNavigation);
    }

    private void InitializeNavigation()
    {
        _navigationReady = true;
        if (Waypoints.Length > 0)
        {
            _navAgent.TargetPosition = Waypoints[0];
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!_navigationReady)
            return;

        // Check distance to player
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        float distanceToPlayer = float.MaxValue;
        if (player != null)
        {
            distanceToPlayer = GlobalPosition.DistanceTo(player.GlobalPosition);
        }

        // State transitions
        switch (_state)
        {
            case PatrolState.Patrolling:
                if (distanceToPlayer < DetectionRange && player != null)
                {
                    _state = PatrolState.Chasing;
                    _waiting = false;
                }
                break;

            case PatrolState.Chasing:
                if (distanceToPlayer > DetectionRange * 1.5f)
                {
                    _state = PatrolState.Returning;
                    // Return to the nearest waypoint
                    _currentWaypointIndex = GetNearestWaypointIndex();
                    _navAgent.TargetPosition = Waypoints[_currentWaypointIndex];
                }
                break;

            case PatrolState.Returning:
                if (distanceToPlayer < DetectionRange && player != null)
                {
                    _state = PatrolState.Chasing;
                }
                else if (_navAgent.IsNavigationFinished())
                {
                    _state = PatrolState.Patrolling;
                }
                break;
        }

        // Execute current state
        switch (_state)
        {
            case PatrolState.Patrolling:
                HandlePatrol(delta);
                break;
            case PatrolState.Chasing:
                HandleChase(player);
                break;
            case PatrolState.Returning:
                HandleMovement(PatrolSpeed);
                break;
        }

        DrawDebugPath();
    }

    private void HandlePatrol(double delta)
    {
        if (Waypoints.Length == 0)
            return;

        if (_waiting)
        {
            _waitTimer -= (float)delta;
            if (_waitTimer <= 0)
            {
                _waiting = false;
                AdvanceWaypoint();
            }
            // Slow to a stop while waiting
            _steeringVelocity = _steeringVelocity.MoveToward(Vector2.Zero, MaxForce);
            Velocity = _steeringVelocity;
            MoveAndSlide();
            return;
        }

        _navAgent.TargetPosition = Waypoints[_currentWaypointIndex];

        if (_navAgent.IsNavigationFinished() ||
            GlobalPosition.DistanceTo(Waypoints[_currentWaypointIndex]) < 15.0f)
        {
            _waiting = true;
            _waitTimer = _waitDuration;
            return;
        }

        HandleMovement(PatrolSpeed);
    }

    private void HandleChase(Node2D player)
    {
        if (player == null)
            return;

        _navAgent.TargetPosition = player.GlobalPosition;
        HandleMovement(ChaseSpeed);
    }

    private void HandleMovement(float speed)
    {
        if (_navAgent.IsNavigationFinished())
        {
            _steeringVelocity = _steeringVelocity.MoveToward(Vector2.Zero, MaxForce);
            Velocity = _steeringVelocity;
            MoveAndSlide();
            return;
        }

        Vector2 nextPosition = _navAgent.GetNextPathPosition();
        Vector2 toTarget = nextPosition - GlobalPosition;
        float distance = toTarget.Length();

        Vector2 desired = distance > 0.1f
            ? toTarget.Normalized() * speed
            : Vector2.Zero;

        Vector2 steering = desired - _steeringVelocity;
        if (steering.Length() > MaxForce)
        {
            steering = steering.Normalized() * MaxForce;
        }

        _steeringVelocity += steering;
        if (_steeringVelocity.Length() > speed)
        {
            _steeringVelocity = _steeringVelocity.Normalized() * speed;
        }

        Velocity = _steeringVelocity;
        MoveAndSlide();
    }

    private void AdvanceWaypoint()
    {
        _currentWaypointIndex = (_currentWaypointIndex + 1) % Waypoints.Length;
        _navAgent.TargetPosition = Waypoints[_currentWaypointIndex];
    }

    private int GetNearestWaypointIndex()
    {
        int nearest = 0;
        float nearestDist = float.MaxValue;

        for (int i = 0; i < Waypoints.Length; i++)
        {
            float dist = GlobalPosition.DistanceTo(Waypoints[i]);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = i;
            }
        }

        return nearest;
    }

    private void DrawDebugPath()
    {
        var debugDraw = GetTree().Root.FindChild("DebugDraw", true, false) as DebugDraw;
        if (debugDraw == null)
            return;

        // Show detection range
        debugDraw.AddCircle(GlobalPosition, DetectionRange, new Color(1, 1, 0, 0.5f));

        // Show path color based on state
        Color pathColor = _state switch
        {
            PatrolState.Patrolling => new Color(1, 1, 0),  // Yellow
            PatrolState.Chasing => new Color(1, 0.5f, 0),  // Orange
            PatrolState.Returning => new Color(0, 1, 1),   // Cyan
            _ => new Color(1, 1, 1),
        };

        if (!_navAgent.IsNavigationFinished())
        {
            Vector2 nextPos = _navAgent.GetNextPathPosition();
            debugDraw.AddPath(
                new Vector2[] { GlobalPosition, nextPos },
                pathColor
            );
        }

        // Draw waypoints
        foreach (var wp in Waypoints)
        {
            debugDraw.AddCircle(wp, 6.0f, new Color(1, 1, 0, 0.3f));
        }
    }
}
