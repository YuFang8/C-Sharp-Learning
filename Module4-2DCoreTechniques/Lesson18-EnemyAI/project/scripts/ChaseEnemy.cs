using Godot;

/// <summary>
/// Chase enemy that pursues the player when within detection range.
/// Uses top-down movement (no gravity) for simplicity.
/// </summary>
public partial class ChaseEnemy : CharacterBody2D
{
    [Export] public float Speed = 80.0f;
    [Export] public float DetectionRange = 300.0f;

    private Node2D _player;

    public override void _Ready()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as Node2D;

        if (_player == null)
            GD.PrintErr("ChaseEnemy: No player found! Make sure the player is in the 'player' group.");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_player == null) return;

        // Calculate distance to player
        float distance = Position.DistanceTo(_player.Position);

        if (distance < DetectionRange)
        {
            // Chase: move toward the player
            Vector2 direction = (_player.Position - Position).Normalized();
            Velocity = direction * Speed;
        }
        else
        {
            // Out of range: stop
            Velocity = Velocity.MoveToward(Vector2.Zero, Speed * (float)delta);
        }

        MoveAndSlide();
    }
}
