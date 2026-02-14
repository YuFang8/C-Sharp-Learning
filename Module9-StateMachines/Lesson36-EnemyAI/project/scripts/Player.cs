using Godot;

/// <summary>
/// Player character controlled by WASD, Space (jump), and left-click (attack).
/// Uses a StateMachine to manage states: Idle, Run, Jump, Attack.
/// </summary>
public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200.0f;
    [Export] public int Health = 100;

    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    [Signal]
    public delegate void DiedEventHandler();

    private StateMachine _stateMachine;
    private Label _stateLabel;

    public override void _Ready()
    {
        // Create the state machine and add it as a child node
        _stateMachine = new StateMachine();
        AddChild(_stateMachine);

        // Register all player states
        _stateMachine.AddState("Idle", new PlayerIdleState(this, _stateMachine));
        _stateMachine.AddState("Run", new PlayerRunState(this, _stateMachine));
        _stateMachine.AddState("Jump", new PlayerJumpState(this, _stateMachine));
        _stateMachine.AddState("Attack", new PlayerAttackState(this, _stateMachine));

        // Set the initial state
        _stateMachine.SetInitialState("Idle");

        // Create a debug label to show the current state
        _stateLabel = new Label();
        _stateLabel.Position = new Vector2(-30, -40);
        _stateLabel.AddThemeColorOverride("font_color", new Color(1, 1, 1, 1));
        AddChild(_stateLabel);
    }

    public override void _Process(double delta)
    {
        // Update the debug label with the current state name
        _stateLabel.Text = _stateMachine.CurrentStateName;
    }

    /// <summary>
    /// Called by enemy attacks to deal damage to the player.
    /// </summary>
    public void TakeDamage(int damage)
    {
        Health -= damage;
        GD.Print($"Player took {damage} damage! HP: {Health}");
        EmitSignal(SignalName.HealthChanged, Health);

        // Brief red flash
        var sprite = GetNode<ColorRect>("Sprite");
        var originalColor = sprite.Color;
        sprite.Color = new Color(1, 0, 0, 1);
        GetTree().CreateTimer(0.15).Timeout += () =>
        {
            if (IsInstanceValid(this))
                sprite.Color = originalColor;
        };

        if (Health <= 0)
        {
            GD.Print("Player died!");
            EmitSignal(SignalName.Died);
            QueueFree();
        }
    }
}
