using Godot;

public partial class GameOver : Control
{
    private Label _scoreLabel;
    private Label _highScoreLabel;
    private Label _newHighScoreLabel;
    private Button _retryButton;
    private Button _quitButton;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("VBoxContainer/ScoreLabel");
        _highScoreLabel = GetNode<Label>("VBoxContainer/HighScoreLabel");
        _newHighScoreLabel = GetNode<Label>("VBoxContainer/NewHighScoreLabel");
        _retryButton = GetNode<Button>("VBoxContainer/RetryButton");
        _quitButton = GetNode<Button>("VBoxContainer/QuitButton");

        _retryButton.Pressed += OnRetryPressed;
        _quitButton.Pressed += OnQuitPressed;

        _scoreLabel.Text = "Score: " + GameData.LastScore;
        _highScoreLabel.Text = "High Score: " + GameData.HighScore;

        _newHighScoreLabel.Visible = GameData.IsNewHighScore;
        if (GameData.IsNewHighScore)
        {
            _newHighScoreLabel.Text = "NEW HIGH SCORE!";
        }
    }

    private void OnRetryPressed()
    {
        GetTree().ChangeSceneToFile("res://scenes/Game.tscn");
    }

    private void OnQuitPressed()
    {
        GetTree().ChangeSceneToFile("res://scenes/TitleScreen.tscn");
    }
}
