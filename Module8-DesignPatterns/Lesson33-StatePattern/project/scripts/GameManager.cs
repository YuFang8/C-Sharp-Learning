using Godot;
using System;

public partial class GameManager : Node
{
    // Singleton access
    public static GameManager Instance { get; private set; }

    // Game state
    public int Score { get; private set; } = 0;
    public int Wave { get; private set; } = 1;
    public bool IsGameOver { get; private set; } = false;

    // Observer pattern: C# events
    public event Action<int> ScoreChanged;
    public event Action<int> WaveChanged;
    public event Action GameOverTriggered;

    public override void _Ready()
    {
        Instance = this;
    }

    public void AddScore(int points)
    {
        if (IsGameOver) return;

        Score += points;
        ScoreChanged?.Invoke(Score);
        GD.Print($"Score: {Score} (+{points})");
    }

    public void AdvanceWave()
    {
        Wave++;
        WaveChanged?.Invoke(Wave);
        GD.Print($"Wave {Wave} started!");
    }

    public void TriggerGameOver()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        GameOverTriggered?.Invoke();
        GD.Print($"Game Over! Final Score: {Score}");
    }

    public void ResetGame()
    {
        Score = 0;
        Wave = 1;
        IsGameOver = false;
        ScoreChanged?.Invoke(Score);
        WaveChanged?.Invoke(Wave);
    }
}
