using Godot;

public partial class Bullet : Area2D
{
    [Export]
    public float Speed = 600.0f;

    [Export]
    public int Damage = 25;

    public Vector2 Direction = Vector2.Right;
    public long ShooterPeerId = -1;

    private float _lifetime = 3.0f;

    public override void _Ready()
    {
        Rotation = Direction.Angle();
        BodyEntered += OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Direction * Speed * (float)delta;

        _lifetime -= (float)delta;
        if (_lifetime <= 0)
        {
            QueueFree();
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            if (player.PeerId == ShooterPeerId)
                return;

            if (Multiplayer.IsServer())
            {
                player.Rpc("TakeDamage", Damage, ShooterPeerId);
            }

            QueueFree();
        }
    }
}
