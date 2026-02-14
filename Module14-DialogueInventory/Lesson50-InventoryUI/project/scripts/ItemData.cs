using Godot;

/// <summary>
/// Represents the type of an item, determining which equipment slot it fits in.
/// </summary>
public enum ItemType
{
    Consumable,
    Weapon,
    Armor,
    Accessory,
    Material,
}

/// <summary>
/// Data definition for a single item type.
/// Contains all properties that define what an item is.
/// </summary>
public class ItemData
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Color DisplayColor { get; set; }
    public ItemType Type { get; set; }
    public int MaxStack { get; set; } = 1;

    // Equipment stat bonuses
    public int AttackBonus { get; set; } = 0;
    public int DefenseBonus { get; set; } = 0;
    public int HealthBonus { get; set; } = 0;
}

/// <summary>
/// Represents a single inventory slot that can hold one type of item
/// with a quantity up to the item's max stack.
/// </summary>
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

    public void Clear()
    {
        Item = null;
        Quantity = 0;
    }
}
