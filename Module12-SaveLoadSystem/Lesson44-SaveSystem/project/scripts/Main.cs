using Godot;
using System.Collections.Generic;

public partial class Main : Node2D
{
    private Player _player;
    private Label _scoreLabel;
    private Label _healthLabel;
    private Timer _autoSaveTimer;
    private SaveManager _saveManager;

    private int _score = 0;
    private float _playTime = 0.0f;
    private List<string> _collectedIds = new();
    private int _currentSlot = 0; // 0 = no slot selected

    public override void _Ready()
    {
        _player = GetNode<Player>("Player");
        _scoreLabel = GetNode<Label>("UI/ScoreLabel");
        _healthLabel = GetNode<Label>("UI/HealthLabel");
        _autoSaveTimer = GetNode<Timer>("AutoSaveTimer");
        _saveManager = GetNode<SaveManager>("/root/SaveManager");

        // Connect auto-save timer
        _autoSaveTimer.Timeout += OnAutoSave;

        // Connect all collectibles
        var items = GetNode<Node2D>("Items");
        foreach (Node child in items.GetChildren())
        {
            if (child is Collectible collectible)
            {
                collectible.Collected += OnItemCollected;
            }
        }

        // Connect UI buttons
        ConnectButtons();

        // Update slot labels with current save info
        UpdateSlotLabels();
        UpdateUI();
    }

    public override void _Process(double delta)
    {
        _playTime += (float)delta;
    }

    // --- Button Connections ---

    private void ConnectButtons()
    {
        GetNode<Button>("UI/SavePanel/Slot1Row/SaveSlot1").Pressed += () => SaveToSlot(1);
        GetNode<Button>("UI/SavePanel/Slot1Row/LoadSlot1").Pressed += () => LoadFromSlot(1);
        GetNode<Button>("UI/SavePanel/Slot2Row/SaveSlot2").Pressed += () => SaveToSlot(2);
        GetNode<Button>("UI/SavePanel/Slot2Row/LoadSlot2").Pressed += () => LoadFromSlot(2);
        GetNode<Button>("UI/SavePanel/Slot3Row/SaveSlot3").Pressed += () => SaveToSlot(3);
        GetNode<Button>("UI/SavePanel/Slot3Row/LoadSlot3").Pressed += () => LoadFromSlot(3);
        GetNode<Button>("UI/SavePanel/NewGame").Pressed += OnNewGame;
    }

    // --- Item Collection ---

    private void OnItemCollected(string itemId, int points)
    {
        _score += points;
        _collectedIds.Add(itemId);
        GD.Print($"Collected {itemId} for {points} points! Score: {_score}");
        UpdateUI();
    }

    // --- Save ---

    private void SaveToSlot(int slot)
    {
        var data = new GameSaveData
        {
            PlayerX = _player.GlobalPosition.X,
            PlayerY = _player.GlobalPosition.Y,
            Health = _player.Health,
            MaxHealth = _player.MaxHealth,
            Score = _score,
            CollectedItemIds = new List<string>(_collectedIds),
            PlayTime = _playTime
        };

        bool success = _saveManager.SaveGame(slot, data);
        if (success)
        {
            _currentSlot = slot;

            // Start auto-save if not already running
            if (_autoSaveTimer.IsStopped())
            {
                _autoSaveTimer.Start();
            }

            UpdateSlotLabels();
            _scoreLabel.Text = $"Score: {_score} (Saved to Slot {slot})";
        }
    }

    // --- Load ---

    private void LoadFromSlot(int slot)
    {
        GameSaveData data = _saveManager.LoadGame(slot);
        if (data == null)
        {
            GD.Print($"Nothing to load in slot {slot}.");
            return;
        }

        // Restore player state
        _player.GlobalPosition = new Vector2(data.PlayerX, data.PlayerY);
        _player.Health = data.Health;
        _player.MaxHealth = data.MaxHealth;
        _score = data.Score;
        _playTime = data.PlayTime;
        _collectedIds = new List<string>(data.CollectedItemIds);
        _currentSlot = slot;

        // Remove already-collected items from the scene
        RemoveCollectedItems();

        // Start auto-save if not already running
        if (_autoSaveTimer.IsStopped())
        {
            _autoSaveTimer.Start();
        }

        UpdateUI();
        GD.Print($"Loaded slot {slot}: Score={_score}, HP={_player.Health}");
    }

    private void RemoveCollectedItems()
    {
        var items = GetNode<Node2D>("Items");
        foreach (Node child in items.GetChildren())
        {
            if (child is Collectible collectible)
            {
                if (_collectedIds.Contains(collectible.ItemId))
                {
                    collectible.QueueFree();
                }
            }
        }
    }

    // --- New Game ---

    private void OnNewGame()
    {
        _currentSlot = 0;
        GetTree().ReloadCurrentScene();
    }

    // --- Auto-Save ---

    private void OnAutoSave()
    {
        if (_currentSlot > 0)
        {
            GD.Print("Auto-saving...");
            SaveToSlot(_currentSlot);
        }
    }

    // --- UI ---

    private void UpdateUI()
    {
        _scoreLabel.Text = $"Score: {_score}";
        _healthLabel.Text = $"HP: {_player.Health}/{_player.MaxHealth}";
    }

    private void UpdateSlotLabels()
    {
        for (int i = 1; i <= SaveManager.MaxSlots; i++)
        {
            string info = _saveManager.GetSlotInfo(i);
            string nodePath = $"UI/SavePanel/Slot{i}Row/SlotLabel{i}";
            var label = GetNodeOrNull<Label>(nodePath);
            if (label != null)
            {
                label.Text = $"Slot {i}: {info}";
            }
        }
    }
}
