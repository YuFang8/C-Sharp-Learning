# Lesson 49: Inventory System

## Learning Objectives
- Design item data using C# classes with properties for name, type, stats, and stacking
- Build a static item database to hold all item definitions
- Create inventory slots that track item references and quantities
- Implement an InventoryManager with add, stack, and equip operations
- Understand equipment slots (weapon, armor, accessory) with swap logic

## Content

### Item Data

Items are defined as simple C# classes. Each item has an ID, name, description, color (for the visual), and type:

```csharp
public enum ItemType
{
    Consumable,
    Weapon,
    Armor,
    Accessory,
    Material,
}

public class ItemData
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Color DisplayColor { get; set; }
    public ItemType Type { get; set; }
    public int MaxStack { get; set; } = 1;

    // Stats for equipment
    public int AttackBonus { get; set; } = 0;
    public int DefenseBonus { get; set; } = 0;
    public int HealthBonus { get; set; } = 0;
}
```

The `ItemType` enum determines how the item behaves: consumables can be used, weapons/armor/accessories can be equipped, and materials are crafting ingredients or currency.

---

### Item Database

A static database holds all item definitions. Using a static class ensures there is one global registry of items:

```csharp
public static class ItemDatabase
{
    private static Dictionary<string, ItemData> _items = new();

    static ItemDatabase()
    {
        RegisterItem(new ItemData
        {
            Id = "health_potion",
            Name = "Health Potion",
            Description = "Restores 50 HP when consumed.",
            DisplayColor = new Color(1, 0.2, 0.2),
            Type = ItemType.Consumable,
            MaxStack = 10,
            HealthBonus = 50,
        });

        RegisterItem(new ItemData
        {
            Id = "iron_sword",
            Name = "Iron Sword",
            Description = "A sturdy sword. +10 Attack.",
            DisplayColor = new Color(0.7, 0.7, 0.8),
            Type = ItemType.Weapon,
            AttackBonus = 10,
        });

        RegisterItem(new ItemData
        {
            Id = "leather_armor",
            Name = "Leather Armor",
            Description = "Basic protection. +5 Defense.",
            DisplayColor = new Color(0.6, 0.4, 0.2),
            Type = ItemType.Armor,
            DefenseBonus = 5,
        });

        RegisterItem(new ItemData
        {
            Id = "magic_ring",
            Name = "Magic Ring",
            Description = "A ring that glows faintly. +20 HP.",
            DisplayColor = new Color(0.3, 0.8, 1),
            Type = ItemType.Accessory,
            HealthBonus = 20,
        });

        RegisterItem(new ItemData
        {
            Id = "gold_coin",
            Name = "Gold Coin",
            Description = "Shiny currency.",
            DisplayColor = new Color(1, 0.85, 0),
            Type = ItemType.Material,
            MaxStack = 99,
        });

        RegisterItem(new ItemData
        {
            Id = "emerald",
            Name = "Emerald",
            Description = "A precious green gem.",
            DisplayColor = new Color(0.1, 0.8, 0.3),
            Type = ItemType.Material,
            MaxStack = 10,
        });
    }

    public static void RegisterItem(ItemData item)
    {
        _items[item.Id] = item;
    }

    public static ItemData GetItem(string id)
    {
        return _items.ContainsKey(id) ? _items[id] : null;
    }
}
```

The static constructor runs automatically the first time any code references `ItemDatabase`. All items are registered once and can be looked up by ID from anywhere.

---

### Inventory Slot

Each slot in the inventory holds an item reference and a quantity:

```csharp
public class InventorySlot
{
    public ItemData Item { get; set; }
    public int Quantity { get; set; }

    public bool IsEmpty => Item == null;

    public InventorySlot()
    {
        Item = null;
        Quantity = 0;
    }

    public bool CanAddItem(ItemData item)
    {
        if (IsEmpty) return true;
        if (Item.Id == item.Id && Quantity < item.MaxStack) return true;
        return false;
    }
}
```

The `CanAddItem` method checks two conditions: either the slot is empty, or it already contains the same item type and has room in the stack.

---

### Inventory Manager

The InventoryManager holds the grid of slots and equipment slots. It handles adding items (with stacking logic) and equipping items:

```csharp
public class InventoryManager
{
    public const int GridWidth = 4;
    public const int GridHeight = 4;
    public const int TotalSlots = GridWidth * GridHeight;

    private InventorySlot[] _slots;

    // Equipment slots
    public InventorySlot WeaponSlot { get; private set; } = new();
    public InventorySlot ArmorSlot { get; private set; } = new();
    public InventorySlot AccessorySlot { get; private set; } = new();

    public event System.Action InventoryChanged;

    public InventoryManager()
    {
        _slots = new InventorySlot[TotalSlots];
        for (int i = 0; i < TotalSlots; i++)
        {
            _slots[i] = new InventorySlot();
        }
    }

    public InventorySlot GetSlot(int index)
    {
        if (index >= 0 && index < TotalSlots)
            return _slots[index];
        return null;
    }

    public bool AddItem(string itemId, int quantity = 1)
    {
        var item = ItemDatabase.GetItem(itemId);
        if (item == null) return false;

        // First try to stack with existing items
        for (int i = 0; i < TotalSlots; i++)
        {
            if (!_slots[i].IsEmpty && _slots[i].Item.Id == itemId)
            {
                int canAdd = item.MaxStack - _slots[i].Quantity;
                if (canAdd > 0)
                {
                    int toAdd = System.Math.Min(quantity, canAdd);
                    _slots[i].Quantity += toAdd;
                    quantity -= toAdd;
                    if (quantity <= 0)
                    {
                        InventoryChanged?.Invoke();
                        return true;
                    }
                }
            }
        }

        // Then try empty slots
        for (int i = 0; i < TotalSlots; i++)
        {
            if (_slots[i].IsEmpty)
            {
                int toAdd = System.Math.Min(quantity, item.MaxStack);
                _slots[i].Item = item;
                _slots[i].Quantity = toAdd;
                quantity -= toAdd;
                if (quantity <= 0)
                {
                    InventoryChanged?.Invoke();
                    return true;
                }
            }
        }

        InventoryChanged?.Invoke();
        return quantity <= 0;
    }

    public bool EquipItem(int slotIndex)
    {
        var slot = GetSlot(slotIndex);
        if (slot == null || slot.IsEmpty) return false;

        InventorySlot targetEquipSlot = slot.Item.Type switch
        {
            ItemType.Weapon => WeaponSlot,
            ItemType.Armor => ArmorSlot,
            ItemType.Accessory => AccessorySlot,
            _ => null,
        };

        if (targetEquipSlot == null) return false;

        // Swap the equipped item with the inventory item
        var tempItem = targetEquipSlot.Item;
        var tempQty = targetEquipSlot.Quantity;

        targetEquipSlot.Item = slot.Item;
        targetEquipSlot.Quantity = slot.Quantity;

        slot.Item = tempItem;
        slot.Quantity = tempQty;

        InventoryChanged?.Invoke();
        return true;
    }
}
```

Key design decisions in the `AddItem` method:
1. **Stack first**: The method first tries to add to existing stacks of the same item.
2. **Then use empty slots**: If no existing stack has room, it finds an empty slot.
3. **Event notification**: The `InventoryChanged` event fires so the UI can refresh.

The `EquipItem` method swaps the inventory slot contents with the corresponding equipment slot. If a weapon is already equipped and you equip a new one, the old weapon goes back into the inventory slot.

## Summary
- **ItemData** defines each item's properties: ID, name, description, type, stack limit, and stat bonuses.
- **ItemDatabase** is a static registry that holds all item definitions, accessible by string ID.
- **InventorySlot** pairs an item reference with a quantity and checks stacking eligibility.
- **InventoryManager** manages a grid of 16 slots plus 3 equipment slots (weapon, armor, accessory).
- Adding items prioritizes stacking with existing items before filling empty slots.
- Equipping an item swaps it with whatever is currently in the matching equipment slot.

## Next Steps
In the next lesson, you will build the inventory UI with a grid layout, tooltips, equipment display, and integration between the dialogue and inventory systems.
