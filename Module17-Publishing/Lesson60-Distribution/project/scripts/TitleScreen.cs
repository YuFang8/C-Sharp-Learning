using Godot;

public partial class TitleScreen : Control
{
    private Button _playButton;
    private Button _quitButton;

    public override void _Ready()
    {
        _playButton = GetNode<Button>("VBoxContainer/PlayButton");
        _quitButton = GetNode<Button>("VBoxContainer/QuitButton");

        _playButton.Pressed += OnPlayPressed;
        _quitButton.Pressed += OnQuitPressed;

        // Set up version label
        var versionLabel = GetNode<Label>("VersionLabel");
        versionLabel.Text = "v1.0.0";
    }

    private void OnPlayPressed()
    {
        GetTree().ChangeSceneToFile("res://scenes/Game.tscn");
    }

    private void OnQuitPressed()
    {
        GetTree().Quit();
    }
}
