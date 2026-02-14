using Godot;

/// <summary>
/// Simple player for the Enemy AI lesson.
/// Uses WASD / Arrow keys for top-down movement.
/// Added to "player" group so enemies can find it.
/// </summary>
public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200.0f;

    public override void _Ready()
    {
        AddToGroup("player");
        GD.Print("Player ready! Use WASD or Arrow keys to move.");
        GD.Print("Watch the enemies: red patrols, orange chases you.");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector(
            "move_left", "move_right",
            "move_up", "move_down"
        );

        Velocity = direction * Speed;
        MoveAndSlide();
    }
}
