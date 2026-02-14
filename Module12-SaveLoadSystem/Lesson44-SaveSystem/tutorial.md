# Lesson 44: Complete Save System

## Learning Objectives
- Build a SaveManager singleton that centralizes all save/load operations
- Implement multiple save slots with numbered file paths
- Create an auto-save system using Godot's Timer node
- Build a full game scene with player, collectibles, and save/load UI
- Understand the complete save and load data flow
- Test save system robustness with edge cases

## Content

### Project Setup

1. Open Godot 4.6, create a new project called **SaveLoadGame** with C# support.
2. Go to **Project > Project Settings > Display > Window**:
   - **Viewport Width**: `1280`
   - **Viewport Height**: `720`
3. Go to **Project > Project Settings > Input Map** and add:
   - `move_left` -- **A** key
   - `move_right` -- **D** key
   - `move_up` -- **W** key
   - `move_down` -- **S** key

---

### Build the SaveManager Singleton

The `SaveManager` is a singleton (autoload) that handles all save/load operations. This keeps save logic centralized and accessible from any script.

Create `res://scripts/SaveManager.cs`:

```csharp
using Godot;
using System;
using System.IO;
using System.Text.Json;

public partial class SaveManager : Node
{
    public const int MaxSlots = 3;
    private const int CurrentSaveVersion = 1;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    // --- Path Helpers ---

    private string GetSaveDirectory()
    {
        return ProjectSettings.GlobalizePath("user://saves");
    }

    private string GetSavePath(int slot)
    {
        return Path.Combine(GetSaveDirectory(), $"save_slot{slot}.json");
    }

    // --- Save ---

    public bool SaveGame(int slot, GameSaveData data)
    {
        if (slot < 1 || slot > MaxSlots)
        {
            GD.PrintErr($"Invalid save slot: {slot}. Must be 1-{MaxSlots}.");
            return false;
        }

        try
        {
            // Ensure directory exists
            string dir = GetSaveDirectory();
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Stamp the save
            data.SaveDate = DateTime.Now.ToString("MMM dd, yyyy h:mm tt");
            data.SaveVersion = CurrentSaveVersion;

            // Serialize to JSON
            string json = JsonSerializer.Serialize(data, _jsonOptions);

            // Write to file
            string path = GetSavePath(slot);
            File.WriteAllText(path, json);

            GD.Print($"Game saved to slot {slot} at {path}");
            return true;
        }
        catch (Exception ex)
        {
            GD.PrintErr($"Failed to save game: {ex.Message}");
            return false;
        }
    }

    // --- Load ---

    public GameSaveData LoadGame(int slot)
    {
        if (slot < 1 || slot > MaxSlots)
        {
            GD.PrintErr($"Invalid save slot: {slot}. Must be 1-{MaxSlots}.");
            return null;
        }

        string path = GetSavePath(slot);

        if (!File.Exists(path))
        {
            GD.Print($"No save file found in slot {slot}.");
            return null;
        }

        try
        {
            string json = File.ReadAllText(path);
            GameSaveData data = JsonSerializer.Deserialize<GameSaveData>(json);

            if (data == null)
            {
                GD.PrintErr("Save file deserialized to null.");
                return null;
            }

            // Validate version
            if (data.SaveVersion != CurrentSaveVersion)
            {
                GD.PrintErr($"Save version mismatch: expected {CurrentSaveVersion}, got {data.SaveVersion}.");
                return null;
            }

            GD.Print($"Game loaded from slot {slot}.");
            return data;
        }
        catch (JsonException ex)
        {
            GD.PrintErr($"Corrupted save file in slot {slot}: {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            GD.PrintErr($"Failed to load game: {ex.Message}");
            return null;
        }
    }

    // --- Slot Info ---

    public bool SlotExists(int slot)
    {
        return File.Exists(GetSavePath(slot));
    }

    public string GetSlotInfo(int slot)
    {
        if (!SlotExists(slot))
        {
            return "Empty";
        }

        GameSaveData data = LoadGame(slot);
        if (data == null)
        {
            return "Corrupted";
        }

        return $"Score: {data.Score} | HP: {data.Health} | {data.SaveDate}";
    }

    // --- Delete ---

    public bool DeleteSave(int slot)
    {
        string path = GetSavePath(slot);

        if (!File.Exists(path))
        {
            return false;
        }

        try
        {
            File.Delete(path);
            GD.Print($"Save slot {slot} deleted.");
            return true;
        }
        catch (Exception ex)
        {
            GD.PrintErr($"Failed to delete save: {ex.Message}");
            return false;
        }
    }
}
```

#### Register as Autoload

In Godot, go to **Project > Project Settings > Autoload** and add:

- **Path**: `res://scripts/SaveManager.cs`
- **Name**: `SaveManager`

This makes the SaveManager available anywhere via:

```csharp
var saveManager = GetNode<SaveManager>("/root/SaveManager");
```

---

### Create the Player Scene

The player is a `CharacterBody2D` that moves with WASD.

Create `res://scenes/Player.tscn`:

Scene tree:
```
Player (CharacterBody2D) [groups: "Player", Layer: 1, Mask: 0]
  +-- CollisionShape2D (RectangleShape2D, 32x32)
  +-- Sprite (ColorRect, 32x32, blue)
```

Create `res://scripts/Player.cs`:

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200.0f;
    [Export] public int Health = 100;
    [Export] public int MaxHealth = 100;

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = direction * Speed;
        MoveAndSlide();

        // Clamp to screen bounds
        var viewport = GetViewportRect().Size;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 16, viewport.X - 16),
            Mathf.Clamp(Position.Y, 16, viewport.Y - 16)
        );
    }
}
```

---

### Create the Collectible Scene

Collectibles are `Area2D` nodes that the player picks up for points.

Create `res://scenes/Collectible.tscn` and `res://scripts/Collectible.cs`:

```csharp
using Godot;

public partial class Collectible : Area2D
{
    [Export] public string ItemId = "";
    [Export] public int PointValue = 50;

    [Signal]
    public delegate void CollectedEventHandler(string itemId, int points);

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("Player"))
        {
            EmitSignal(SignalName.Collected, ItemId, PointValue);
            QueueFree();
        }
    }
}
```

Each collectible has a unique `ItemId` (like `"coin_1"`, `"coin_2"`). When the game loads, we check the save data to see which IDs have already been collected and remove those items from the scene.

---

### Build the Main Scene

Create `res://scenes/Main.tscn`:

Scene tree:
```
Main (Node2D)
  +-- Background (ColorRect, full screen, dark gray)
  +-- Player (instance of Player.tscn, position 640, 360)
  +-- Items (Node2D)   -- container for collectible items
  |     +-- Coin1 through Coin8 (instances of Collectible.tscn)
  +-- AutoSaveTimer (Timer, wait_time 30.0, autostart false)
  +-- UI (CanvasLayer)
        +-- ScoreLabel (Label)
        +-- HealthLabel (Label)
        +-- SavePanel (VBoxContainer)   -- save/load buttons
```

Create `res://scripts/Main.cs`:

```csharp
using Godot;
using System.Collections.Generic;

public partial class Main : Node2D
{
    private Player _player;
    private Label _scoreLabel;
    private Label _healthLabel;
    private Timer _autoSaveTimer;
    private SaveManager _saveManager;

    private int _score = 0;
    private float _playTime = 0.0f;
    private List<string> _collectedIds = new();
    private int _currentSlot = 0; // 0 = no slot selected

    public override void _Ready()
    {
        _player = GetNode<Player>("Player");
        _scoreLabel = GetNode<Label>("UI/ScoreLabel");
        _healthLabel = GetNode<Label>("UI/HealthLabel");
        _autoSaveTimer = GetNode<Timer>("AutoSaveTimer");
        _saveManager = GetNode<SaveManager>("/root/SaveManager");

        // Connect auto-save timer
        _autoSaveTimer.Timeout += OnAutoSave;

        // Connect all collectibles
        var items = GetNode<Node2D>("Items");
        foreach (Node child in items.GetChildren())
        {
            if (child is Collectible collectible)
            {
                collectible.Collected += OnItemCollected;
            }
        }

        // Connect UI buttons
        ConnectButtons();

        UpdateUI();
    }

    public override void _Process(double delta)
    {
        _playTime += (float)delta;
    }

    private void ConnectButtons()
    {
        GetNode<Button>("UI/SavePanel/SaveSlot1").Pressed += () => SaveToSlot(1);
        GetNode<Button>("UI/SavePanel/SaveSlot2").Pressed += () => SaveToSlot(2);
        GetNode<Button>("UI/SavePanel/SaveSlot3").Pressed += () => SaveToSlot(3);
        GetNode<Button>("UI/SavePanel/LoadSlot1").Pressed += () => LoadFromSlot(1);
        GetNode<Button>("UI/SavePanel/LoadSlot2").Pressed += () => LoadFromSlot(2);
        GetNode<Button>("UI/SavePanel/LoadSlot3").Pressed += () => LoadFromSlot(3);
        GetNode<Button>("UI/SavePanel/NewGame").Pressed += OnNewGame;
    }

    // --- Item Collection ---

    private void OnItemCollected(string itemId, int points)
    {
        _score += points;
        _collectedIds.Add(itemId);
        GD.Print($"Collected {itemId} for {points} points! Score: {_score}");
        UpdateUI();
    }

    // --- Save ---

    private void SaveToSlot(int slot)
    {
        var data = new GameSaveData
        {
            PlayerX = _player.GlobalPosition.X,
            PlayerY = _player.GlobalPosition.Y,
            Health = _player.Health,
            Score = _score,
            CollectedItemIds = new List<string>(_collectedIds),
            PlayTime = _playTime
        };

        bool success = _saveManager.SaveGame(slot, data);
        if (success)
        {
            _currentSlot = slot;
            _scoreLabel.Text = $"Score: {_score} (Saved to Slot {slot})";
        }
    }

    // --- Load ---

    private void LoadFromSlot(int slot)
    {
        GameSaveData data = _saveManager.LoadGame(slot);
        if (data == null)
        {
            GD.Print($"Nothing to load in slot {slot}.");
            return;
        }

        // Restore player state
        _player.GlobalPosition = new Vector2(data.PlayerX, data.PlayerY);
        _player.Health = data.Health;
        _score = data.Score;
        _playTime = data.PlayTime;
        _collectedIds = new List<string>(data.CollectedItemIds);
        _currentSlot = slot;

        // Remove already-collected items from the scene
        RemoveCollectedItems();

        UpdateUI();
        GD.Print($"Loaded slot {slot}: Score={_score}, HP={_player.Health}");
    }

    private void RemoveCollectedItems()
    {
        var items = GetNode<Node2D>("Items");
        foreach (Node child in items.GetChildren())
        {
            if (child is Collectible collectible)
            {
                if (_collectedIds.Contains(collectible.ItemId))
                {
                    collectible.QueueFree();
                }
            }
        }
    }

    // --- New Game ---

    private void OnNewGame()
    {
        _currentSlot = 0;
        GetTree().ReloadCurrentScene();
    }

    // --- Auto-Save ---

    private void OnAutoSave()
    {
        if (_currentSlot > 0)
        {
            GD.Print("Auto-saving...");
            SaveToSlot(_currentSlot);
        }
    }

    // --- UI ---

    private void UpdateUI()
    {
        _scoreLabel.Text = $"Score: {_score}";
        _healthLabel.Text = $"HP: {_player.Health}";
    }
}
```

---

### Understanding the Save Flow

#### Save Flow

1. Player presses "Save Slot 1" button.
2. `Main.SaveToSlot(1)` gathers current game state into a `GameSaveData` object.
3. `SaveManager.SaveGame(1, data)` is called.
4. SaveManager serializes the data to JSON using `System.Text.Json`.
5. SaveManager writes the JSON string to `user://saves/save_slot1.json`.
6. The UI updates to confirm the save.

#### Load Flow

1. Player presses "Load Slot 1" button.
2. `Main.LoadFromSlot(1)` calls `SaveManager.LoadGame(1)`.
3. SaveManager reads the JSON file from disk.
4. SaveManager deserializes the JSON back into a `GameSaveData` object.
5. SaveManager validates the save version.
6. Main restores the player position, health, score, and play time.
7. Main removes any collectibles that were already collected.
8. The UI updates to reflect the loaded state.

#### Auto-Save Flow

1. When the player first manually saves to any slot, `_currentSlot` is set.
2. The `AutoSaveTimer` fires every 30 seconds.
3. If `_currentSlot > 0`, the game automatically saves to that slot.

---

### Auto-Save System

The auto-save system uses Godot's `Timer` node. It only activates after the player manually saves to a slot:

```csharp
// In Main._Ready():
_autoSaveTimer = GetNode<Timer>("AutoSaveTimer");
_autoSaveTimer.WaitTime = 30.0f; // Save every 30 seconds
_autoSaveTimer.Timeout += OnAutoSave;
// Timer does not start until player saves manually

// In SaveToSlot():
if (success)
{
    _currentSlot = slot;
    if (_autoSaveTimer.IsStopped())
    {
        _autoSaveTimer.Start();
    }
}
```

Design decisions:

- Auto-save only runs after a manual save, so the player controls which slot is used.
- 30 seconds is frequent enough to avoid major progress loss but infrequent enough to avoid lag.
- The save operation is fast because JSON files are small (usually under 1 KB).

---

### Multiple Save Slots UI

The save/load UI shows 3 slots with their current status:

```
[Slot 1: Score: 500 | HP: 80 | Jan 15, 2025 3:30 PM]  [Save] [Load]
[Slot 2: Empty]                                         [Save] [Load]
[Slot 3: Score: 200 | HP: 100 | Jan 14, 2025 7:00 PM]  [Save] [Load]
[New Game]
```

The slot info is retrieved using `SaveManager.GetSlotInfo(slot)`, which reads and parses the save file to extract the summary.

---

### Backup Strategy

For extra safety, you can create a backup before overwriting:

```csharp
public bool SaveGameWithBackup(int slot, GameSaveData data)
{
    string path = GetSavePath(slot);
    string backupPath = path + ".backup";

    try
    {
        // Create backup of existing save
        if (File.Exists(path))
        {
            File.Copy(path, backupPath, overwrite: true);
        }

        // Write new save
        string json = JsonSerializer.Serialize(data, _jsonOptions);
        File.WriteAllText(path, json);

        // Remove backup on success
        if (File.Exists(backupPath))
        {
            File.Delete(backupPath);
        }

        return true;
    }
    catch (Exception ex)
    {
        GD.PrintErr($"Save failed: {ex.Message}");

        // Restore backup if save failed
        if (File.Exists(backupPath))
        {
            File.Copy(backupPath, path, overwrite: true);
            File.Delete(backupPath);
        }

        return false;
    }
}
```

---

### Testing Your Save System

Here is a testing checklist:

1. **Fresh start**: Launch the game. All 3 slots should show "Empty."
2. **Save**: Move the player, collect some items, save to Slot 1. Verify the file exists in the `user://saves/` directory.
3. **Load**: Move the player to a different location. Load Slot 1. Verify the player snaps back to the saved position.
4. **Items persist**: After loading, collected items should not reappear.
5. **Multiple slots**: Save to Slot 2 with different progress. Load Slot 1, then Slot 2 -- each should restore its own state.
6. **New Game**: Press New Game. Everything should reset.
7. **Corrupt file**: Manually edit the JSON file to make it invalid. Loading should fail gracefully with an error message, not crash.
8. **Auto-save**: Save to a slot, wait 30 seconds, move the player. Check that the save file updates automatically.

## Summary
- The SaveManager singleton centralizes all save/load logic and is accessible from any script via autoload.
- Multiple save slots use numbered file paths (`save_slot1.json`, `save_slot2.json`, etc.).
- Auto-save uses a Timer node that triggers periodic saves to the currently active slot.
- The save flow gathers game state into a data object, serializes to JSON, and writes to disk.
- The load flow reads JSON from disk, deserializes, validates, and restores all game state.
- Always validate save files for existence, JSON integrity, and version compatibility.

## Next Steps
In Module 13, you will learn about pathfinding and navigation, including Godot's built-in NavigationAgent2D, the A* algorithm, and steering behaviors for intelligent enemy movement.
