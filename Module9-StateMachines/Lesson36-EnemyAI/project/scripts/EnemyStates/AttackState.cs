using Godot;

/// <summary>
/// Enemy attack state: deals damage to the player at regular intervals.
/// Transitions back to Chase if the player moves out of attack range.
/// Transitions to Patrol if the player is destroyed.
/// </summary>
public class EnemyAttackState : IState
{
    private readonly Enemy _enemy;
    private readonly StateMachine _stateMachine;

    private float _attackTimer;
    private float _attackCooldown = 0.8f;
    private bool _canAttack = true;

    public EnemyAttackState(Enemy enemy, StateMachine stateMachine)
    {
        _enemy = enemy;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _attackTimer = 0.0f;
        _canAttack = true;

        // Visual feedback: bright red when attacking
        var sprite = _enemy.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1.0f, 0.0f, 0.0f, 1.0f); // Bright red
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

        // Player moved out of attack range?
        if (distanceToPlayer > _enemy.AttackRange * 1.2f)
        {
            _stateMachine.TransitionTo("Chase");
            return;
        }

        // Attack cooldown
        if (!_canAttack)
        {
            _attackTimer += (float)delta;
            if (_attackTimer >= _attackCooldown)
            {
                _canAttack = true;
                _attackTimer = 0.0f;
            }
        }

        // Perform attack
        if (_canAttack)
        {
            PerformAttack();
            _canAttack = false;
        }
    }

    public void PhysicsUpdate(double delta)
    {
        // Stop moving while attacking
        _enemy.Velocity = Vector2.Zero;
        _enemy.MoveAndSlide();
    }

    private void PerformAttack()
    {
        if (_enemy.PlayerNode != null && _enemy.PlayerNode.HasMethod("TakeDamage"))
        {
            _enemy.PlayerNode.Call("TakeDamage", _enemy.AttackDamage);
            GD.Print($"{_enemy.Name} attacked player for {_enemy.AttackDamage} damage!");

            // Brief scale pulse for attack visual
            var tween = _enemy.CreateTween();
            tween.TweenProperty(_enemy, "scale", new Vector2(1.3f, 1.3f), 0.1f);
            tween.TweenProperty(_enemy, "scale", new Vector2(1.0f, 1.0f), 0.1f);
        }
    }
}
