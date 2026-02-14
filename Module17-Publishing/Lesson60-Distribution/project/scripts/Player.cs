using Godot;

public partial class Player : CharacterBody2D
{
    [Signal]
    public delegate void PlayerDiedEventHandler();

    [Export]
    public float Speed = 400.0f;

    private bool _isDead = false;

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead) return;

        Vector2 inputDir = Vector2.Zero;

        if (Input.IsActionPressed("move_left")) inputDir.X -= 1;
        if (Input.IsActionPressed("move_right")) inputDir.X += 1;

        inputDir = inputDir.Normalized();
        Velocity = inputDir * Speed;
        MoveAndSlide();

        // Clamp to screen bounds
        Position = new Vector2(
            Mathf.Clamp(Position.X, 20, 1260),
            Position.Y
        );
    }

    public void Die()
    {
        if (_isDead) return;
        _isDead = true;

        // Flash effect
        var sprite = GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1, 0, 0, 1);

        EmitSignal(SignalName.PlayerDied);
    }
}
