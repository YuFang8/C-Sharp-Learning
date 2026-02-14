using Godot;

/// <summary>
/// Hit stop (freeze frame) effect.
/// Briefly pauses the game by setting Engine.TimeScale to near-zero,
/// then restores it. This creates a dramatic impact feel on hits.
///
/// This is an autoload-style utility. Add it to the scene tree and call
/// HitStop.Instance.Freeze() from anywhere.
/// </summary>
public partial class HitStop : Node
{
    /// <summary>
    /// Singleton instance for easy access from other scripts.
    /// </summary>
    public static HitStop Instance { get; private set; }

    private Timer _timer;
    private bool _isFrozen;

    public override void _Ready()
    {
        Instance = this;

        _timer = new Timer();
        _timer.OneShot = true;
        _timer.ProcessMode = ProcessModeEnum.Always; // Still processes during time freeze
        _timer.Timeout += OnFreezeEnd;
        AddChild(_timer);
    }

    /// <summary>
    /// Freeze the game for a brief moment.
    /// </summary>
    /// <param name="duration">How long to freeze in real seconds (e.g., 0.05).</param>
    /// <param name="timeScale">Time scale during freeze (0.0 = complete stop, 0.05 = very slow).</param>
    public void Freeze(float duration = 0.05f, float timeScale = 0.05f)
    {
        if (_isFrozen) return;

        _isFrozen = true;
        Engine.TimeScale = timeScale;
        _timer.WaitTime = duration;
        _timer.Start();

        GD.Print($"Hit stop: {duration}s at {timeScale}x speed");
    }

    private void OnFreezeEnd()
    {
        Engine.TimeScale = 1.0;
        _isFrozen = false;
    }
}
