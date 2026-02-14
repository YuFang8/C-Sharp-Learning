using Godot;

public partial class CombatManager : Node
{
    public void ProcessAttack(int attackPower, BaseEnemy target)
    {
        if (target == null || !IsInstanceValid(target)) return;
        target.TakeDamage(attackPower);
    }

    public void ProcessEnemyAttack(int attackPower, PlayerController player)
    {
        if (player == null || !IsInstanceValid(player)) return;
        player.TakeDamage(attackPower);
    }

    public static int CalculateDamage(int attack, int defense)
    {
        return Mathf.Max(1, attack - defense);
    }
}
