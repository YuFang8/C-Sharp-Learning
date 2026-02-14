# Lesson 56: Capstone Progression

## Learning Objectives
- Implement the dungeon generator with room placement, corridor connection, and entity spawning
- Build an item system with six item types and a weighted random drop system
- Create an inventory system with limited slots and item usage
- Add floor progression with difficulty scaling for enemies and item distribution
- Implement a save/load system using JSON serialization
- Handle locked doors and keys as a progression mechanic

## Content

### Dungeon Generator

The DungeonGenerator creates rooms, connects them with corridors, and places entities:

```csharp
using Godot;
using System.Collections.Generic;

public partial class DungeonGenerator : Node
{
    public const int TileSize = 32;
    public const int DungeonWidth = 60;
    public const int DungeonHeight = 40;
    public const int MinRoomSize = 5;
    public const int MaxRoomSize = 10;
    public const int MinRooms = 5;
    public const int MaxRooms = 9;
    public const int MaxPlacementAttempts = 100;

    private RandomNumberGenerator _rng = new();

    public DungeonData Generate(int floor)
    {
        _rng.Randomize();

        var data = new DungeonData(DungeonWidth, DungeonHeight);

        // Fill everything with walls initially
        for (int x = 0; x < DungeonWidth; x++)
            for (int y = 0; y < DungeonHeight; y++)
                data.Tiles[x, y] = DungeonData.TileType.Wall;

        // Generate rooms
        int targetRooms = _rng.RandiRange(MinRooms, MaxRooms);
        for (int i = 0; i < MaxPlacementAttempts && data.Rooms.Count < targetRooms; i++)
            TryPlaceRoom(data);

        if (data.Rooms.Count < 2)
            ForcePlaceRooms(data, 2 - data.Rooms.Count);

        // Connect rooms with corridors
        for (int i = 0; i < data.Rooms.Count - 1; i++)
            ConnectRooms(data, data.Rooms[i], data.Rooms[i + 1]);

        // Set start room and stairs
        data.Rooms[0].IsStartRoom = true;
        data.Rooms[data.Rooms.Count - 1].HasStairs = true;
        data.PlayerSpawn = data.Rooms[0].Center;
        data.StairsPosition = data.Rooms[data.Rooms.Count - 1].Center;
        data.Tiles[data.StairsPosition.X, data.StairsPosition.Y] = DungeonData.TileType.Stairs;

        // Place enemies (more on deeper floors)
        int enemyCount = 3 + floor * 2;
        PlaceEnemies(data, enemyCount);

        // Place items
        int itemCount = 2 + floor;
        PlaceItems(data, itemCount);

        // Place locked door on some floors
        if (floor % 3 == 0 && data.Rooms.Count >= 4)
            PlaceLockedDoor(data);

        return data;
    }

    // ... (TryPlaceRoom, ForcePlaceRooms, ConnectRooms, PlaceEnemies,
    //      PlaceItems, PlaceLockedDoor, GetFloorTiles methods)
}
```

Key scaling behaviors:
- **Enemy count**: `3 + floor * 2` -- increases linearly with floor depth.
- **Item count**: `2 + floor` -- more items on deeper floors to compensate for difficulty.
- **Locked doors**: Every 3rd floor adds a locked door between rooms 2 and 3, with a key in room 1.

---

### Item System

#### Item Data

```csharp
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
}
```

#### Inventory System

```csharp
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
        return false; // Inventory full
    }

    public ItemData GetItem(int slot) { ... }
    public void RemoveItem(int slot) { ... }
    public bool IsFull() { ... }
}
```

#### Item Database with Weighted Drops

```csharp
public partial class ItemDatabase : Node
{
    private List<ItemData> _items = new();
    private RandomNumberGenerator _rng = new();

    private void InitializeItems()
    {
        _items.Add(new ItemData("Health Potion", ItemType.HealthPotion, 30,
            new Color(1.0f, 0.2f, 0.2f, 1.0f), "Restores 30 HP."));
        _items.Add(new ItemData("Speed Boost", ItemType.SpeedBoost, 30,
            new Color(0.2f, 1.0f, 0.2f, 1.0f), "Permanently increases speed by 30."));
        _items.Add(new ItemData("Attack Up", ItemType.AttackUp, 5,
            new Color(1.0f, 0.5f, 0.0f, 1.0f), "Permanently increases attack by 5."));
        _items.Add(new ItemData("Shield", ItemType.Shield, 3,
            new Color(0.3f, 0.3f, 1.0f, 1.0f), "Permanently increases defense by 3."));
        _items.Add(new ItemData("Key", ItemType.Key, 1,
            new Color(1.0f, 0.85f, 0.0f, 1.0f), "Opens locked doors."));
        _items.Add(new ItemData("Gold", ItemType.Gold, 10,
            new Color(1.0f, 0.9f, 0.3f, 1.0f), "10 gold coins."));
    }

    public ItemData GetRandomItem()
    {
        int roll = _rng.RandiRange(1, 100);

        if (roll <= 25) return CloneItem(0);      // Health Potion (25%)
        if (roll <= 50) return CloneItem(5);       // Gold (25%)
        if (roll <= 65) return CloneItem(1);       // Speed Boost (15%)
        if (roll <= 80) return CloneItem(2);       // Attack Up (15%)
        if (roll <= 90) return CloneItem(3);       // Shield (10%)
        return CloneItem(4);                        // Key (10%)
    }
}
```

#### Using Items

In the PlayerController, items are consumed based on their type:

```csharp
public void UseItem(int slotIndex)
{
    ItemData item = Inventory.GetItem(slotIndex);
    if (item == null) return;

    switch (item.Type)
    {
        case ItemType.HealthPotion:
            Stats.Heal(item.Value);
            EmitSignal(SignalName.HealthChanged, Stats.CurrentHP, Stats.MaxHP);
            break;
        case ItemType.SpeedBoost:
            Stats.Speed += item.Value;
            EmitSignal(SignalName.StatsChanged);
            break;
        case ItemType.AttackUp:
            Stats.Attack += item.Value;
            EmitSignal(SignalName.StatsChanged);
            break;
        case ItemType.Shield:
            Stats.Defense += item.Value;
            EmitSignal(SignalName.StatsChanged);
            break;
    }

    Inventory.RemoveItem(slotIndex);
}
```

---

### Save/Load System

```csharp
using Godot;
using System.Text.Json;

public partial class SaveManager : Node
{
    private const string SavePath = "user://savegame.json";

    public class SaveData
    {
        public int Floor { get; set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public float Speed { get; set; }
        public int Gold { get; set; }
        public int Keys { get; set; }
        public int EnemiesKilled { get; set; }
    }

    public void SaveGame(PlayerController player, GameManager gameManager)
    {
        var data = new SaveData
        {
            Floor = gameManager.CurrentFloor,
            HP = player.Stats.CurrentHP,
            MaxHP = player.Stats.MaxHP,
            Attack = player.Stats.Attack,
            Defense = player.Stats.Defense,
            Speed = player.Stats.Speed,
            Gold = player.Stats.Gold,
            Keys = player.Stats.Keys,
            EnemiesKilled = gameManager.EnemiesKilled,
        };

        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Write);
        if (file != null)
        {
            file.StoreString(json);
        }
    }

    public SaveData LoadGame() { ... }
    public bool HasSaveFile() { ... }
    public void DeleteSave() { ... }
}
```

The save system stores player stats and game progress. The save is written when the player descends stairs and deleted on death (permadeath).

## Summary
- The **DungeonGenerator** places rooms with overlap checking, connects them with L-shaped corridors, and distributes enemies/items based on floor depth.
- **Six item types** cover healing, stat boosts, keys, and currency, with weighted random drops favoring common items.
- The **InventorySystem** uses a fixed-size slot array with simple add/remove/check operations.
- **Floor progression** scales enemy count, item count, and difficulty multiplier with each descent.
- The **SaveManager** serializes player stats and floor number to JSON, enabling continue functionality.
- **Locked doors** and keys add a light puzzle element on every 3rd floor.

## Next Steps
In the next lesson, you will build the full UI system: HUD, inventory screen, minimap, title screen, and death screen.
