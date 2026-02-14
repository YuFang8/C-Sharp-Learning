using Godot;

public enum ItemType
{
    HealthPotion,
    SpeedBoost,
    AttackUp,
    Shield,
    Key,
    Gold,
}

public class ItemData
{
    public string Name { get; set; }
    public ItemType Type { get; set; }
    public int Value { get; set; }
    public Color DisplayColor { get; set; }
    public string Description { get; set; }

    public ItemData(string name, ItemType type, int value, Color color, string description)
    {
        Name = name;
        Type = type;
        Value = value;
        DisplayColor = color;
        Description = description;
    }
}
