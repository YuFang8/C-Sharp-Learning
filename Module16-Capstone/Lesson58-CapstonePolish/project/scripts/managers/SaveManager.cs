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
            GD.Print("Game saved at floor " + data.Floor);
        }
        else
        {
            GD.PrintErr("Failed to save game.");
        }
    }

    public SaveData LoadGame()
    {
        if (!FileAccess.FileExists(SavePath))
        {
            GD.Print("No save file found.");
            return null;
        }

        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Read);
        if (file == null)
        {
            GD.PrintErr("Failed to open save file.");
            return null;
        }

        string json = file.GetAsText();

        try
        {
            var data = JsonSerializer.Deserialize<SaveData>(json);
            GD.Print("Game loaded from floor " + data.Floor);
            return data;
        }
        catch (JsonException ex)
        {
            GD.PrintErr("Failed to parse save file: " + ex.Message);
            return null;
        }
    }

    public bool HasSaveFile()
    {
        return FileAccess.FileExists(SavePath);
    }

    public void DeleteSave()
    {
        if (FileAccess.FileExists(SavePath))
        {
            DirAccess.RemoveAbsolute(SavePath);
            GD.Print("Save file deleted.");
        }
    }
}
