using Godot;

/// <summary>
/// Player run state: moving in a direction based on WASD input.
/// Transitions to Idle when no movement keys are pressed,
/// to Jump when jump is pressed, or to Attack on left-click.
/// </summary>
public class PlayerRunState : IState
{
    private readonly Player _player;
    private readonly StateMachine _stateMachine;

    public PlayerRunState(Player player, StateMachine stateMachine)
    {
        _player = player;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        // Visual feedback: slightly brighter color when running
        var sprite = _player.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(0.3f, 0.7f, 1.0f, 1.0f); // Brighter blue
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

        // Check if movement stopped
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        if (direction == Vector2.Zero)
        {
            _stateMachine.TransitionTo("Idle");
        }
    }

    public void PhysicsUpdate(double delta)
    {
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        _player.Velocity = direction * _player.Speed;
        _player.MoveAndSlide();
    }
}
