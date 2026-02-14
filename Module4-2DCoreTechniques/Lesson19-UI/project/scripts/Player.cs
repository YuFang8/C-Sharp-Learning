using Godot;

/// <summary>
/// Player for the UI lesson. Has health system with signals
/// that the UI can connect to. Press X to take damage (for testing).
/// </summary>
public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200.0f;
    [Export] public int MaxHealth = 100;
    [Export] public int Health = 100;

    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    [Signal]
    public delegate void DiedEventHandler();

    public override void _Ready()
    {
        AddToGroup("player");
        GD.Print("Player ready! WASD to move, X to take damage, Escape to pause.");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector(
            "move_left", "move_right",
            "move_up", "move_down"
        );

        Velocity = direction * Speed;
        MoveAndSlide();

        // Press X to take damage (for testing UI)
        if (Input.IsKeyPressed(Key.X) && Health > 0)
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        Health = Mathf.Max(Health, 0);
        EmitSignal(SignalName.HealthChanged, Health);

        if (Health <= 0)
        {
            GD.Print("Player died!");
            EmitSignal(SignalName.Died);
        }
    }
}
