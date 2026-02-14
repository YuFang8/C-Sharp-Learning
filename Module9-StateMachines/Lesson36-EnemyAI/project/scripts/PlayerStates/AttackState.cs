using Godot;

/// <summary>
/// Player attack state: a brief attack animation.
/// Creates a temporary "attack hitbox" in front of the player
/// that damages enemies on contact.
/// Transitions back to Idle when the attack animation completes.
/// </summary>
public class PlayerAttackState : IState
{
    private readonly Player _player;
    private readonly StateMachine _stateMachine;

    private float _attackTimer;
    private float _attackDuration = 0.3f;
    private Area2D _hitbox;

    public PlayerAttackState(Player player, StateMachine stateMachine)
    {
        _player = player;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _attackTimer = 0.0f;

        // Visual feedback: change color to white during attack
        var sprite = _player.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1.0f, 1.0f, 1.0f, 1.0f); // White flash

        // Stop movement during attack
        _player.Velocity = Vector2.Zero;

        // Create a temporary attack hitbox
        _hitbox = new Area2D();
        _hitbox.CollisionLayer = 0;
        _hitbox.CollisionMask = 2; // Detect enemies

        var shape = new CollisionShape2D();
        var rect = new RectangleShape2D();
        rect.Size = new Vector2(40, 30);
        shape.Shape = rect;
        shape.Position = new Vector2(30, 0); // In front of the player
        _hitbox.AddChild(shape);

        // Visual indicator for the attack swing
        var attackVisual = new ColorRect();
        attackVisual.OffsetLeft = 10;
        attackVisual.OffsetTop = -15;
        attackVisual.OffsetRight = 50;
        attackVisual.OffsetBottom = 15;
        attackVisual.Color = new Color(1.0f, 1.0f, 0.5f, 0.7f); // Semi-transparent yellow
        _hitbox.AddChild(attackVisual);

        _hitbox.BodyEntered += OnAttackBodyEntered;
        _player.AddChild(_hitbox);
    }

    public void Exit()
    {
        // Remove the attack hitbox
        if (_hitbox != null && GodotObject.IsInstanceValid(_hitbox))
        {
            _hitbox.QueueFree();
            _hitbox = null;
        }
    }

    public void Update(double delta)
    {
        _attackTimer += (float)delta;

        if (_attackTimer >= _attackDuration)
        {
            // Attack finished -- return to idle or run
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
        // No movement during attack
        _player.MoveAndSlide();
    }

    private void OnAttackBodyEntered(Node2D body)
    {
        if (body.HasMethod("TakeDamage"))
        {
            body.Call("TakeDamage", 20);
            GD.Print($"Player attacked {body.Name} for 20 damage!");
        }
    }
}
