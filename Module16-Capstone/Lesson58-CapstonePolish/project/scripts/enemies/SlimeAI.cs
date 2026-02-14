using Godot;

public partial class SlimeAI : BaseEnemy
{
    private float _hopTimer = 0;
    private float _hopInterval = 0.8f;
    private bool _isHopping = false;

    public override void _Ready()
    {
        base._Ready();
        MaxHP = 20;
        CurrentHP = 20;
        Attack = 5;
        Defense = 0;
        Speed = 60.0f;
    }

    protected override void ChasePlayer(double delta)
    {
        _hopTimer -= (float)delta;

        if (_hopTimer <= 0)
        {
            _hopTimer = _hopInterval;
            _isHopping = true;

            Vector2 direction = (Target.GlobalPosition - GlobalPosition).Normalized();
            Velocity = direction * Speed * 2.5f;

            GetTree().CreateTimer(0.2).Timeout += () =>
            {
                _isHopping = false;
                Velocity = Vector2.Zero;
            };
        }

        if (_isHopping)
        {
            MoveAndSlide();
        }
    }
}
