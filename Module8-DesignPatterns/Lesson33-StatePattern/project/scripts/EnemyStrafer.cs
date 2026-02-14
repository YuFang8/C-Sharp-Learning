using Godot;

/// <summary>
/// Strafer enemy: circles around the player instead of charging directly.
/// Green color, high speed, low health.
/// </summary>
public partial class EnemyStrafer : BaseEnemy
{
    private float _strafeAngle = 0.0f;
    private float _strafeRadius = 150.0f;
    private float _strafeSpeed = 2.0f;

    public override void _Ready()
    {
        base._Ready();
        _strafeAngle = (float)GD.RandRange(0, Mathf.Tau);
        ChangeState(new EnemyIdleState());
    }

    public override void _PhysicsProcess(double delta)
    {
        // Override movement when in chase state to circle the player
        Node2D player = GetPlayerTarget();
        if (player != null && GetCurrentStateName() == "Chasing")
        {
            _strafeAngle += _strafeSpeed * (float)delta;
            Vector2 targetPos = player.GlobalPosition + new Vector2(
                Mathf.Cos(_strafeAngle) * _strafeRadius,
                Mathf.Sin(_strafeAngle) * _strafeRadius
            );

            Vector2 direction = (targetPos - GlobalPosition).Normalized();
            Velocity = direction * MoveSpeed;
            MoveAndSlide();
        }
        else
        {
            base._PhysicsProcess(delta);
        }
    }

    public override void PerformAttack(Node2D target)
    {
        base.PerformAttack(target);
        AudioManager.Instance.PlaySound("StraferAttack");
    }
}
