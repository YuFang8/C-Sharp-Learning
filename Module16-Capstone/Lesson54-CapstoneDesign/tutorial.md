# Lesson 54: Capstone Design

## Learning Objectives
- Plan the architecture of a complete 2D roguelike game before writing code
- Design a system overview with autoload singletons for managers
- Organize the scene and script file structure for a multi-system game
- Make key design decisions: real-time combat, TileMapLayer rendering, component-like stats
- Define the game flow from title screen through gameplay to death screen
- Set up the project with the required input map and autoload registrations

## Content

This is the capstone module for the course. You will build a complete **2D roguelike** game that combines everything you have learned: state machines, procedural generation, combat systems, inventory management, save/load, UI, and visual polish.

### What You Will Build

- Procedurally generated dungeon with rooms and corridors
- A player character with stats (HP, Attack, Defense, Speed)
- Four enemy types with different AI behaviors
- Six item types with an inventory system
- Locked doors and keys
- Floor progression with difficulty scaling
- Save/Load system
- Full UI: HUD, inventory, minimap, title screen, death screen

---

### System Overview

```
GameManager (Autoload)
  -- Manages game state, floor transitions, score tracking

DungeonGenerator (Autoload)
  -- Generates rooms, corridors, places enemies/items/stairs

CombatManager (Autoload)
  -- Processes attacks, calculates damage, handles death

ItemDatabase (Autoload)
  -- Defines all item types and their effects
```

Each of these managers is registered as an autoload singleton so they are accessible from any script in the project.

---

### Scene Structure

```
res://
  scenes/
    TitleScreen.tscn
    Game.tscn            -- Main game scene
    DeathScreen.tscn
    Player.tscn
    enemies/
      Slime.tscn
      Skeleton.tscn
      Ghost.tscn
      Boss.tscn
    items/
      Item.tscn          -- Generic item scene (configured per type)
    UI/
      HUD.tscn
      Inventory.tscn
      Minimap.tscn
  scripts/
    player/
      PlayerController.cs
      PlayerStats.cs
    enemies/
      BaseEnemy.cs
      SlimeAI.cs
      SkeletonAI.cs
      GhostAI.cs
      BossAI.cs
    items/
      Item.cs
      ItemData.cs
      InventorySystem.cs
    managers/
      GameManager.cs
      DungeonGenerator.cs
      CombatManager.cs
      ItemDatabase.cs
      SaveManager.cs
    ui/
      HUDController.cs
      InventoryUI.cs
      MinimapController.cs
      TitleScreen.cs
      DeathScreen.cs
    dungeon/
      Room.cs
      DungeonData.cs
```

---

### Design Decisions

1. **Real-time combat** (not turn-based). The player moves freely and attacks with a click or keypress. This is simpler to implement and more action-oriented.
2. **TileMapLayer** for dungeon rendering. We use tile indices to represent floor, wall, and door tiles.
3. **Autoload singletons** for managers. This makes them accessible from any script.
4. **Component-like stats**. Player and enemies share a stats structure (HP, Attack, Defense, Speed) making the combat system uniform.

---

### Game Manager

The `GameManager` is the central coordinator. It tracks the current floor, manages scene transitions, and coordinates between other managers.

```csharp
using Godot;

public partial class GameManager : Node
{
    [Signal]
    public delegate void FloorChangedEventHandler(int floor);

    [Signal]
    public delegate void GameOverEventHandler(int finalFloor, int goldCollected, int enemiesKilled);

    public int CurrentFloor { get; private set; } = 1;
    public int GoldCollected { get; set; } = 0;
    public int EnemiesKilled { get; set; } = 0;
    public bool IsGameActive { get; private set; } = false;

    public void StartNewGame()
    {
        CurrentFloor = 1;
        GoldCollected = 0;
        EnemiesKilled = 0;
        IsGameActive = true;
        GetTree().ChangeSceneToFile("res://scenes/Game.tscn");
    }

    public void DescendToNextFloor()
    {
        CurrentFloor++;
        EmitSignal(SignalName.FloorChanged, CurrentFloor);

        // Reload the game scene to regenerate the dungeon
        GetTree().ReloadCurrentScene();
    }

    public void OnPlayerDeath()
    {
        IsGameActive = false;
        EmitSignal(SignalName.GameOver, CurrentFloor, GoldCollected, EnemiesKilled);
        GetTree().ChangeSceneToFile("res://scenes/DeathScreen.tscn");
    }

    public void ReturnToTitle()
    {
        IsGameActive = false;
        GetTree().ChangeSceneToFile("res://scenes/TitleScreen.tscn");
    }

    /// <summary>
    /// Calculate difficulty multiplier based on current floor.
    /// Enemies get stronger and more numerous as the player descends.
    /// </summary>
    public float GetDifficultyMultiplier()
    {
        return 1.0f + (CurrentFloor - 1) * 0.15f;
    }

    /// <summary>
    /// Returns true if a boss should spawn on the current floor.
    /// Bosses appear every 5 floors.
    /// </summary>
    public bool IsBossFloor()
    {
        return CurrentFloor % 5 == 0;
    }
}
```

---

### Dungeon Data Structures

#### Room.cs

```csharp
using Godot;

public class Room
{
    public Vector2I Position { get; set; }  // Top-left corner in tile coords
    public Vector2I Size { get; set; }      // Width and height in tiles
    public bool HasStairs { get; set; }
    public bool HasLockedDoor { get; set; }
    public bool IsStartRoom { get; set; }

    public Vector2I Center => Position + Size / 2;

    public Rect2I Bounds => new Rect2I(Position, Size);

    public Room(Vector2I position, Vector2I size)
    {
        Position = position;
        Size = size;
    }
}
```

#### DungeonData.cs

```csharp
using Godot;
using System.Collections.Generic;

/// <summary>
/// Holds the generated dungeon layout data.
/// </summary>
public class DungeonData
{
    public enum TileType
    {
        Wall = 0,
        Floor = 1,
        Door = 2,
        LockedDoor = 3,
        Stairs = 4,
    }

    public int Width { get; set; }
    public int Height { get; set; }
    public TileType[,] Tiles { get; set; }
    public List<Room> Rooms { get; set; } = new();
    public Vector2I PlayerSpawn { get; set; }
    public Vector2I StairsPosition { get; set; }
    public List<Vector2I> EnemySpawns { get; set; } = new();
    public List<Vector2I> ItemSpawns { get; set; } = new();

    public DungeonData(int width, int height)
    {
        Width = width;
        Height = height;
        Tiles = new TileType[width, height];
    }
}
```

---

### Game Flow

1. **Title Screen**: New Game / Continue / Quit.
2. **New Game**: `GameManager.StartNewGame()` sets floor to 1, loads Game.tscn.
3. **Game.tscn `_Ready()`**: Generates dungeon, spawns player/enemies/items.
4. **Gameplay loop**: Move, fight, collect items, find stairs.
5. **Stairs reached**: Save game, increment floor, reload Game.tscn.
6. **Player death**: Show DeathScreen with stats, delete save (permadeath).
7. **Continue**: Load save data, restore floor and player stats.

### Input Map Summary

| Action | Key |
|--------|-----|
| `move_left` | A |
| `move_right` | D |
| `move_up` | W |
| `move_down` | S |
| `interact` | E |
| `inventory` | I |
| `attack` | Left Mouse Button / Space |
| `pause` | Escape |

### Autoload Registration

Register these singletons in **Project > Project Settings > Autoload**:

| Name | Script |
|------|--------|
| GameManager | `res://scripts/managers/GameManager.cs` |
| DungeonGenerator | `res://scripts/managers/DungeonGenerator.cs` |
| CombatManager | `res://scripts/managers/CombatManager.cs` |
| ItemDatabase | `res://scripts/managers/ItemDatabase.cs` |
| SaveManager | `res://scripts/managers/SaveManager.cs` |

## Summary
- A **system overview** identifies the key managers (GameManager, DungeonGenerator, CombatManager, ItemDatabase) and their responsibilities.
- **Scene structure** organizes files into logical directories: scenes, scripts, enemies, items, UI, dungeon.
- **Design decisions** establish real-time combat, TileMapLayer rendering, autoload singletons, and shared stats.
- The **GameManager** coordinates game state, floor transitions, difficulty scaling, and scene changes.
- **DungeonData** and **Room** classes hold the generated dungeon layout.
- The **game flow** follows Title -> Game -> (Stairs -> Next Floor / Death -> Death Screen) -> Title.

## Next Steps
In the next lesson, you will implement the core gameplay loop: the player controller, combat system, and enemy AI behaviors.
