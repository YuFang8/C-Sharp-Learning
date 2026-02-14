using Godot;
using System.Collections.Generic;

/// <summary>
/// Static database of all item definitions.
/// Items are registered at class initialization and can be looked up by ID.
/// </summary>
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
            DisplayColor = new Color(1, 0.2f, 0.2f),
            Type = ItemType.Consumable,
            MaxStack = 10,
            HealthBonus = 50,
        });

        RegisterItem(new ItemData
        {
            Id = "iron_sword",
            Name = "Iron Sword",
            Description = "A sturdy sword forged from iron. +10 Attack.",
            DisplayColor = new Color(0.7f, 0.7f, 0.8f),
            Type = ItemType.Weapon,
            AttackBonus = 10,
        });

        RegisterItem(new ItemData
        {
            Id = "leather_armor",
            Name = "Leather Armor",
            Description = "Basic leather protection. +5 Defense.",
            DisplayColor = new Color(0.6f, 0.4f, 0.2f),
            Type = ItemType.Armor,
            DefenseBonus = 5,
        });

        RegisterItem(new ItemData
        {
            Id = "magic_ring",
            Name = "Magic Ring",
            Description = "A ring that glows with faint energy. +20 HP.",
            DisplayColor = new Color(0.3f, 0.8f, 1.0f),
            Type = ItemType.Accessory,
            HealthBonus = 20,
        });

        RegisterItem(new ItemData
        {
            Id = "gold_coin",
            Name = "Gold Coin",
            Description = "Shiny gold currency.",
            DisplayColor = new Color(1, 0.85f, 0),
            Type = ItemType.Material,
            MaxStack = 99,
        });

        RegisterItem(new ItemData
        {
            Id = "emerald",
            Name = "Emerald",
            Description = "A precious green gemstone.",
            DisplayColor = new Color(0.1f, 0.8f, 0.3f),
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

    public static IEnumerable<ItemData> GetAllItems()
    {
        return _items.Values;
    }
}
