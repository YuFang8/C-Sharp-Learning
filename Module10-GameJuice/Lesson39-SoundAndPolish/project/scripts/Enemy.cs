using Godot;

/// <summary>
/// Juicy enemy that chases the player.
/// When hit: damage number, hit flash, knockback, screen shake, hit stop, particles.
/// When killed: explosion particles, screen shake, hit stop.
/// </summary>
public partial class Enemy : CharacterBody2D
{
    [Export] public float Speed = 80.0f;
    [Export] public int Health = 30;
    [Export] public int ScoreValue = 100;

    [Signal]
    public delegate void DiedEventHandler(int scoreValue);

    private Node2D _player;
    private Vector2 _knockbackVelocity = Vector2.Zero;

    public override void _Ready()
    {
        _player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
    }

    public override void _PhysicsProcess(double delta)
    {
        // Apply knockback (decays over time)
        if (_knockbackVelocity.Length() > 5.0f)
        {
            _knockbackVelocity = _knockbackVelocity.Lerp(Vector2.Zero, 0.15f);
            Velocity = _knockbackVelocity;
            MoveAndSlide();
            return;
        }

        if (_player == null || !IsInstanceValid(_player))
            return;

        // Chase the player
        Vector2 direction = (_player.GlobalPosition - GlobalPosition).Normalized();
        Velocity = direction * Speed;
        MoveAndSlide();
    }

    /// <summary>
    /// Take damage with full juice effects.
    /// </summary>
    public void TakeDamage(int damage)
    {
        Health -= damage;

        // JUICE: Damage number (white for normal hits)
        DamageNumber.Spawn(GetTree().Root,
            GlobalPosition + new Vector2(0, -20),
            damage, new Color(1, 1, 0.3f));

        // JUICE: Hit flash (white for 0.1s)
        FlashColor(new Color(1, 1, 1, 1), 0.1f);

        // JUICE: Hit stop (very brief)
        HitStop.Instance?.Freeze(0.04f, 0.05f);

        // JUICE: Hit particles
        ParticleSpawner.SpawnHitEffect(GetTree().Root, GlobalPosition,
            new Color(1, 0.5f, 0.2f));

        // JUICE: Screen shake (mild)
        var camera = GetTree().GetFirstNodeInGroup("Player")
            ?.GetNode<ScreenShake>("Camera2D");
        camera?.Shake(0.2f, 0.15f);

        // JUICE: Knockback (push away from player)
        if (_player != null && IsInstanceValid(_player))
        {
            Vector2 knockbackDir = (GlobalPosition - _player.GlobalPosition).Normalized();
            _knockbackVelocity = knockbackDir * 300.0f;
        }

        // JUICE: Scale punch (briefly grow then shrink)
        var tween = CreateTween();
        tween.TweenProperty(this, "scale", new Vector2(1.3f, 1.3f), 0.05f);
        tween.TweenProperty(this, "scale", Vector2.One, 0.1f);

        GD.Print($"{Name} took {damage} damage! HP: {Health}");

        if (Health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        GD.Print($"{Name} died!");

        // JUICE: Death explosion particles
        ParticleSpawner.SpawnExplosion(GetTree().Root, GlobalPosition,
            new Color(1, 0.3f, 0.1f));

        // JUICE: Bigger screen shake on kill
        var camera = GetTree().GetFirstNodeInGroup("Player")
            ?.GetNode<ScreenShake>("Camera2D");
        camera?.Shake(0.5f, 0.25f);

        // JUICE: Longer hit stop on kill
        HitStop.Instance?.Freeze(0.08f, 0.02f);

        // JUICE: Final damage number (big, red)
        DamageNumber.Spawn(GetTree().Root,
            GlobalPosition + new Vector2(0, -30),
            Health + ScoreValue, new Color(1, 0, 0));

        EmitSignal(SignalName.Died, ScoreValue);
        QueueFree();
    }

    /// <summary>
    /// Briefly change the sprite color, then restore it.
    /// </summary>
    private void FlashColor(Color flashColor, float duration)
    {
        var sprite = GetNode<ColorRect>("Sprite");
        var originalColor = sprite.Color;
        sprite.Color = flashColor;

        GetTree().CreateTimer(duration).Timeout += () =>
        {
            if (IsInstanceValid(this))
                sprite.Color = originalColor;
        };
    }
}
