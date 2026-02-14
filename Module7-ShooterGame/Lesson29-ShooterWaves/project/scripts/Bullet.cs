using Godot;

public partial class Bullet : Area2D
{
    [Export]
    public float Speed = 800.0f;

    [Export]
    public int Damage = 10;

    public Vector2 Direction = Vector2.Right;

    private float _lifetime = 3.0f;
    private float _timer = 0.0f;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        Position += Direction * Speed * (float)delta;

        // Auto-destroy after lifetime expires
        _timer += (float)delta;
        if (_timer >= _lifetime)
        {
            QueueFree();
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.HasMethod("TakeDamage"))
        {
            body.Call("TakeDamage", Damage);
        }
        QueueFree();
    }
}
