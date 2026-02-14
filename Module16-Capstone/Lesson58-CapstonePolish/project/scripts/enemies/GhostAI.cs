using Godot;

public partial class GhostAI : BaseEnemy
{
    private float _phaseTimer = 0;

    public override void _Ready()
    {
        base._Ready();
        MaxHP = 25;
        CurrentHP = 25;
        Attack = 12;
        Defense = 0;
        Speed = 110.0f;
        DetectionRange = 300.0f;

        // Ghosts move through walls
        CollisionMask = 0;
        CollisionLayer = 2;
    }

    protected override void ChasePlayer(double delta)
    {
        Vector2 direction = (Target.GlobalPosition - GlobalPosition).Normalized();

        _phaseTimer += (float)delta;
        float yOffset = Mathf.Sin(_phaseTimer * 3.0f) * 0.5f;

        Position += direction * Speed * (float)delta;
        Position += new Vector2(0, yOffset);
    }
}
