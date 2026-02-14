using Godot;

public partial class Enemy : CharacterBody2D
{
    [Export] public float Speed = 80.0f;
    [Export] public int Health = 30;
    [Export] public int ScoreValue = 100;

    [Signal]
    public delegate void DiedEventHandler(int scoreValue);

    private Node2D _player;

    public override void _Ready()
    {
        _player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_player == null || !IsInstanceValid(_player))
            return;

        // Move toward player
        Vector2 direction = (_player.GlobalPosition - GlobalPosition).Normalized();
        Velocity = direction * Speed;
        MoveAndSlide();
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        GD.Print($"{Name} took {damage} damage! HP: {Health}");

        // Flash red briefly
        var sprite = GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1, 0, 0, 1);

        // Reset color after short delay
        GetTree().CreateTimer(0.1).Timeout += () =>
        {
            if (IsInstanceValid(this))
                sprite.Color = new Color(1, 0.2f, 0.2f, 1);
        };

        if (Health <= 0)
        {
            EmitSignal(SignalName.Died, ScoreValue);
            QueueFree();
        }
    }
}
