# Lesson 50: Inventory UI

## Learning Objectives
- Build a grid-based inventory UI using `GridContainer` and dynamically created buttons
- Implement a tooltip system that shows item details on hover
- Display equipment slots (weapon, armor, accessory) with visual feedback
- Connect the dialogue system to the inventory system using signals
- Understand the complete project structure with scenes and scripts working together

## Content

### Grid Layout

The inventory UI uses a `GridContainer` to display slots in a 4x4 grid. Each slot is a `Button` that shows the item color and quantity:

```csharp
public partial class InventoryUI : CanvasLayer
{
    private GridContainer _grid;
    private PanelContainer _mainPanel;
    private InventoryManager _inventory;
    private Label _tooltipLabel;
    private PanelContainer _tooltipPanel;

    // Equipment slot references
    private PanelContainer _weaponPanel;
    private PanelContainer _armorPanel;
    private PanelContainer _accessoryPanel;

    private bool _isVisible = false;

    public override void _Ready()
    {
        _mainPanel = GetNode<PanelContainer>("MainPanel");
        _grid = GetNode<GridContainer>("MainPanel/HBox/InventoryGrid");
        _tooltipPanel = GetNode<PanelContainer>("TooltipPanel");
        _tooltipLabel = GetNode<Label>("TooltipPanel/TooltipLabel");

        _weaponPanel = GetNode<PanelContainer>("MainPanel/HBox/EquipPanel/WeaponSlot");
        _armorPanel = GetNode<PanelContainer>("MainPanel/HBox/EquipPanel/ArmorSlot");
        _accessoryPanel = GetNode<PanelContainer>(
            "MainPanel/HBox/EquipPanel/AccessorySlot");

        _mainPanel.Visible = false;
        _tooltipPanel.Visible = false;

        // Create the inventory manager
        _inventory = new InventoryManager();
        _inventory.InventoryChanged += RefreshUI;

        // Listen for items received from dialogue
        var dm = GetNode<DialogueManager>("/root/DialogueManager");
        dm.ItemReceived += OnItemReceived;

        CreateSlotButtons();
        RefreshUI();
    }

    private void CreateSlotButtons()
    {
        for (int i = 0; i < InventoryManager.TotalSlots; i++)
        {
            var slotButton = new Button();
            slotButton.CustomMinimumSize = new Vector2(64, 64);

            int index = i;
            slotButton.Pressed += () => OnSlotClicked(index);
            slotButton.MouseEntered += () => OnSlotHovered(index);
            slotButton.MouseExited += OnSlotUnhovered;

            _grid.AddChild(slotButton);
        }
    }

    private void RefreshUI()
    {
        // Update inventory grid
        var buttons = _grid.GetChildren();
        for (int i = 0; i < buttons.Count; i++)
        {
            if (buttons[i] is Button btn)
            {
                var slot = _inventory.GetSlot(i);
                if (slot != null && !slot.IsEmpty)
                {
                    // Show colored square and quantity
                    btn.Modulate = slot.Item.DisplayColor;
                    btn.Text = slot.Quantity > 1 ? slot.Quantity.ToString() : "";
                }
                else
                {
                    btn.Modulate = new Color(0.3f, 0.3f, 0.3f);
                    btn.Text = "";
                }
            }
        }

        // Update equipment slots
        UpdateEquipSlot(_weaponPanel, _inventory.WeaponSlot, "Weapon");
        UpdateEquipSlot(_armorPanel, _inventory.ArmorSlot, "Armor");
        UpdateEquipSlot(_accessoryPanel, _inventory.AccessorySlot, "Accessory");
    }

    private void UpdateEquipSlot(PanelContainer panel, InventorySlot slot,
                                  string label)
    {
        var colorRect = panel.GetNodeOrNull<ColorRect>("ItemColor");
        var nameLabel = panel.GetNodeOrNull<Label>("SlotLabel");

        if (colorRect != null)
        {
            if (!slot.IsEmpty)
            {
                colorRect.Color = slot.Item.DisplayColor;
            }
            else
            {
                colorRect.Color = new Color(0.2f, 0.2f, 0.2f);
            }
        }

        if (nameLabel != null)
        {
            nameLabel.Text = !slot.IsEmpty ? slot.Item.Name : label;
        }
    }

    private void OnSlotClicked(int index)
    {
        _inventory.EquipItem(index);
    }

    private void OnSlotHovered(int index)
    {
        var slot = _inventory.GetSlot(index);
        if (slot != null && !slot.IsEmpty)
        {
            _tooltipLabel.Text = $"{slot.Item.Name}\n{slot.Item.Description}";
            _tooltipPanel.Visible = true;
        }
    }

    private void OnSlotUnhovered()
    {
        _tooltipPanel.Visible = false;
    }

    private void OnItemReceived(string itemId)
    {
        _inventory.AddItem(itemId);
        GD.Print($"Received item: {itemId}");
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

    public InventoryManager GetInventory()
    {
        return _inventory;
    }
}
```

---

### Tooltip System

Tooltips appear when the mouse hovers over an inventory slot, showing the item's name, description, and stats:

```csharp
private void ShowTooltip(ItemData item, Vector2 position)
{
    string tooltipText = $"[b]{item.Name}[/b]\n{item.Description}";

    if (item.AttackBonus > 0)
        tooltipText += $"\nAttack: +{item.AttackBonus}";
    if (item.DefenseBonus > 0)
        tooltipText += $"\nDefense: +{item.DefenseBonus}";
    if (item.HealthBonus > 0)
        tooltipText += $"\nHealth: +{item.HealthBonus}";

    _tooltipLabel.Text = tooltipText;
    _tooltipPanel.Visible = true;
    _tooltipPanel.Position = position + new Vector2(10, 10);
}
```

This method builds up a formatted string with the item name in bold (using BBCode if using a `RichTextLabel`), followed by the description and any non-zero stat bonuses.

---

### Combining Dialogue with Inventory

When dialogue actions trigger item transfers, the DialogueManager emits an `ItemReceived` signal that the InventoryUI listens to:

```csharp
// In dialogue JSON:
// "action": "give_item:health_potion"

// In DialogueManager:
private void ExecuteAction(string action)
{
    if (action.StartsWith("give_item:"))
    {
        string itemId = action.Substring("give_item:".Length);
        EmitSignal(SignalName.ItemReceived, itemId);
    }
}

// In InventoryUI._Ready():
dm.ItemReceived += OnItemReceived;

private void OnItemReceived(string itemId)
{
    _inventory.AddItem(itemId);
}
```

This creates a clean separation of concerns: the dialogue system does not need to know about inventory internals, and the inventory does not need to know about dialogue. The signal is the bridge between them.

---

### Project Structure

```
Module14-DialogueInventory/
  project/
    project.godot
    DialogueInventoryDemo.csproj
    scenes/
      Main.tscn
      Player.tscn
      NPC.tscn
      DialogueUI.tscn
      InventoryUI.tscn
    scripts/
      Player.cs
      NPC.cs
      DialogueManager.cs
      DialogueData.cs
      DialogueUI.cs
      InventoryManager.cs
      InventoryUI.cs
      ItemData.cs
      ItemDatabase.cs
      GameManager.cs
    dialogue/
      merchant.json
      guard.json
    items/
```

## Summary
- The **inventory UI** uses a `GridContainer` with dynamically created `Button` nodes, one per slot.
- **Tooltips** display item name, description, and stat bonuses when hovering over a filled slot.
- **Equipment slots** show the currently equipped weapon, armor, and accessory with color and name.
- **Dialogue-inventory integration** uses signals: the `DialogueManager` emits `ItemReceived`, and the `InventoryUI` handles it by adding the item to the inventory.
- This signal-based approach keeps systems decoupled, so each system can be modified independently.

## Next Steps
In Module 15, you will learn about procedural generation, starting with random number generation, seeds, and noise functions for generating game content algorithmically.
