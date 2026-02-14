public class InventorySystem
{
    public int MaxSlots { get; private set; }
    private ItemData[] _slots;

    public InventorySystem(int maxSlots)
    {
        MaxSlots = maxSlots;
        _slots = new ItemData[maxSlots];
    }

    public bool AddItem(ItemData item)
    {
        for (int i = 0; i < MaxSlots; i++)
        {
            if (_slots[i] == null)
            {
                _slots[i] = item;
                return true;
            }
        }
        return false;
    }

    public ItemData GetItem(int slot)
    {
        if (slot < 0 || slot >= MaxSlots) return null;
        return _slots[slot];
    }

    public void RemoveItem(int slot)
    {
        if (slot >= 0 && slot < MaxSlots)
        {
            _slots[slot] = null;
        }
    }

    public bool IsFull()
    {
        for (int i = 0; i < MaxSlots; i++)
        {
            if (_slots[i] == null) return false;
        }
        return true;
    }

    public int ItemCount()
    {
        int count = 0;
        for (int i = 0; i < MaxSlots; i++)
        {
            if (_slots[i] != null) count++;
        }
        return count;
    }

    public ItemData[] GetAllSlots()
    {
        return _slots;
    }

    public void Clear()
    {
        for (int i = 0; i < MaxSlots; i++)
        {
            _slots[i] = null;
        }
    }
}
