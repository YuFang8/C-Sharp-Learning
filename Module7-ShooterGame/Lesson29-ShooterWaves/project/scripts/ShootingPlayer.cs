using Godot;

public partial class ShootingPlayer : CharacterBody2D
{
    [Export] public PackedScene BulletScene { get; set; }
    [Export] public float Speed = 200.0f;
    [Export] public float FireRate = 0.2f;
    [Export] public int Health = 100;

    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    private bool _canShoot = true;
    private Timer _shootTimer;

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
        // Movement: WASD + Arrow keys
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = direction * Speed;
        MoveAndSlide();

        // Shooting: left click or space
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

        var bullet = BulletScene.Instantiate<Bullet>();
        bullet.Position = GetNode<Marker2D>("Muzzle").GlobalPosition;
        bullet.Direction = (GetGlobalMousePosition() - GlobalPosition).Normalized();
        bullet.Rotation = bullet.Direction.Angle();

        GetTree().Root.AddChild(bullet);

        // Play shoot sound (only if audio is loaded)
        var sound = GetNode<AudioStreamPlayer2D>("ShootSound");
        if (sound.Stream != null)
        {
            sound.Play();
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        GD.Print($"Player took {damage} damage! HP: {Health}");
        EmitSignal(SignalName.HealthChanged, Health);

        if (Health <= 0)
        {
            GD.Print("Player died!");
            QueueFree();
        }
    }
}
