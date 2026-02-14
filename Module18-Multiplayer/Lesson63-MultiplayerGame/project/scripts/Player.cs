using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed = 300.0f;

    [Export]
    public int MaxHealth = 100;

    [Export]
    public PackedScene BulletScene;

    public int Health { get; private set; }
    public int Score { get; set; }
    public int Deaths { get; set; }
    public long PeerId { get; set; }

    private float _shootCooldown = 0.3f;
    private float _shootTimer = 0.0f;
    private bool _isDead = false;
    private float _respawnTimer = 0.0f;
    private const float RespawnDelay = 3.0f;
    private ColorRect _sprite;
    private Label _nameLabel;

    private static readonly Color[] PlayerColors = new Color[]
    {
        new Color(0.2f, 0.6f, 1.0f, 1.0f),
        new Color(1.0f, 0.3f, 0.3f, 1.0f),
        new Color(0.3f, 1.0f, 0.3f, 1.0f),
        new Color(1.0f, 1.0f, 0.3f, 1.0f),
    };

    public override void _Ready()
    {
        Health = MaxHealth;
        _sprite = GetNode<ColorRect>("Sprite");
        _nameLabel = GetNode<Label>("NameLabel");

        int colorIndex = (int)(PeerId % PlayerColors.Length);
        _sprite.Color = PlayerColors[colorIndex];
        _nameLabel.Text = "P" + PeerId;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead)
        {
            HandleRespawnTimer(delta);
            return;
        }

        if (!IsMultiplayerAuthority())
            return;

        HandleMovement(delta);
        HandleShooting(delta);
    }

    private void HandleMovement(double delta)
    {
        Vector2 inputDir = Vector2.Zero;

        if (Input.IsActionPressed("move_left")) inputDir.X -= 1;
        if (Input.IsActionPressed("move_right")) inputDir.X += 1;
        if (Input.IsActionPressed("move_up")) inputDir.Y -= 1;
        if (Input.IsActionPressed("move_down")) inputDir.Y += 1;

        inputDir = inputDir.Normalized();
        Velocity = inputDir * Speed;
        MoveAndSlide();

        Vector2 viewportSize = GetViewportRect().Size;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 16, viewportSize.X - 16),
            Mathf.Clamp(Position.Y, 16, viewportSize.Y - 16)
        );
    }

    private void HandleShooting(double delta)
    {
        _shootTimer -= (float)delta;

        if (Input.IsActionPressed("shoot") && _shootTimer <= 0)
        {
            _shootTimer = _shootCooldown;

            Vector2 mousePos = GetGlobalMousePosition();
            Vector2 direction = (mousePos - GlobalPosition).Normalized();

            Rpc("SpawnBullet", GlobalPosition, direction, PeerId);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true,
         TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void SpawnBullet(Vector2 position, Vector2 direction, long shooterId)
    {
        if (BulletScene == null) return;

        var bullet = BulletScene.Instantiate<Bullet>();
        bullet.Direction = direction;
        bullet.ShooterPeerId = shooterId;
        bullet.GlobalPosition = position + direction * 24;

        var arena = GetTree().Root.GetNodeOrNull("Arena");
        if (arena != null)
        {
            arena.AddChild(bullet);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true,
         TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    public void TakeDamage(int amount, long attackerId)
    {
        if (_isDead) return;

        Health -= amount;

        if (Health <= 0)
        {
            Health = 0;
            Die(attackerId);
        }
    }

    private void Die(long killerId)
    {
        _isDead = true;
        Deaths++;
        _sprite.Visible = false;
        GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true;
        _respawnTimer = RespawnDelay;

        var arena = GetTree().Root.GetNodeOrNull<Arena>("Arena");
        arena?.AwardKill(killerId);
    }

    private void HandleRespawnTimer(double delta)
    {
        if (!IsMultiplayerAuthority()) return;

        _respawnTimer -= (float)delta;
        if (_respawnTimer <= 0)
        {
            Rpc("Respawn");
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true,
         TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void Respawn()
    {
        Health = MaxHealth;
        _isDead = false;
        _sprite.Visible = true;
        GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;

        var rng = new RandomNumberGenerator();
        rng.Randomize();
        Position = new Vector2(
            rng.RandfRange(100, 1180),
            rng.RandfRange(100, 620)
        );
    }
}
