using Godot;

/// <summary>
/// Floating damage number that rises and fades out.
/// Instantiate this, set its properties, and add to the scene tree.
/// It will animate itself and self-destruct.
/// </summary>
public partial class DamageNumber : Node2D
{
    private Label _label;
    private float _floatSpeed = 60.0f;
    private float _lifetime = 0.8f;

    /// <summary>
    /// Spawn a damage number at the given position.
    /// Call this static method from anywhere.
    /// </summary>
    public static void Spawn(Node parent, Vector2 position, int damage, Color color)
    {
        var dmgNum = new DamageNumber();
        dmgNum.GlobalPosition = position;
        dmgNum._damage = damage;
        dmgNum._color = color;
        parent.AddChild(dmgNum);
    }

    private int _damage;
    private Color _color = new Color(1, 1, 1, 1);

    public override void _Ready()
    {
        // Create the label
        _label = new Label();
        _label.Text = _damage.ToString();
        _label.AddThemeColorOverride("font_color", _color);
        _label.AddThemeFontSizeOverride("font_size", 20);
        _label.HorizontalAlignment = HorizontalAlignment.Center;
        _label.Position = new Vector2(-20, -15);
        AddChild(_label);

        // Slight random horizontal offset for variety
        float offsetX = (float)GD.RandRange(-15.0, 15.0);
        Position += new Vector2(offsetX, 0);

        // Animate: float up and fade out
        var tween = CreateTween();
        tween.SetParallel(true);
        tween.TweenProperty(this, "position",
            Position + new Vector2(0, -50), _lifetime)
            .SetEase(Tween.EaseType.Out)
            .SetTrans(Tween.TransitionType.Cubic);
        tween.TweenProperty(this, "modulate",
            new Color(1, 1, 1, 0), _lifetime)
            .SetEase(Tween.EaseType.In)
            .SetTrans(Tween.TransitionType.Cubic);
        tween.TweenProperty(_label, "theme_override_font_sizes/font_size",
            12, _lifetime);

        // Self-destruct after animation
        tween.SetParallel(false);
        tween.TweenCallback(Callable.From(QueueFree));
    }
}
