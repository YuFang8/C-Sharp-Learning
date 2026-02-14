using Godot;

/// <summary>
/// Juicy bullet that moves in a direction and damages enemies on contact.
/// Includes particle trail and impact effects.
/// </summary>
public partial class Bullet : Area2D
{
    [Export] public float Speed = 800.0f;
    [Export] public int Damage = 10;

    public Vector2 Direction = Vector2.Right;

    private float _lifetime = 3.0f;
    private float _timer = 0.0f;
    private float _trailTimer = 0.0f;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        Position += Direction * Speed * (float)delta;

        // Auto-destroy after lifetime
        _timer += (float)delta;
        if (_timer >= _lifetime)
        {
            QueueFree();
        }

        // JUICE: Spawn trail particles periodically
        _trailTimer += (float)delta;
        if (_trailTimer >= 0.03f) // Every 30ms
        {
            _trailTimer = 0.0f;
            SpawnTrailParticle();
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.HasMethod("TakeDamage"))
        {
            body.Call("TakeDamage", Damage);
        }

        // JUICE: Impact particles
        ParticleSpawner.SpawnHitEffect(GetTree().Root, GlobalPosition,
            new Color(1, 1, 0.3f));

        QueueFree();
    }

    /// <summary>
    /// Creates a small fading trail particle behind the bullet.
    /// </summary>
    private void SpawnTrailParticle()
    {
        var trail = new ColorRect();
        trail.Size = new Vector2(4, 2);
        trail.Position = GlobalPosition - new Vector2(2, 1);
        trail.Color = new Color(1, 0.8f, 0.2f, 0.6f); // Semi-transparent yellow

        GetTree().Root.AddChild(trail);

        // Fade out and shrink
        var tween = trail.CreateTween();
        tween.SetParallel(true);
        tween.TweenProperty(trail, "modulate",
            new Color(1, 0.5f, 0, 0), 0.2f);
        tween.TweenProperty(trail, "scale",
            new Vector2(0.1f, 0.1f), 0.2f);
        tween.SetParallel(false);
        tween.TweenCallback(Callable.From(trail.QueueFree));
    }
}
