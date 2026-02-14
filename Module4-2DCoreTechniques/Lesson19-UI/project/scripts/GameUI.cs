using Godot;

/// <summary>
/// UI manager with health bar, score label, and pause menu.
/// Press Escape to toggle the pause menu.
/// The health bar updates when the player takes damage (press X).
/// </summary>
public partial class GameUI : CanvasLayer
{
    private ProgressBar _healthBar;
    private Label _scoreLabel;
    private Control _pausePanel;
    private int _score = 0;

    public override void _Ready()
    {
        // This node must process even when game is paused
        ProcessMode = ProcessModeEnum.Always;

        // HUD elements
        _healthBar = GetNode<ProgressBar>("HUD/HealthBar");
        _scoreLabel = GetNode<Label>("HUD/ScoreLabel");

        _healthBar.MinValue = 0;
        _healthBar.MaxValue = 100;
        _healthBar.Value = 100;
        _scoreLabel.Text = "Score: 0";

        // Pause panel
        _pausePanel = GetNode<Control>("PausePanel");
        _pausePanel.Visible = false;

        // Connect pause menu buttons
        var resumeButton = GetNode<Button>("PausePanel/VBoxContainer/ResumeButton");
        var quitButton = GetNode<Button>("PausePanel/VBoxContainer/QuitButton");
        resumeButton.Pressed += OnResumePressed;
        quitButton.Pressed += OnQuitPressed;

        // Connect to player signals
        var player = GetTree().GetFirstNodeInGroup("player");
        if (player != null)
        {
            player.Connect("HealthChanged", new Callable(this, nameof(OnHealthChanged)));
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("pause"))
        {
            TogglePause();
        }
    }

    private void TogglePause()
    {
        bool isPaused = !GetTree().Paused;
        GetTree().Paused = isPaused;
        _pausePanel.Visible = isPaused;
    }

    private void OnResumePressed()
    {
        TogglePause();
    }

    private void OnQuitPressed()
    {
        GetTree().Paused = false;
        GetTree().Quit();
    }

    private void OnHealthChanged(int newHealth)
    {
        _healthBar.Value = newHealth;
    }

    public void AddScore(int amount)
    {
        _score += amount;
        _scoreLabel.Text = $"Score: {_score}";
    }
}
