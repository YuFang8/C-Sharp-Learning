using Godot;

/// <summary>
/// Attack state: enemy deals damage to the player on a cooldown timer.
/// Disengages back to Chase if the player moves away.
/// </summary>
public class EnemyAttackState : IEnemyState
{
    public string StateName => "Attacking";
    private readonly float _attackCooldown = 1.0f;
    private float _timer = 0.0f;
    private readonly float _disengageRange = 80.0f;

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

        // Slow approach while attacking
        Vector2 direction = (player.GlobalPosition - enemy.GlobalPosition).Normalized();
        enemy.Velocity = direction * (enemy.MoveSpeed * 0.3f);
        enemy.MoveAndSlide();

        // Attack on cooldown
        _timer += (float)delta;
        if (_timer >= _attackCooldown)
        {
            enemy.PerformAttack(player);
            _timer = 0.0f;
        }

        // Disengage if player escapes
        if (distance > _disengageRange)
        {
            enemy.ChangeState(new EnemyChaseState());
        }
    }

    public void Exit(BaseEnemy enemy)
    {
    }
}
