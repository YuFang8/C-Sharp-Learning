using Godot;

/// <summary>
/// Player jump state: a brief visual "jump" effect.
/// Since this is a top-down 2D game, the jump is simulated by scaling
/// the player up and then back down (a visual bounce effect).
/// Transitions back to Idle when the jump animation completes.
/// </summary>
public class PlayerJumpState : IState
{
    private readonly Player _player;
    private readonly StateMachine _stateMachine;

    private float _jumpTimer;
    private float _jumpDuration = 0.4f;
    private Vector2 _moveDirection;

    public PlayerJumpState(Player player, StateMachine stateMachine)
    {
        _player = player;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _jumpTimer = 0.0f;

        // Capture the current movement direction at the start of the jump
        _moveDirection = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        // Visual feedback: change color to cyan during jump
        var sprite = _player.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(0.0f, 1.0f, 1.0f, 1.0f); // Cyan

        // Scale up to simulate going "up"
        var tween = _player.CreateTween();
        tween.TweenProperty(_player, "scale", new Vector2(1.3f, 1.3f), _jumpDuration * 0.5f);
        tween.TweenProperty(_player, "scale", new Vector2(1.0f, 1.0f), _jumpDuration * 0.5f);
    }

    public void Exit()
    {
        // Ensure scale is reset
        _player.Scale = Vector2.One;
    }

    public void Update(double delta)
    {
        _jumpTimer += (float)delta;

        if (_jumpTimer >= _jumpDuration)
        {
            // Jump finished -- go to idle or run depending on input
            Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
            if (direction != Vector2.Zero)
            {
                _stateMachine.TransitionTo("Run");
            }
            else
            {
                _stateMachine.TransitionTo("Idle");
            }
        }
    }

    public void PhysicsUpdate(double delta)
    {
        // Continue moving in the jump direction (slightly faster)
        _player.Velocity = _moveDirection * _player.Speed * 1.5f;
        _player.MoveAndSlide();
    }
}
