using System.Collections.Generic;

public class GameSaveData
{
    public float PlayerX { get; set; }
    public float PlayerY { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; } = 100;
    public int Score { get; set; }
    public List<string> CollectedItemIds { get; set; } = new();
    public string SaveDate { get; set; } = "";
    public float PlayTime { get; set; }
    public int SaveVersion { get; set; } = 1;
}
