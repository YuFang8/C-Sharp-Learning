using Godot;

public partial class TitleScreen : Control
{
    private Button _newGameButton;
    private Button _continueButton;
    private Button _quitButton;

    public override void _Ready()
    {
        _newGameButton = GetNode<Button>("VBoxContainer/NewGameButton");
        _continueButton = GetNode<Button>("VBoxContainer/ContinueButton");
        _quitButton = GetNode<Button>("VBoxContainer/QuitButton");

        _newGameButton.Pressed += OnNewGamePressed;
        _continueButton.Pressed += OnContinuePressed;
        _quitButton.Pressed += OnQuitPressed;

        var saveManager = GetNode<SaveManager>("/root/SaveManager");
        _continueButton.Visible = saveManager.HasSaveFile();
    }

    private void OnNewGamePressed()
    {
        var saveManager = GetNode<SaveManager>("/root/SaveManager");
        saveManager.DeleteSave();

        var gameManager = GetNode<GameManager>("/root/GameManager");
        gameManager.StartNewGame();
    }

    private void OnContinuePressed()
    {
        var saveManager = GetNode<SaveManager>("/root/SaveManager");
        var saveData = saveManager.LoadGame();

        if (saveData != null)
        {
            var gameManager = GetNode<GameManager>("/root/GameManager");
            gameManager.CurrentFloor = saveData.Floor;
            gameManager.EnemiesKilled = saveData.EnemiesKilled;
            gameManager.StartNewGame();
        }
    }

    private void OnQuitPressed()
    {
        GetTree().Quit();
    }
}
