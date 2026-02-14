using Godot;

public partial class BossAI : BaseEnemy
{
    private float _chargeTimer = 5.0f;
    private float _chargeCooldown = 5.0f;
    private bool _isCharging = false;
    private float _chargeSpeed = 400.0f;
    private float _chargeDuration = 0.5f;
    private float _chargeTimeLeft = 0;
    private Vector2 _chargeDirection;
    private Label _hpLabel;

    public override void _Ready()
    {
        base._Ready();
        MaxHP = 200;
        CurrentHP = 200;
        Attack = 20;
        Defense = 8;
        Speed = 50.0f;
        AttackRange = 50.0f;
        DetectionRange = 400.0f;

        _hpLabel = new Label();
        _hpLabel.Position = new Vector2(-30, -50);
        _hpLabel.AddThemeColorOverride("font_color", new Color(1, 0.3f, 0.3f));
        AddChild(_hpLabel);
        UpdateHPLabel();
    }

    protected override void UpdateAI(double delta)
    {
        UpdateHPLabel();

        if (_isCharging)
        {
            HandleCharge(delta);
            return;
        }

        _chargeTimer -= (float)delta;
        if (_chargeTimer <= 0 && Target != null)
        {
            StartCharge();
            _chargeTimer = _chargeCooldown;
            return;
        }

        base.UpdateAI(delta);
    }

    private void StartCharge()
    {
        _isCharging = true;
        _chargeTimeLeft = _chargeDuration;
        _chargeDirection = (Target.GlobalPosition - GlobalPosition).Normalized();
        Sprite.Color = new Color(1, 1, 0, 1);
    }

    private void HandleCharge(double delta)
    {
        _chargeTimeLeft -= (float)delta;

        Velocity = _chargeDirection * _chargeSpeed;
        MoveAndSlide();

        if (Target != null && IsInstanceValid(Target))
        {
            float dist = GlobalPosition.DistanceTo(Target.GlobalPosition);
            if (dist < 40)
            {
                Target.TakeDamage(Attack * 2);
            }
        }

        if (_chargeTimeLeft <= 0)
        {
            _isCharging = false;
            Sprite.Color = NormalColor;
        }
    }

    private void UpdateHPLabel()
    {
        if (_hpLabel != null)
        {
            _hpLabel.Text = "HP: " + CurrentHP + "/" + MaxHP;
        }
    }

    protected override void Die()
    {
        var gameManager = GetNode<GameManager>("/root/GameManager");
        gameManager.EnemiesKilled++;

        IsDead = true;
        EmitSignal(SignalName.EnemyDied);

        var tween = CreateTween();
        tween.TweenProperty(this, "scale", new Vector2(2, 2), 0.3f);
        tween.TweenProperty(this, "modulate:a", 0.0f, 0.5f);
        tween.TweenCallback(Callable.From(() => QueueFree()));
    }
}
