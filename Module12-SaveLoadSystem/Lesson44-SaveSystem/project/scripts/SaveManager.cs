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
