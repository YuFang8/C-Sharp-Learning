using Godot;

/// <summary>
/// Chase state: enemy moves toward the player.
/// Transitions to Attack when close, back to Idle when far.
/// </summary>
public class EnemyChaseState : IEnemyState
{
    public string StateName => "Chasing";
    private readonly float _attackRange = 50.0f;
    private readonly float _loseRange = 600.0f;

    public void Enter(BaseEnemy enemy)
    {
        enemy.SetSpriteAlpha(1.0f);
    }

    public void Update(BaseEnemy enemy, double delta)
    {
        Node2D player = enemy.GetPlayerTarget();
        if (player == null) return;

        float distance = enemy.GlobalPosition.DistanceTo(player.GlobalPosition);

        // Move toward player
        Vector2 direction = (player.GlobalPosition - enemy.GlobalPosition).Normalized();
        enemy.Velocity = direction * enemy.MoveSpeed;
        enemy.MoveAndSlide();

        if (distance < _attackRange)
        {
            enemy.ChangeState(new EnemyAttackState());
        }
        else if (distance > _loseRange)
        {
            enemy.ChangeState(new EnemyIdleState());
        }
    }

    public void Exit(BaseEnemy enemy)
    {
    }
}
