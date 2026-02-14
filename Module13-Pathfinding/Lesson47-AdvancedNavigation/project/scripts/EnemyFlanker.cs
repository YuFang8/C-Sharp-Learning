using Godot;

/// <summary>
/// Flanker enemy: instead of going directly to the player, it tries to get behind them.
/// Calculates a flank position based on the player's movement direction.
/// </summary>
public partial class EnemyFlanker : CharacterBody2D
{
    [Export]
    public float Speed = 130.0f;

    [Export]
    public float MaxForce = 7.0f;

    [Export]
    public float FlankDistance = 120.0f;

    [Export]
    public float AttackRange = 60.0f;

    private NavigationAgent2D _navAgent;
    private Vector2 _steeringVelocity = Vector2.Zero;
    private bool _navigationReady = false;
    private Vector2 _lastPlayerVelocity = Vector2.Zero;
    private Vector2 _flankTarget = Vector2.Zero;
    private float _retargetTimer = 0.0f;
    private float _retargetInterval = 0.3f;

    private enum FlankerState
    {
        Flanking,    // Moving to position behind player
        Attacking,   // Close enough, moving directly to player
    }

    private FlankerState _state = FlankerState.Flanking;

    public override void _Ready()
    {
        _navAgent = GetNode<NavigationAgent2D>("NavigationAgent2D");
        _navAgent.PathDesiredDistance = 4.0f;
        _navAgent.TargetDesiredDistance = 4.0f;
        _navAgent.MaxSpeed = Speed;

        CallDeferred(MethodName.InitializeNavigation);
    }

    private void InitializeNavigation()
    {
        _navigationReady = true;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!_navigationReady)
            return;

        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        if (player == null)
            return;

        float distanceToPlayer = GlobalPosition.DistanceTo(player.GlobalPosition);

        // State transitions
        if (distanceToPlayer < AttackRange)
        {
            _state = FlankerState.Attacking;
        }
        else
        {
            _state = FlankerState.Flanking;
        }

        // Update target periodically (not every frame, for performance)
        _retargetTimer += (float)delta;
        if (_retargetTimer >= _retargetInterval)
        {
            _retargetTimer = 0.0f;
            UpdateTarget(player);
        }

        HandleMovement();
        DrawDebugPath(player);
    }

    private void UpdateTarget(Node2D player)
    {
        switch (_state)
        {
            case FlankerState.Flanking:
                _flankTarget = GetFlankPosition(player);
                _navAgent.TargetPosition = _flankTarget;
                break;

            case FlankerState.Attacking:
                _navAgent.TargetPosition = player.GlobalPosition;
                break;
        }
    }

    private Vector2 GetFlankPosition(Node2D player)
    {
        // Determine the direction "behind" the player
        Vector2 playerVelocity = Vector2.Zero;
        if (player is CharacterBody2D body)
        {
            playerVelocity = body.Velocity;
        }

        // Smooth the velocity tracking
        _lastPlayerVelocity = _lastPlayerVelocity.Lerp(playerVelocity, 0.3f);

        Vector2 behindDirection;

        if (_lastPlayerVelocity.Length() > 10.0f)
        {
            // Player is moving: go behind their movement direction
            behindDirection = -_lastPlayerVelocity.Normalized();
        }
        else
        {
            // Player is stationary: position ourselves on the opposite side from
            // where we currently are (try to circle around)
            Vector2 toPlayer = (player.GlobalPosition - GlobalPosition).Normalized();
            // Offset to the side for a flanking approach
            behindDirection = toPlayer.Rotated(Mathf.Pi * 0.75f);
        }

        Vector2 flankPos = player.GlobalPosition + behindDirection * FlankDistance;

        // Clamp to screen bounds
        Vector2 viewportSize = GetViewportRect().Size;
        flankPos.X = Mathf.Clamp(flankPos.X, 32, viewportSize.X - 32);
        flankPos.Y = Mathf.Clamp(flankPos.Y, 32, viewportSize.Y - 32);

        return flankPos;
    }

    private void HandleMovement()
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

        float currentSpeed = Speed;
        // Slow down when approaching flank position
        if (_state == FlankerState.Flanking && distance < 40.0f)
        {
            currentSpeed = Speed * (distance / 40.0f);
        }

        Vector2 desired = distance > 0.1f
            ? toTarget.Normalized() * currentSpeed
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
    }

    private void DrawDebugPath(Node2D player)
    {
        var debugDraw = GetTree().Root.FindChild("DebugDraw", true, false) as DebugDraw;
        if (debugDraw == null)
            return;

        Color pathColor = _state == FlankerState.Flanking
            ? new Color(0.5f, 0, 1)    // Purple for flanking
            : new Color(1, 0, 0.5f);   // Pink for attacking

        if (!_navAgent.IsNavigationFinished())
        {
            Vector2 nextPos = _navAgent.GetNextPathPosition();
            debugDraw.AddPath(
                new Vector2[] { GlobalPosition, nextPos },
                pathColor
            );
        }

        // Show the flank target position
        debugDraw.AddCircle(_flankTarget, 10.0f, new Color(0.5f, 0, 1, 0.5f));

        // Show line from player to flank target
        debugDraw.AddPath(
            new Vector2[] { player.GlobalPosition, _flankTarget },
            new Color(0.5f, 0, 1, 0.3f)
        );
    }
}
