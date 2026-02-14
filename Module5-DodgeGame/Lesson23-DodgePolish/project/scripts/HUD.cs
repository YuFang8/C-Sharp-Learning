using Godot;

public partial class HUD : CanvasLayer
{
    [Signal]
    public delegate void StartGameEventHandler();

    private Label _scoreLabel;
    private Label _messageLabel;
    private Button _startButton;
    private Timer _messageTimer;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("ScoreLabel");
        _messageLabel = GetNode<Label>("MessageLabel");
        _startButton = GetNode<Button>("StartButton");
        _messageTimer = GetNode<Timer>("MessageTimer");
        _startButton.Pressed += OnStartButtonPressed;
        _messageTimer.Timeout += OnMessageTimerTimeout;
    }

    public void UpdateScore(int score)
    {
        _scoreLabel.Text = score.ToString();
    }

    public void ShowMessage(string text)
    {
        _messageLabel.Text = text;
        _messageLabel.Show();
        _messageTimer.Start();
    }

    public void ShowGameOver()
    {
        ShowMessage("Game Over");
        GetTree().CreateTimer(2.0).Timeout += () => _startButton.Show();
    }

    private void OnStartButtonPressed()
    {
        _startButton.Hide();
        EmitSignal(SignalName.StartGame);
    }

    private void OnMessageTimerTimeout()
    {
        _messageLabel.Hide();
    }
}
