using Godot;

/// <summary>
/// Idle state: enemy waits until the player enters detection range.
/// </summary>
public class EnemyIdleState : IEnemyState
{
    public string StateName => "Idle";
    private readonly float _detectionRange = 400.0f;

    public void Enter(BaseEnemy enemy)
    {
        enemy.SetSpriteAlpha(0.6f);
    }

    public void Update(BaseEnemy enemy, double delta)
    {
        Node2D player = enemy.GetPlayerTarget();
        if (player == null) return;

        float distance = enemy.GlobalPosition.DistanceTo(player.GlobalPosition);
        if (distance < _detectionRange)
        {
            enemy.ChangeState(new EnemyChaseState());
        }
    }

    public void Exit(BaseEnemy enemy)
    {
        enemy.SetSpriteAlpha(1.0f);
    }
}
