using Godot;

public partial class InventoryUI : Control
{
    private bool _isVisible = false;
    private VBoxContainer _slotContainer;
    private PlayerController _player;

    public override void _Ready()
    {
        _slotContainer = GetNode<VBoxContainer>("Panel/SlotContainer");
        Visible = false;
    }

    public void Toggle()
    {
        _isVisible = !_isVisible;
        Visible = _isVisible;

        if (_isVisible)
        {
            RefreshDisplay();
        }
    }

    public void SetPlayer(PlayerController player)
    {
        _player = player;
    }

    public void RefreshDisplay()
    {
        foreach (Node child in _slotContainer.GetChildren())
        {
            child.QueueFree();
        }

        if (_player == null) return;

        ItemData[] slots = _player.Inventory.GetAllSlots();

        for (int i = 0; i < slots.Length; i++)
        {
            var slotUI = new HBoxContainer();

            var slotLabel = new Label();
            slotLabel.CustomMinimumSize = new Vector2(150, 30);

            if (slots[i] != null)
            {
                slotLabel.Text = (i + 1) + ". " + slots[i].Name;
                slotLabel.AddThemeColorOverride("font_color", slots[i].DisplayColor);

                var useButton = new Button();
                useButton.Text = "Use";
                int slotIndex = i;
                useButton.Pressed += () =>
                {
                    _player.UseItem(slotIndex);
                    RefreshDisplay();
                };
                slotUI.AddChild(slotLabel);
                slotUI.AddChild(useButton);
            }
            else
            {
                slotLabel.Text = (i + 1) + ". [Empty]";
                slotLabel.AddThemeColorOverride("font_color", new Color(0.5f, 0.5f, 0.5f));
                slotUI.AddChild(slotLabel);
            }

            _slotContainer.AddChild(slotUI);
        }
    }
}
