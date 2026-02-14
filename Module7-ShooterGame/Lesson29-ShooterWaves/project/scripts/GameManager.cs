using Godot;

public partial class GameManager : Node2D
{
    [Export] public PackedScene EnemyScene { get; set; }
    [Export] public float SpawnInterval = 2.0f;
    [Export] public float MinSpawnInterval = 0.5f;
    [Export] public float SpawnSpeedUp = 0.05f;

    private int _score = 0;
    private int _wave = 1;
    private int _enemiesPerWave = 3;
    private int _enemiesSpawned = 0;
    private int _enemiesAlive = 0;
    private Timer _spawnTimer;
    private Label _scoreLabel;
    private Label _waveLabel;
    private Label _healthLabel;
    private Node2D _player;
    private bool _gameOver = false;

    public override void _Ready()
    {
        // UI
        _scoreLabel = GetNode<Label>("UI/ScoreLabel");
        _waveLabel = GetNode<Label>("UI/WaveLabel");
        _healthLabel = GetNode<Label>("UI/HealthLabel");

        // Spawn timer
        _spawnTimer = GetNode<Timer>("SpawnTimer");
        _spawnTimer.WaitTime = SpawnInterval;
        _spawnTimer.Timeout += OnSpawnTimerTimeout;

        // Player reference
        _player = GetNode<Node2D>("Player");

        UpdateUI();
        StartWave();
    }

    public override void _Process(double delta)
    {
        if (_gameOver) return;

        // Check if player is gone
        if (_player == null || !IsInstanceValid(_player))
        {
            GameOver();
        }
    }

    private void StartWave()
    {
        _enemiesSpawned = 0;
        _enemiesPerWave = 3 + (_wave - 1) * 2;

        GD.Print($"--- Wave {_wave}: {_enemiesPerWave} enemies ---");
        _waveLabel.Text = $"Wave: {_wave}";

        _spawnTimer.WaitTime = Mathf.Max(MinSpawnInterval, SpawnInterval - _wave * SpawnSpeedUp);
        _spawnTimer.Start();
    }

    private void OnSpawnTimerTimeout()
    {
        if (_enemiesSpawned >= _enemiesPerWave)
        {
            _spawnTimer.Stop();
            return;
        }

        SpawnEnemy();
        _enemiesSpawned++;
    }

    private void SpawnEnemy()
    {
        if (EnemyScene == null) return;

        var enemy = EnemyScene.Instantiate<CharacterBody2D>();

        // Spawn at random edge of screen
        var viewport = GetViewportRect().Size;
        int side = (int)(GD.Randi() % 4);
        Vector2 spawnPos = side switch
        {
            0 => new Vector2((float)GD.RandRange(0, viewport.X), -40),           // top
            1 => new Vector2((float)GD.RandRange(0, viewport.X), viewport.Y + 40), // bottom
            2 => new Vector2(-40, (float)GD.RandRange(0, viewport.Y)),            // left
            _ => new Vector2(viewport.X + 40, (float)GD.RandRange(0, viewport.Y)) // right
        };

        enemy.Position = spawnPos;
        enemy.Connect("Died", new Callable(this, nameof(OnEnemyDied)));
        AddChild(enemy);
        _enemiesAlive++;
    }

    private void OnEnemyDied(int scoreValue)
    {
        _score += scoreValue;
        _enemiesAlive--;
        UpdateUI();

        // All enemies in wave defeated?
        if (_enemiesAlive <= 0 && _enemiesSpawned >= _enemiesPerWave)
        {
            _wave++;
            GetTree().CreateTimer(1.5).Timeout += StartWave;
        }
    }

    private void UpdateUI()
    {
        _scoreLabel.Text = $"Score: {_score}";
    }

    private void GameOver()
    {
        _gameOver = true;
        _spawnTimer.Stop();
        GD.Print($"Game Over! Final Score: {_score}");

        _waveLabel.Text = $"GAME OVER - Score: {_score}";
    }
}
