using Godot;

/// <summary>
/// Persistent music manager designed to be used as an AutoLoad singleton.
/// Manages background music playback across scene changes.
///
/// Setup:
/// 1. Create a scene with this script on a Node root + AudioStreamPlayer child named "BGM"
/// 2. Register in Project Settings > Autoload
/// 3. Access from any script: GetNode<MusicManager>("/root/MusicManager")
///
/// Note: This project has no audio files. Methods handle null streams gracefully.
/// To use, add .ogg or .wav files to res://audio/ and call PlayMusic() with the path.
/// </summary>
public partial class MusicManager : Node
{
    private AudioStreamPlayer _bgm;

    public override void _Ready()
    {
        _bgm = GetNode<AudioStreamPlayer>("BGM");
        GD.Print("MusicManager: Ready. No audio files loaded (this is expected for the demo).");
    }

    /// <summary>
    /// Play a music track from the given resource path.
    /// If the same track is already playing, does nothing.
    /// </summary>
    public void PlayMusic(string path)
    {
        var stream = GD.Load<AudioStream>(path);
        if (stream == null)
        {
            GD.PrintErr($"MusicManager: Could not load audio at '{path}'");
            return;
        }

        // Do not restart if already playing the same track
        if (_bgm.Stream == stream && _bgm.Playing)
            return;

        _bgm.Stream = stream;
        _bgm.Play();
        GD.Print($"MusicManager: Now playing '{path}'");
    }

    /// <summary>
    /// Stop the currently playing music.
    /// </summary>
    public void StopMusic()
    {
        _bgm.Stop();
        GD.Print("MusicManager: Music stopped.");
    }

    /// <summary>
    /// Set the music volume in decibels.
    /// 0 = normal, -10 = quieter, +10 = louder, -80 = essentially silent.
    /// </summary>
    public void SetVolume(float db)
    {
        _bgm.VolumeDb = db;
    }

    /// <summary>
    /// Check if music is currently playing.
    /// </summary>
    public bool IsPlaying()
    {
        return _bgm.Playing;
    }
}
