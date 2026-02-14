using Godot;

public partial class DeathScreen : Control
{
    private Label _titleLabel;
    private Label _floorLabel;
    private Label _killsLabel;
    private Label _goldLabel;
    private Button _newGameButton;
    private Button _quitButton;

    public override void _Ready()
    {
        _titleLabel = GetNode<Label>("VBoxContainer/TitleLabel");
        _floorLabel = GetNode<Label>("VBoxContainer/FloorLabel");
        _killsLabel = GetNode<Label>("VBoxContainer/KillsLabel");
        _goldLabel = GetNode<Label>("VBoxContainer/GoldLabel");
        _newGameButton = GetNode<Button>("VBoxContainer/NewGameButton");
        _quitButton = GetNode<Button>("VBoxContainer/QuitButton");

        _newGameButton.Pressed += OnNewGamePressed;
        _quitButton.Pressed += OnQuitPressed;

        var gameManager = GetNode<GameManager>("/root/GameManager");
        _titleLabel.Text = "YOU HAVE FALLEN";
        _floorLabel.Text = "Reached Floor: " + gameManager.CurrentFloor;
        _killsLabel.Text = "Enemies Defeated: " + gameManager.EnemiesKilled;
        _goldLabel.Text = "Gold Collected: " + gameManager.GoldCollected;

        var saveManager = GetNode<SaveManager>("/root/SaveManager");
        saveManager.DeleteSave();
    }

    private void OnNewGamePressed()
    {
        var gameManager = GetNode<GameManager>("/root/GameManager");
        gameManager.StartNewGame();
    }

    private void OnQuitPressed()
    {
        var gameManager = GetNode<GameManager>("/root/GameManager");
        gameManager.ReturnToTitle();
    }
}
