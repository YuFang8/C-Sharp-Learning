using Godot;

public partial class SkeletonAI : BaseEnemy
{
    public override void _Ready()
    {
        base._Ready();
        MaxHP = 40;
        CurrentHP = 40;
        Attack = 10;
        Defense = 3;
        Speed = 90.0f;
        AttackCooldown = 0.8f;
    }
}
