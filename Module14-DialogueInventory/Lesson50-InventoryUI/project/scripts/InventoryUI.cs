using Godot;

/// <summary>
/// UI layer for the inventory grid and equipment panel.
/// Toggle with I key. Click an equippable item to equip it.
/// Hover over items to see tooltips.
/// </summary>
public partial class InventoryUI : CanvasLayer
{
    private PanelContainer _mainPanel;
    private GridContainer _grid;
    private PanelContainer _tooltipPanel;
    private Label _tooltipLabel;

    // Equipment display labels
    private Label _weaponLabel;
    private Label _armorLabel;
    private Label _accessoryLabel;
    private ColorRect _weaponColor;
    private ColorRect _armorColor;
    private ColorRect _accessoryColor;

    private InventoryManager _inventory;
    private bool _isVisible = false;

    public override void _Ready()
    {
        _mainPanel = GetNode<PanelContainer>("MainPanel");
        _grid = GetNode<GridContainer>("MainPanel/MarginContainer/VBox/HBox/InventoryGrid");
        _tooltipPanel = GetNode<PanelContainer>("TooltipPanel");
        _tooltipLabel = GetNode<Label>("TooltipPanel/MarginContainer/TooltipLabel");

        _weaponLabel = GetNode<Label>(
            "MainPanel/MarginContainer/VBox/HBox/EquipPanel/WeaponSlot/WeaponLabel");
        _armorLabel = GetNode<Label>(
            "MainPanel/MarginContainer/VBox/HBox/EquipPanel/ArmorSlot/ArmorLabel");
        _accessoryLabel = GetNode<Label>(
            "MainPanel/MarginContainer/VBox/HBox/EquipPanel/AccessorySlot/AccessoryLabel");

        _weaponColor = GetNode<ColorRect>(
            "MainPanel/MarginContainer/VBox/HBox/EquipPanel/WeaponSlot/WeaponColor");
        _armorColor = GetNode<ColorRect>(
            "MainPanel/MarginContainer/VBox/HBox/EquipPanel/ArmorSlot/ArmorColor");
        _accessoryColor = GetNode<ColorRect>(
            "MainPanel/MarginContainer/VBox/HBox/EquipPanel/AccessorySlot/AccessoryColor");

        _mainPanel.Visible = false;
        _tooltipPanel.Visible = false;

        // Create inventory data
        _inventory = new InventoryManager();
        _inventory.InventoryChanged += RefreshUI;

        // Listen for items from dialogue
        var dm = GetNode<DialogueManager>("/root/DialogueManager");
        dm.ItemReceived += OnItemReceived;

        // Give player some starting items
        _inventory.AddItem("health_potion", 3);
        _inventory.AddItem("gold_coin", 15);

        CreateSlotButtons();
        RefreshUI();
    }

    private void CreateSlotButtons()
    {
        for (int i = 0; i < InventoryManager.TotalSlots; i++)
        {
            var button = new Button();
            button.CustomMinimumSize = new Vector2(64, 64);
            button.SizeFlagsHorizontal = Control.SizeFlags.Fill;
            button.SizeFlagsVertical = Control.SizeFlags.Fill;

            int index = i;
            button.Pressed += () => OnSlotClicked(index);
            button.MouseEntered += () => OnSlotHovered(index);
            button.MouseExited += OnSlotUnhovered;

            _grid.AddChild(button);
        }
    }

    private void RefreshUI()
    {
        // Update inventory grid buttons
        var buttons = _grid.GetChildren();
        for (int i = 0; i < buttons.Count; i++)
        {
            if (buttons[i] is Button btn)
            {
                var slot = _inventory.GetSlot(i);
                if (slot != null && !slot.IsEmpty)
                {
                    btn.Modulate = slot.Item.DisplayColor;
                    btn.Text = slot.Quantity > 1 ? slot.Quantity.ToString() : "";
                    btn.TooltipText = slot.Item.Name;
                }
                else
                {
                    btn.Modulate = new Color(0.3f, 0.3f, 0.3f);
                    btn.Text = "";
                    btn.TooltipText = "Empty";
                }
            }
        }

        // Update equipment displays
        UpdateEquipDisplay(_weaponLabel, _weaponColor, _inventory.WeaponSlot, "Weapon");
        UpdateEquipDisplay(_armorLabel, _armorColor, _inventory.ArmorSlot, "Armor");
        UpdateEquipDisplay(_accessoryLabel, _accessoryColor,
                           _inventory.AccessorySlot, "Accessory");
    }

    private void UpdateEquipDisplay(Label label, ColorRect colorRect,
                                     InventorySlot slot, string defaultText)
    {
        if (!slot.IsEmpty)
        {
            label.Text = slot.Item.Name;
            colorRect.Color = slot.Item.DisplayColor;
        }
        else
        {
            label.Text = $"[{defaultText}]";
            colorRect.Color = new Color(0.2f, 0.2f, 0.2f);
        }
    }

    private void OnSlotClicked(int index)
    {
        var slot = _inventory.GetSlot(index);
        if (slot == null || slot.IsEmpty)
            return;

        // Try to equip the item
        if (slot.Item.Type == ItemType.Weapon ||
            slot.Item.Type == ItemType.Armor ||
            slot.Item.Type == ItemType.Accessory)
        {
            _inventory.EquipItem(index);
        }
    }

    private void OnSlotHovered(int index)
    {
        var slot = _inventory.GetSlot(index);
        if (slot == null || slot.IsEmpty)
            return;

        string text = $"{slot.Item.Name}\n{slot.Item.Description}";

        if (slot.Item.AttackBonus > 0)
            text += $"\nAttack: +{slot.Item.AttackBonus}";
        if (slot.Item.DefenseBonus > 0)
            text += $"\nDefense: +{slot.Item.DefenseBonus}";
        if (slot.Item.HealthBonus > 0)
            text += $"\nHealth: +{slot.Item.HealthBonus}";

        if (slot.Quantity > 1)
            text += $"\nQuantity: {slot.Quantity}";

        _tooltipLabel.Text = text;
        _tooltipPanel.Visible = true;
    }

    private void OnSlotUnhovered()
    {
        _tooltipPanel.Visible = false;
    }

    private void OnItemReceived(string itemId)
    {
        _inventory.AddItem(itemId);
        GD.Print($"Item added to inventory: {itemId}");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("inventory"))
        {
            _isVisible = !_isVisible;
            _mainPanel.Visible = _isVisible;
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _Process(double delta)
    {
        // Move tooltip to follow mouse
        if (_tooltipPanel.Visible)
        {
            Vector2 mousePos = GetViewport().GetMousePosition();
            _tooltipPanel.Position = mousePos + new Vector2(15, 15);

            // Keep tooltip on screen
            Vector2 viewportSize = GetViewport().GetVisibleRect().Size;
            if (_tooltipPanel.Position.X + _tooltipPanel.Size.X > viewportSize.X)
            {
                _tooltipPanel.Position = new Vector2(
                    mousePos.X - _tooltipPanel.Size.X - 15,
                    _tooltipPanel.Position.Y
                );
            }
        }
    }

    public InventoryManager GetInventory()
    {
        return _inventory;
    }
}
