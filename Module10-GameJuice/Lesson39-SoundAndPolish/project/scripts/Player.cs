using Godot;

/// <summary>
/// Juicy player character for the top-down shooter.
/// Includes squash/stretch, flash on damage, and muzzle flash particles.
/// Shoots bullets toward the mouse cursor.
/// </summary>
public partial class Player : CharacterBody2D
{
    [Export] public PackedScene BulletScene { get; set; }
    [Export] public float Speed = 200.0f;
    [Export] public float FireRate = 0.15f;
    [Export] public int Health = 100;

    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    private bool _canShoot = true;
    private Timer _shootTimer;
    private Vector2 _previousVelocity = Vector2.Zero;
    private bool _wasMoving = false;

    public override void _Ready()
    {
        _shootTimer = new Timer();
        _shootTimer.WaitTime = FireRate;
        _shootTimer.OneShot = true;
        _shootTimer.Timeout += () => _canShoot = true;
        AddChild(_shootTimer);
    }

    public override void _PhysicsProcess(double delta)
    {
        // Movement
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = direction * Speed;
        MoveAndSlide();

        // Squash and stretch based on movement
        bool isMoving = direction != Vector2.Zero;

        // Detect start/stop of movement for squash/stretch
        if (isMoving && !_wasMoving)
        {
            // Started moving: stretch in movement direction
            ApplySquashStretch(0.85f, 1.15f);
        }
        else if (!isMoving && _wasMoving)
        {
            // Stopped moving: squash
            ApplySquashStretch(1.15f, 0.85f);
        }

        _wasMoving = isMoving;
        _previousVelocity = Velocity;

        // Shooting
        if (Input.IsActionPressed("shoot") && _canShoot)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (BulletScene == null) return;

        _canShoot = false;
        _shootTimer.Start();

        var muzzle = GetNode<Marker2D>("Muzzle");
        var bullet = BulletScene.Instantiate<Bullet>();
        bullet.GlobalPosition = muzzle.GlobalPosition;
        bullet.Direction = (GetGlobalMousePosition() - GlobalPosition).Normalized();
        bullet.Rotation = bullet.Direction.Angle();

        GetTree().Root.AddChild(bullet);

        // JUICE: Muzzle flash particles
        ParticleSpawner.SpawnMuzzleFlash(GetTree().Root, muzzle.GlobalPosition);

        // JUICE: Slight recoil (push player back a tiny bit)
        Position -= bullet.Direction * 3.0f;

        // JUICE: Brief scale punch on shoot
        var tween = CreateTween();
        tween.TweenProperty(this, "scale", new Vector2(0.9f, 1.1f), 0.05f);
        tween.TweenProperty(this, "scale", Vector2.One, 0.05f);
    }

    /// <summary>
    /// Take damage with juicy visual feedback.
    /// </summary>
    public void TakeDamage(int damage)
    {
        Health -= damage;
        EmitSignal(SignalName.HealthChanged, Health);

        // JUICE: Damage number
        DamageNumber.Spawn(GetTree().Root, GlobalPosition + new Vector2(0, -20),
            damage, new Color(1, 0.3f, 0.3f));

        // JUICE: Hit flash (briefly turn white)
        FlashWhite(0.15f);

        // JUICE: Screen shake
        var camera = GetNode<ScreenShake>("Camera2D");
        camera?.Shake(0.3f, 0.2f);

        // JUICE: Hit stop
        HitStop.Instance?.Freeze(0.03f, 0.05f);

        // JUICE: Hit particles
        ParticleSpawner.SpawnHitEffect(GetTree().Root, GlobalPosition,
            new Color(1, 0.3f, 0.3f));

        GD.Print($"Player took {damage} damage! HP: {Health}");

        if (Health <= 0)
        {
            GD.Print("Player died!");
            QueueFree();
        }
    }

    /// <summary>
    /// Briefly flash the sprite white, then restore original color.
    /// </summary>
    private void FlashWhite(float duration)
    {
        var sprite = GetNode<ColorRect>("Sprite");
        var originalColor = sprite.Color;

        sprite.Color = new Color(1, 1, 1, 1); // White

        GetTree().CreateTimer(duration).Timeout += () =>
        {
            if (IsInstanceValid(this))
                sprite.Color = originalColor;
        };
    }

    /// <summary>
    /// Apply squash and stretch via tween.
    /// </summary>
    private void ApplySquashStretch(float scaleX, float scaleY)
    {
        var tween = CreateTween();
        tween.TweenProperty(this, "scale",
            new Vector2(scaleX, scaleY), 0.08f);
        tween.TweenProperty(this, "scale",
            Vector2.One, 0.08f);
    }
}
