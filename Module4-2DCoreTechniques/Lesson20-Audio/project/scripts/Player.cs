using Godot;

/// <summary>
/// Player for the Audio lesson. Demonstrates playing sounds on game events.
/// Since no audio files are included, all sound calls use null-safe helpers.
///
/// Controls: WASD to move, Space to jump (prints "would play jump sound").
/// </summary>
public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 300.0f;
    [Export] public float JumpVelocity = -400.0f;
    [Export] public float Gravity = 980.0f;

    private AudioStreamPlayer2D _jumpSound;
    private AudioStreamPlayer2D _hitSound;

    public override void _Ready()
    {
        AddToGroup("player");

        // Get audio node references (streams may be null since we have no audio files)
        _jumpSound = GetNodeOrNull<AudioStreamPlayer2D>("JumpSound");
        _hitSound = GetNodeOrNull<AudioStreamPlayer2D>("HitSound");

        GD.Print("Audio Demo Player ready!");
        GD.Print("Controls: WASD = Move, Space = Jump");
        GD.Print("Note: No audio files included. Check Output for 'would play' messages.");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Gravity
        if (!IsOnFloor())
            velocity.Y += Gravity * (float)delta;

        // Jump
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
            PlaySoundSafe(_jumpSound, "jump");
        }

        // Horizontal movement
        float direction = Input.GetAxis("move_left", "move_right");
        velocity.X = direction * Speed;

        Velocity = velocity;
        MoveAndSlide();
    }

    public void TakeDamage(int damage)
    {
        PlaySoundSafe(_hitSound, "hit");
        GD.Print($"Player took {damage} damage!");
    }

    /// <summary>
    /// Safely play a sound. If the AudioStreamPlayer2D or its Stream is null,
    /// print a message instead of crashing.
    /// </summary>
    private void PlaySoundSafe(AudioStreamPlayer2D player, string soundName)
    {
        if (player?.Stream != null)
        {
            player.Play();
        }
        else
        {
            GD.Print($"[Audio] Would play '{soundName}' sound (no audio file loaded)");
        }
    }
}
