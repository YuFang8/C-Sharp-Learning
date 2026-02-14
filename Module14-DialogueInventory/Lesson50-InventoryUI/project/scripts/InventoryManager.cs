using Godot;
using System;

/// <summary>
/// Manages the player's inventory grid and equipment slots.
/// Handles adding items, stacking, and equipping.
/// </summary>
public class InventoryManager
{
    public const int GridWidth = 4;
    public const int GridHeight = 4;
    public const int TotalSlots = GridWidth * GridHeight;

    private InventorySlot[] _slots;

    public InventorySlot WeaponSlot { get; private set; } = new();
    public InventorySlot ArmorSlot { get; private set; } = new();
    public InventorySlot AccessorySlot { get; private set; } = new();

    public event Action InventoryChanged;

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

    /// <summary>
    /// Adds an item to the inventory. Attempts to stack first, then uses empty slots.
    /// Returns true if all items were added successfully.
    /// </summary>
    public bool AddItem(string itemId, int quantity = 1)
    {
        var item = ItemDatabase.GetItem(itemId);
        if (item == null)
        {
            GD.PrintErr($"Item not found in database: {itemId}");
            return false;
        }

        int remaining = quantity;

        // First try to stack with existing items of the same type
        for (int i = 0; i < TotalSlots && remaining > 0; i++)
        {
            if (!_slots[i].IsEmpty && _slots[i].Item.Id == itemId)
            {
                int canAdd = item.MaxStack - _slots[i].Quantity;
                if (canAdd > 0)
                {
                    int toAdd = Math.Min(remaining, canAdd);
                    _slots[i].Quantity += toAdd;
                    remaining -= toAdd;
                }
            }
        }

        // Then try empty slots
        for (int i = 0; i < TotalSlots && remaining > 0; i++)
        {
            if (_slots[i].IsEmpty)
            {
                int toAdd = Math.Min(remaining, item.MaxStack);
                _slots[i].Item = item;
                _slots[i].Quantity = toAdd;
                remaining -= toAdd;
            }
        }

        InventoryChanged?.Invoke();
        return remaining <= 0;
    }

    /// <summary>
    /// Removes a quantity of an item from the inventory.
    /// Returns true if successful.
    /// </summary>
    public bool RemoveItem(string itemId, int quantity = 1)
    {
        int remaining = quantity;

        // Count total available
        int total = 0;
        for (int i = 0; i < TotalSlots; i++)
        {
            if (!_slots[i].IsEmpty && _slots[i].Item.Id == itemId)
            {
                total += _slots[i].Quantity;
            }
        }

        if (total < quantity)
            return false;

        // Remove from slots (last first to keep stacks at the front)
        for (int i = TotalSlots - 1; i >= 0 && remaining > 0; i--)
        {
            if (!_slots[i].IsEmpty && _slots[i].Item.Id == itemId)
            {
                int toRemove = Math.Min(remaining, _slots[i].Quantity);
                _slots[i].Quantity -= toRemove;
                remaining -= toRemove;

                if (_slots[i].Quantity <= 0)
                {
                    _slots[i].Clear();
                }
            }
        }

        InventoryChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Equips the item in the given inventory slot to the appropriate equipment slot.
    /// Swaps with any currently equipped item.
    /// </summary>
    public bool EquipItem(int slotIndex)
    {
        var slot = GetSlot(slotIndex);
        if (slot == null || slot.IsEmpty)
            return false;

        InventorySlot targetEquipSlot = slot.Item.Type switch
        {
            ItemType.Weapon => WeaponSlot,
            ItemType.Armor => ArmorSlot,
            ItemType.Accessory => AccessorySlot,
            _ => null,
        };

        if (targetEquipSlot == null)
            return false; // Item type cannot be equipped

        // Swap: move equipped item to inventory, equip new item
        var tempItem = targetEquipSlot.Item;
        var tempQty = targetEquipSlot.Quantity;

        targetEquipSlot.Item = slot.Item;
        targetEquipSlot.Quantity = slot.Quantity;

        slot.Item = tempItem;
        slot.Quantity = tempQty;

        InventoryChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Swaps two inventory slots.
    /// </summary>
    public void SwapSlots(int indexA, int indexB)
    {
        if (indexA < 0 || indexA >= TotalSlots ||
            indexB < 0 || indexB >= TotalSlots ||
            indexA == indexB)
            return;

        var temp = _slots[indexA];
        _slots[indexA] = _slots[indexB];
        _slots[indexB] = temp;

        InventoryChanged?.Invoke();
    }

    /// <summary>
    /// Checks if the inventory has at least the given quantity of an item.
    /// </summary>
    public bool HasItem(string itemId, int quantity = 1)
    {
        int total = 0;
        for (int i = 0; i < TotalSlots; i++)
        {
            if (!_slots[i].IsEmpty && _slots[i].Item.Id == itemId)
            {
                total += _slots[i].Quantity;
            }
        }
        return total >= quantity;
    }

    /// <summary>
    /// Returns the total quantity of a specific item in the inventory.
    /// </summary>
    public int GetItemCount(string itemId)
    {
        int total = 0;
        for (int i = 0; i < TotalSlots; i++)
        {
            if (!_slots[i].IsEmpty && _slots[i].Item.Id == itemId)
            {
                total += _slots[i].Quantity;
            }
        }
        return total;
    }
}
