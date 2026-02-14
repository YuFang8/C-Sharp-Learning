using Godot;

/// <summary>
/// Player idle state: no movement, waiting for input.
/// Transitions to Run when movement keys are pressed,
/// to Jump when jump is pressed, or to Attack on left-click.
/// </summary>
public class PlayerIdleState : IState
{
    private readonly Player _player;
    private readonly StateMachine _stateMachine;

    public PlayerIdleState(Player player, StateMachine stateMachine)
    {
        _player = player;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _player.Velocity = Vector2.Zero;

        // Visual feedback: normal color
        var sprite = _player.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(0.2f, 0.6f, 1.0f, 1.0f); // Blue
    }

    public void Exit()
    {
    }

    public void Update(double delta)
    {
        // Check for attack input
        if (Input.IsActionJustPressed("attack"))
        {
            _stateMachine.TransitionTo("Attack");
            return;
        }

        // Check for jump input
        if (Input.IsActionJustPressed("jump"))
        {
            _stateMachine.TransitionTo("Jump");
            return;
        }

        // Check for movement input
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        if (direction != Vector2.Zero)
        {
            _stateMachine.TransitionTo("Run");
        }
    }

    public void PhysicsUpdate(double delta)
    {
        _player.MoveAndSlide();
    }
}
