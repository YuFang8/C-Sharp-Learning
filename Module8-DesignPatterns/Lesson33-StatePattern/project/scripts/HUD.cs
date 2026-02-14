using Godot;

public partial class HUD : CanvasLayer
{
    private Label _scoreLabel;
    private Label _waveLabel;
    private Label _healthLabel;
    private Label _gameOverLabel;
    private Label _undoLabel;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("ScoreLabel");
        _waveLabel = GetNode<Label>("WaveLabel");
        _healthLabel = GetNode<Label>("HealthLabel");
        _gameOverLabel = GetNode<Label>("GameOverLabel");
        _undoLabel = GetNode<Label>("UndoLabel");

        _gameOverLabel.Visible = false;
        _undoLabel.Visible = false;

        // Observer pattern: subscribe to GameManager events
        GameManager.Instance.ScoreChanged += OnScoreChanged;
        GameManager.Instance.WaveChanged += OnWaveChanged;
        GameManager.Instance.GameOverTriggered += OnGameOver;
    }

    private void OnScoreChanged(int newScore)
    {
        _scoreLabel.Text = $"Score: {newScore}";
    }

    private void OnWaveChanged(int newWave)
    {
        _waveLabel.Text = $"Wave: {newWave}";
    }

    public void UpdateHealth(int current, int max)
    {
        _healthLabel.Text = $"HP: {current}/{max}";
    }

    private void OnGameOver()
    {
        _gameOverLabel.Text = $"GAME OVER -- Score: {GameManager.Instance.Score}";
        _gameOverLabel.Visible = true;
    }

    public void ShowUndoMessage(string message)
    {
        _undoLabel.Text = message;
        _undoLabel.Visible = true;

        // Hide after 2 seconds using a Tween
        var tween = CreateTween();
        tween.TweenInterval(2.0);
        tween.TweenCallback(Callable.From(() => _undoLabel.Visible = false));
    }
}
