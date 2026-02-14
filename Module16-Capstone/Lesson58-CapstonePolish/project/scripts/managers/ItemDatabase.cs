using Godot;
using System.Collections.Generic;

public partial class ItemDatabase : Node
{
    private List<ItemData> _items = new();
    private RandomNumberGenerator _rng = new();

    public override void _Ready()
    {
        _rng.Randomize();
        InitializeItems();
    }

    private void InitializeItems()
    {
        _items.Add(new ItemData(
            "Health Potion", ItemType.HealthPotion, 30,
            new Color(1.0f, 0.2f, 0.2f, 1.0f),
            "Restores 30 HP."
        ));

        _items.Add(new ItemData(
            "Speed Boost", ItemType.SpeedBoost, 30,
            new Color(0.2f, 1.0f, 0.2f, 1.0f),
            "Permanently increases speed by 30."
        ));

        _items.Add(new ItemData(
            "Attack Up", ItemType.AttackUp, 5,
            new Color(1.0f, 0.5f, 0.0f, 1.0f),
            "Permanently increases attack by 5."
        ));

        _items.Add(new ItemData(
            "Shield", ItemType.Shield, 3,
            new Color(0.3f, 0.3f, 1.0f, 1.0f),
            "Permanently increases defense by 3."
        ));

        _items.Add(new ItemData(
            "Key", ItemType.Key, 1,
            new Color(1.0f, 0.85f, 0.0f, 1.0f),
            "Opens locked doors."
        ));

        _items.Add(new ItemData(
            "Gold", ItemType.Gold, 10,
            new Color(1.0f, 0.9f, 0.3f, 1.0f),
            "10 gold coins."
        ));
    }

    public ItemData GetRandomItem()
    {
        int roll = _rng.RandiRange(1, 100);

        if (roll <= 25) return CloneItem(0);      // Health Potion
        if (roll <= 50) return CloneItem(5);       // Gold
        if (roll <= 65) return CloneItem(1);       // Speed Boost
        if (roll <= 80) return CloneItem(2);       // Attack Up
        if (roll <= 90) return CloneItem(3);       // Shield
        return CloneItem(4);                        // Key
    }

    public ItemData GetItemByType(ItemType type)
    {
        foreach (var item in _items)
        {
            if (item.Type == type)
            {
                return CloneItem(_items.IndexOf(item));
            }
        }
        return null;
    }

    private ItemData CloneItem(int index)
    {
        if (index < 0 || index >= _items.Count) return _items[0];

        var original = _items[index];
        return new ItemData(
            original.Name, original.Type, original.Value,
            original.DisplayColor, original.Description
        );
    }
}
