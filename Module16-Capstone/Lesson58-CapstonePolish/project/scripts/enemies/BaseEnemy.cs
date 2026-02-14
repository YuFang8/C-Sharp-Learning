using Godot;

public partial class BaseEnemy : CharacterBody2D
{
    [Signal]
    public delegate void EnemyDiedEventHandler();

    [Export] public int MaxHP = 30;
    [Export] public int Attack = 8;
    [Export] public int Defense = 2;
    [Export] public float Speed = 80.0f;
    [Export] public float DetectionRange = 200.0f;
    [Export] public float AttackRange = 40.0f;
    [Export] public float AttackCooldown = 1.0f;

    public int CurrentHP { get; protected set; }
    protected float AttackTimer = 0.0f;
    protected PlayerController Target;
    protected ColorRect Sprite;
    protected Color NormalColor;
    protected bool IsDead = false;

    public override void _Ready()
    {
        CurrentHP = MaxHP;
        Sprite = GetNode<ColorRect>("Sprite");
        NormalColor = Sprite.Color;
        AddToGroup("Enemies");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsDead) return;

        AttackTimer -= (float)delta;

        if (Target == null || !IsInstanceValid(Target))
        {
            FindPlayer();
        }

        if (Target != null && IsInstanceValid(Target))
        {
            UpdateAI(delta);
        }
    }

    protected virtual void UpdateAI(double delta)
    {
        float distanceToPlayer = GlobalPosition.DistanceTo(Target.GlobalPosition);

        if (distanceToPlayer <= AttackRange && AttackTimer <= 0)
        {
            AttackPlayer();
        }
        else if (distanceToPlayer <= DetectionRange)
        {
            ChasePlayer(delta);
        }
    }

    protected virtual void ChasePlayer(double delta)
    {
        Vector2 direction = (Target.GlobalPosition - GlobalPosition).Normalized();
        Velocity = direction * Speed;
        MoveAndSlide();
    }

    protected virtual void AttackPlayer()
    {
        AttackTimer = AttackCooldown;
        Target.TakeDamage(Attack);
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        int actualDamage = Mathf.Max(1, damage - Defense);
        CurrentHP -= actualDamage;

        Sprite.Color = new Color(1, 1, 1, 1);
        GetTree().CreateTimer(0.1).Timeout += () =>
        {
            if (IsInstanceValid(this) && !IsDead)
            {
                Sprite.Color = NormalColor;
            }
        };

        ShowDamageNumber(actualDamage);

        if (CurrentHP <= 0)
        {
            Die();
        }
    }

    private void ShowDamageNumber(int damage)
    {
        var label = new Label();
        label.Text = damage.ToString();
        label.Position = new Vector2(-10, -30);
        label.AddThemeColorOverride("font_color", new Color(1, 0.3f, 0.3f));
        AddChild(label);

        var tween = CreateTween();
        tween.TweenProperty(label, "position:y", -60.0f, 0.6f);
        tween.Parallel().TweenProperty(label, "modulate:a", 0.0f, 0.6f);
        tween.TweenCallback(Callable.From(() =>
        {
            if (IsInstanceValid(label))
                label.QueueFree();
        }));
    }

    protected virtual void Die()
    {
        IsDead = true;
        EmitSignal(SignalName.EnemyDied);

        var gameManager = GetNode<GameManager>("/root/GameManager");
        gameManager.EnemiesKilled++;

        var tween = CreateTween();
        tween.TweenProperty(this, "scale", Vector2.Zero, 0.3f);
        tween.TweenCallback(Callable.From(() => QueueFree()));
    }

    private void FindPlayer()
    {
        var players = GetTree().GetNodesInGroup("Player");
        if (players.Count > 0 && players[0] is PlayerController player)
        {
            Target = player;
        }
    }

    public void ApplyDifficultyScaling(float multiplier)
    {
        MaxHP = (int)(MaxHP * multiplier);
        CurrentHP = MaxHP;
        Attack = (int)(Attack * multiplier);
        Defense = (int)(Defense * multiplier);
    }
}
