using Godot;

public partial class Item : Area2D
{
    public ItemData Data { get; private set; }
    private ColorRect _sprite;
    private Label _nameLabel;

    public override void _Ready()
    {
        AddToGroup("Interactable");

        _sprite = GetNode<ColorRect>("Sprite");
        _nameLabel = GetNode<Label>("NameLabel");

        if (Data != null)
        {
            ApplyVisuals();
        }

        // Floating animation
        float baseY = Position.Y;
        var tween = CreateTween();
        tween.SetLoops();
        tween.TweenProperty(this, "position:y", baseY - 4, 0.5f)
             .SetTrans(Tween.TransitionType.Sine);
        tween.TweenProperty(this, "position:y", baseY + 4, 0.5f)
             .SetTrans(Tween.TransitionType.Sine);
    }

    public void Initialize(ItemData data)
    {
        Data = data;
        if (_sprite != null)
        {
            ApplyVisuals();
        }
    }

    private void ApplyVisuals()
    {
        _sprite.Color = Data.DisplayColor;
        _nameLabel.Text = Data.Name;
    }
}
