using Godot;

public partial class AudioManager : Node
{
    // Singleton access
    public static AudioManager Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    /// <summary>
    /// Plays a sound effect. In a full game, this would load and play audio files.
    /// For this demo project, it logs the sound event to the output.
    /// </summary>
    public void PlaySound(string description)
    {
        GD.Print($"[Audio] {description}");
    }
}
