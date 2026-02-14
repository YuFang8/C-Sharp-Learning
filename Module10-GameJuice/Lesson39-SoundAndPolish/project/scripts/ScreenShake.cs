using Godot;

/// <summary>
/// Screen shake effect using Camera2D offset.
/// Attach this script to a Camera2D node.
/// Call Shake() to trigger a screen shake with configurable intensity and duration.
/// </summary>
public partial class ScreenShake : Camera2D
{
    /// <summary>
    /// Current shake intensity (decreases over time).
    /// </summary>
    private float _shakeIntensity = 0.0f;

    /// <summary>
    /// How quickly the shake decays (per second).
    /// </summary>
    private float _shakeDecay = 5.0f;

    /// <summary>
    /// Maximum offset in pixels during the shake.
    /// </summary>
    private float _maxOffset = 10.0f;

    public override void _Process(double delta)
    {
        if (_shakeIntensity > 0)
        {
            // Generate random offset based on current intensity
            Offset = new Vector2(
                (float)GD.RandRange(-_maxOffset, _maxOffset) * _shakeIntensity,
                (float)GD.RandRange(-_maxOffset, _maxOffset) * _shakeIntensity);

            // Decay the intensity over time
            _shakeIntensity -= _shakeDecay * (float)delta;

            if (_shakeIntensity <= 0)
            {
                _shakeIntensity = 0;
                Offset = Vector2.Zero;
            }
        }
    }

    /// <summary>
    /// Trigger a screen shake effect.
    /// </summary>
    /// <param name="intensity">How strong the shake is (0.0 to 1.0).</param>
    /// <param name="duration">How long the shake lasts in seconds.</param>
    public void Shake(float intensity = 0.5f, float duration = 0.3f)
    {
        _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
        _shakeDecay = intensity / duration;
        GD.Print($"Screen shake: intensity={intensity}, duration={duration}");
    }
}
