using Godot;

/// <summary>
/// Enemy patrol state: moves between waypoints (or random positions).
/// Transitions to Chase when the player gets within detection range.
/// </summary>
public class EnemyPatrolState : IState
{
    private readonly Enemy _enemy;
    private readonly StateMachine _stateMachine;

    private Vector2 _patrolTarget;
    private float _waitTimer;
    private float _waitDuration = 1.5f;
    private bool _isWaiting;

    public EnemyPatrolState(Enemy enemy, StateMachine stateMachine)
    {
        _enemy = enemy;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _isWaiting = false;
        PickNewPatrolTarget();

        // Visual feedback: normal red color
        var sprite = _enemy.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1.0f, 0.2f, 0.2f, 1.0f);
    }

    public void Exit()
    {
    }

    public void Update(double delta)
    {
        // Check if player is within detection range
        if (_enemy.PlayerNode != null && GodotObject.IsInstanceValid(_enemy.PlayerNode))
        {
            float distanceToPlayer = _enemy.GlobalPosition.DistanceTo(_enemy.PlayerNode.GlobalPosition);
            if (distanceToPlayer <= _enemy.DetectionRange)
            {
                _stateMachine.TransitionTo("Chase");
                return;
            }
        }

        if (_isWaiting)
        {
            _waitTimer += (float)delta;
            if (_waitTimer >= _waitDuration)
            {
                _isWaiting = false;
                PickNewPatrolTarget();
            }
        }
    }

    public void PhysicsUpdate(double delta)
    {
        if (_isWaiting)
        {
            _enemy.Velocity = Vector2.Zero;
            _enemy.MoveAndSlide();
            return;
        }

        float distanceToTarget = _enemy.GlobalPosition.DistanceTo(_patrolTarget);

        if (distanceToTarget < 10.0f)
        {
            // Arrived at patrol target, wait before picking a new one
            _isWaiting = true;
            _waitTimer = 0.0f;
            _enemy.Velocity = Vector2.Zero;
        }
        else
        {
            Vector2 direction = (_patrolTarget - _enemy.GlobalPosition).Normalized();
            _enemy.Velocity = direction * _enemy.PatrolSpeed;
        }

        _enemy.MoveAndSlide();
    }

    private void PickNewPatrolTarget()
    {
        // Pick a random point within the patrol area around the enemy's starting position
        float offsetX = (float)GD.RandRange(-150.0, 150.0);
        float offsetY = (float)GD.RandRange(-150.0, 150.0);
        _patrolTarget = _enemy.StartPosition + new Vector2(offsetX, offsetY);

        // Clamp to viewport bounds
        var viewport = _enemy.GetViewportRect().Size;
        _patrolTarget.X = Mathf.Clamp(_patrolTarget.X, 50, viewport.X - 50);
        _patrolTarget.Y = Mathf.Clamp(_patrolTarget.Y, 50, viewport.Y - 50);
    }
}
