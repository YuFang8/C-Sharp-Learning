using Godot;

/// <summary>
/// Enemy character that uses a StateMachine with states: Patrol, Chase, Attack.
/// Patrols around its spawn position, chases the player when detected,
/// and attacks when close enough.
/// </summary>
public partial class Enemy : CharacterBody2D
{
    [Export] public float PatrolSpeed = 40.0f;
    [Export] public float ChaseSpeed = 80.0f;
    [Export] public float DetectionRange = 200.0f;
    [Export] public float AttackRange = 45.0f;
    [Export] public int AttackDamage = 10;
    [Export] public int Health = 50;

    [Signal]
    public delegate void DiedEventHandler();

    /// <summary>
    /// Reference to the player node. Set during _Ready().
    /// </summary>
    public Node2D PlayerNode { get; private set; }

    /// <summary>
    /// The position where the enemy was spawned. Used as the center for patrol.
    /// </summary>
    public Vector2 StartPosition { get; private set; }

    private StateMachine _stateMachine;
    private Label _stateLabel;

    public override void _Ready()
    {
        StartPosition = GlobalPosition;

        // Find the player
        PlayerNode = GetTree().GetFirstNodeInGroup("Player") as Node2D;

        // Create the state machine
        _stateMachine = new StateMachine();
        AddChild(_stateMachine);

        // Register all enemy states
        _stateMachine.AddState("Patrol", new EnemyPatrolState(this, _stateMachine));
        _stateMachine.AddState("Chase", new EnemyChaseState(this, _stateMachine));
        _stateMachine.AddState("Attack", new EnemyAttackState(this, _stateMachine));

        // Set the initial state
        _stateMachine.SetInitialState("Patrol");

        // Create a debug label to show the current state
        _stateLabel = new Label();
        _stateLabel.Position = new Vector2(-30, -35);
        _stateLabel.AddThemeColorOverride("font_color", new Color(1, 1, 0.5f, 1));
        AddChild(_stateLabel);
    }

    public override void _Process(double delta)
    {
        _stateLabel.Text = _stateMachine.CurrentStateName;
    }

    /// <summary>
    /// Called by the player's attack hitbox to deal damage to this enemy.
    /// </summary>
    public void TakeDamage(int damage)
    {
        Health -= damage;
        GD.Print($"{Name} took {damage} damage! HP: {Health}");

        // Flash white briefly
        var sprite = GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1, 1, 1, 1);
        GetTree().CreateTimer(0.1).Timeout += () =>
        {
            if (IsInstanceValid(this))
                sprite.Color = new Color(1, 0.2f, 0.2f, 1);
        };

        if (Health <= 0)
        {
            GD.Print($"{Name} died!");
            EmitSignal(SignalName.Died);
            QueueFree();
        }
    }
}
