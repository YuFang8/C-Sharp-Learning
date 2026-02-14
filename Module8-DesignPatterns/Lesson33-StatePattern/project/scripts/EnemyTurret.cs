using Godot;

/// <summary>
/// Turret enemy: stationary, attacks the player from long range.
/// Purple color, zero speed, high health.
/// </summary>
public partial class EnemyTurret : BaseEnemy
{
    public override void _Ready()
    {
        base._Ready();
        ChangeState(new TurretIdleState());
    }

    public override void PerformAttack(Node2D target)
    {
        base.PerformAttack(target);
        AudioManager.Instance.PlaySound("TurretShot");
    }
}

/// <summary>
/// Custom idle state for turrets. Detects at longer range.
/// </summary>
public class TurretIdleState : IEnemyState
{
    public string StateName => "Idle";
    private readonly float _detectionRange = 500.0f;

    public void Enter(BaseEnemy enemy)
    {
        enemy.SetSpriteAlpha(0.7f);
    }

    public void Update(BaseEnemy enemy, double delta)
    {
        Node2D player = enemy.GetPlayerTarget();
        if (player == null) return;

        float distance = enemy.GlobalPosition.DistanceTo(player.GlobalPosition);
        if (distance < _detectionRange)
        {
            enemy.ChangeState(new TurretAttackState());
        }
    }

    public void Exit(BaseEnemy enemy)
    {
        enemy.SetSpriteAlpha(1.0f);
    }
}

/// <summary>
/// Custom attack state for turrets. Attacks at range without moving.
/// </summary>
public class TurretAttackState : IEnemyState
{
    public string StateName => "Attacking";
    private readonly float _attackCooldown = 2.0f;
    private float _timer = 0.0f;
    private readonly float _attackRange = 500.0f;
    private readonly float _disengageRange = 600.0f;

    public void Enter(BaseEnemy enemy)
    {
        _timer = 0.0f;
        enemy.SetSpriteAlpha(1.0f);
    }

    public void Update(BaseEnemy enemy, double delta)
    {
        Node2D player = enemy.GetPlayerTarget();
        if (player == null) return;

        float distance = enemy.GlobalPosition.DistanceTo(player.GlobalPosition);

        // Turret does not move
        enemy.Velocity = Vector2.Zero;

        _timer += (float)delta;
        if (_timer >= _attackCooldown && distance <= _attackRange)
        {
            enemy.PerformAttack(player);
            _timer = 0.0f;
        }

        if (distance > _disengageRange)
        {
            enemy.ChangeState(new TurretIdleState());
        }
    }

    public void Exit(BaseEnemy enemy)
    {
    }
}
