using Godot;

/// <summary>
/// Chaser enemy: runs straight at the player and deals melee damage.
/// Red color, medium speed, medium health.
/// </summary>
public partial class EnemyChaser : BaseEnemy
{
    public override void _Ready()
    {
        base._Ready();
        ChangeState(new EnemyIdleState());
    }

    public override void PerformAttack(Node2D target)
    {
        base.PerformAttack(target);
        AudioManager.Instance.PlaySound("ChaserAttack");
    }
}
