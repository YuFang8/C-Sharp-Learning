using Godot;
using System;

public partial class Bullet : Area2D
{
    [Export] public float Speed = 800.0f;
    [Export] public int Damage = 10;

    public Vector2 Direction = Vector2.Right;

    /// <summary>
    /// Event fired when the bullet expires or hits a target.
    /// Used by the pool manager to reclaim the instance.
    /// </summary>
    public event Action<Bullet> Expired;

    private float _lifetime = 3.0f;
    private float _timer = 0.0f;
    private bool _active = false;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    /// <summary>
    /// Activates the bullet at the given position and direction.
    /// Called by the pool manager instead of instantiating a new bullet.
    /// </summary>
    public void Activate(Vector2 position, Vector2 direction)
    {
        GlobalPosition = position;
        Direction = direction;
        Rotation = direction.Angle();
        _timer = 0.0f;
        _active = true;
    }

    public override void _Process(double delta)
    {
        if (!_active) return;

        Position += Direction * Speed * (float)delta;

        _timer += (float)delta;
        if (_timer >= _lifetime)
        {
            Deactivate();
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!_active) return;

        if (body.HasMethod("TakeDamage"))
        {
            body.Call("TakeDamage", Damage);
        }

        Deactivate();
    }

    private void Deactivate()
    {
        _active = false;
        Expired?.Invoke(this);
    }
}
