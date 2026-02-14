using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed = 300.0f;

    [Export]
    public int Health = 100;

    // Custom signal: emitted when health changes
    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    [Signal]
    public delegate void DiedEventHandler();

    public override void _Ready()
    {
        AddToGroup("player");
        GD.Print("Player ready! Use arrow keys to move.");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        Velocity = direction * Speed;
        MoveAndSlide();
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        Health = Mathf.Max(Health, 0);
        GD.Print($"Took {damage} damage! Health: {Health}/100");
        EmitSignal(SignalName.HealthChanged, Health);

        if (Health <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        Health = Mathf.Min(Health + amount, 100);
        GD.Print($"Healed {amount}! Health: {Health}/100");
        EmitSignal(SignalName.HealthChanged, Health);
    }

    private void Die()
    {
        GD.Print("Player died!");
        EmitSignal(SignalName.Died);
    }
}
