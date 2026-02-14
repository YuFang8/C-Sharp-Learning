using Godot;

/// <summary>
/// Enemy chase state: moves directly toward the player.
/// Transitions to Attack when close enough to the player.
/// Transitions back to Patrol if the player moves out of detection range.
/// </summary>
public class EnemyChaseState : IState
{
    private readonly Enemy _enemy;
    private readonly StateMachine _stateMachine;

    public EnemyChaseState(Enemy enemy, StateMachine stateMachine)
    {
        _enemy = enemy;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        // Visual feedback: orange color when chasing
        var sprite = _enemy.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1.0f, 0.6f, 0.0f, 1.0f); // Orange
    }

    public void Exit()
    {
    }

    public void Update(double delta)
    {
        if (_enemy.PlayerNode == null || !GodotObject.IsInstanceValid(_enemy.PlayerNode))
        {
            _stateMachine.TransitionTo("Patrol");
            return;
        }

        float distanceToPlayer = _enemy.GlobalPosition.DistanceTo(_enemy.PlayerNode.GlobalPosition);

        // Close enough to attack?
        if (distanceToPlayer <= _enemy.AttackRange)
        {
            _stateMachine.TransitionTo("Attack");
            return;
        }

        // Player escaped detection range?
        if (distanceToPlayer > _enemy.DetectionRange * 1.5f)
        {
            _stateMachine.TransitionTo("Patrol");
        }
    }

    public void PhysicsUpdate(double delta)
    {
        if (_enemy.PlayerNode == null || !GodotObject.IsInstanceValid(_enemy.PlayerNode))
        {
            _enemy.Velocity = Vector2.Zero;
            _enemy.MoveAndSlide();
            return;
        }

        Vector2 direction = (_enemy.PlayerNode.GlobalPosition - _enemy.GlobalPosition).Normalized();
        _enemy.Velocity = direction * _enemy.ChaseSpeed;
        _enemy.MoveAndSlide();
    }
}
