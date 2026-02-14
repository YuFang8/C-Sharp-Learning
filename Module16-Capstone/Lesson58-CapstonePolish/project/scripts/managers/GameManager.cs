using Godot;

public partial class GameManager : Node
{
    [Signal]
    public delegate void FloorChangedEventHandler(int floor);

    [Signal]
    public delegate void GameOverEventHandler(int finalFloor, int goldCollected, int enemiesKilled);

    public int CurrentFloor { get; set; } = 1;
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

    public float GetDifficultyMultiplier()
    {
        return 1.0f + (CurrentFloor - 1) * 0.15f;
    }

    public bool IsBossFloor()
    {
        return CurrentFloor % 5 == 0;
    }
}
