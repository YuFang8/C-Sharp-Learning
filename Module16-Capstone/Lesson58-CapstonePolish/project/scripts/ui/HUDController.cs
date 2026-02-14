using Godot;

public partial class HUDController : CanvasLayer
{
    private Label _hpLabel;
    private ProgressBar _hpBar;
    private Label _floorLabel;
    private Label _goldLabel;
    private Label _keysLabel;

    private GameManager _gameManager;

    public override void _Ready()
    {
        _hpLabel = GetNode<Label>("TopBar/HPLabel");
        _hpBar = GetNode<ProgressBar>("TopBar/HPBar");
        _floorLabel = GetNode<Label>("TopBar/FloorLabel");
        _goldLabel = GetNode<Label>("TopBar/GoldLabel");
        _keysLabel = GetNode<Label>("TopBar/KeysLabel");

        _gameManager = GetNode<GameManager>("/root/GameManager");
        _floorLabel.Text = "Floor: " + _gameManager.CurrentFloor;
    }

    public void UpdateHP(int current, int max)
    {
        _hpLabel.Text = "HP: " + current + "/" + max;
        _hpBar.MaxValue = max;
        _hpBar.Value = current;

        float percentage = (float)current / max;
        if (percentage > 0.5f)
            _hpBar.Modulate = new Color(0.2f, 0.8f, 0.2f);
        else if (percentage > 0.25f)
            _hpBar.Modulate = new Color(0.9f, 0.9f, 0.2f);
        else
            _hpBar.Modulate = new Color(0.9f, 0.2f, 0.2f);
    }

    public void UpdateGold(int gold)
    {
        _goldLabel.Text = "Gold: " + gold;
    }

    public void UpdateKeys(int keys)
    {
        _keysLabel.Text = "Keys: " + keys;
    }

    public void UpdateFloor(int floor)
    {
        _floorLabel.Text = "Floor: " + floor;
    }
}
