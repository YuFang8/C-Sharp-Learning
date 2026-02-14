using Godot;

/// <summary>
/// Player with animation system using ColorRect color changes and AnimationPlayer.
/// Demonstrates animation concepts without requiring sprite image assets.
///
/// States:
/// - Idle: slow blue color pulse
/// - Run: fast blue color pulse
/// - Jump: cyan color
///
/// Press H to see a hurt flash (red).
/// Hold C to see a charge animation (blue -> white -> green flash).
/// </summary>
public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 300.0f;
    [Export] public float JumpVelocity = -400.0f;
    [Export] public float Gravity = 980.0f;

    private ColorRect _colorRect;
    private AnimationPlayer _animPlayer;

    private readonly Color _baseColor = new Color(0.267f, 0.533f, 1.0f);

    public override void _Ready()
    {
        _colorRect = GetNode<ColorRect>("ColorRect");
        _animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");

        GD.Print("Animation Demo Player ready!");
        GD.Print("Controls: A/D = Move, Space = Jump, H = Hurt flash, C = Charge");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Gravity
        if (!IsOnFloor())
            velocity.Y += Gravity * (float)delta;

        // Jump
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
            velocity.Y = JumpVelocity;

        // Horizontal movement
        float direction = Input.GetAxis("move_left", "move_right");
        velocity.X = direction * Speed;

        Velocity = velocity;
        MoveAndSlide();

        // Update color-based animation
        UpdateAnimation(direction);
    }

    private void UpdateAnimation(float direction)
    {
        if (!IsOnFloor())
        {
            // Jump: cyan color
            _colorRect.Color = new Color(0.0f, 0.8f, 1.0f);
        }
        else if (Mathf.Abs(direction) > 0.1f)
        {
            // Running: fast pulsing blue
            float pulse = (Mathf.Sin((float)Time.GetTicksMsec() / 100.0f) + 1.0f) / 2.0f;
            _colorRect.Color = _baseColor.Lerp(new Color(0.5f, 0.7f, 1.0f), pulse);
        }
        else
        {
            // Idle: slow pulsing blue
            float pulse = (Mathf.Sin((float)Time.GetTicksMsec() / 500.0f) + 1.0f) / 2.0f;
            _colorRect.Color = _baseColor.Lerp(new Color(0.15f, 0.35f, 0.8f), pulse);
        }
    }
}
