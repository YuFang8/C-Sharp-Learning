using Godot;

public partial class Game : Node2D
{
    [Export]
    public PackedScene ObstacleScene;

    [Export]
    public PackedScene PlayerScene;

    private Player _player;
    private Label _scoreLabel;
    private float _score = 0;
    private float _spawnTimer = 0;
    private float _spawnInterval = 1.2f;
    private float _minSpawnInterval = 0.3f;
    private float _difficultyTimer = 0;
    private float _difficultyInterval = 10.0f; // Speed up every 10 seconds
    private float _obstacleSpeed = 200.0f;
    private float _maxObstacleSpeed = 600.0f;
    private bool _gameOver = false;
    private RandomNumberGenerator _rng = new();

    public override void _Ready()
    {
        _rng.Randomize();

        _scoreLabel = GetNode<Label>("HUD/ScoreLabel");

        // Spawn player
        if (PlayerScene != null)
        {
            _player = PlayerScene.Instantiate<Player>();
            _player.Position = new Vector2(640, 650);
            AddChild(_player);
            _player.PlayerDied += OnPlayerDied;
        }

        UpdateScoreDisplay();
    }

    public override void _Process(double delta)
    {
        if (_gameOver) return;

        // Update score
        _score += (float)delta * 10;
        UpdateScoreDisplay();

        // Spawn obstacles
        _spawnTimer -= (float)delta;
        if (_spawnTimer <= 0)
        {
            SpawnObstacle();
            _spawnTimer = _spawnInterval;
        }

        // Increase difficulty over time
        _difficultyTimer += (float)delta;
        if (_difficultyTimer >= _difficultyInterval)
        {
            _difficultyTimer = 0;
            IncreaseDifficulty();
        }
    }

    private void SpawnObstacle()
    {
        if (ObstacleScene == null) return;

        var obstacle = ObstacleScene.Instantiate<Obstacle>();
        float xPos = _rng.RandfRange(40, 1240);
        obstacle.Position = new Vector2(xPos, -40);
        obstacle.FallSpeed = _obstacleSpeed + _rng.RandfRange(-50, 50);

        // Randomize size for variety
        float sizeMultiplier = _rng.RandfRange(0.8f, 1.5f);
        obstacle.Scale = Vector2.One * sizeMultiplier;

        // Randomize color
        obstacle.SetColor(GetRandomObstacleColor());

        AddChild(obstacle);
    }

    private Color GetRandomObstacleColor()
    {
        Color[] colors = new Color[]
        {
            new Color(1.0f, 0.3f, 0.3f, 1.0f), // Red
            new Color(1.0f, 0.6f, 0.2f, 1.0f), // Orange
            new Color(0.8f, 0.2f, 0.8f, 1.0f), // Purple
            new Color(0.9f, 0.9f, 0.2f, 1.0f), // Yellow
        };
        return colors[_rng.RandiRange(0, colors.Length - 1)];
    }

    private void IncreaseDifficulty()
    {
        // Spawn faster
        _spawnInterval = Mathf.Max(_minSpawnInterval, _spawnInterval - 0.1f);

        // Fall faster
        _obstacleSpeed = Mathf.Min(_maxObstacleSpeed, _obstacleSpeed + 25.0f);
    }

    private void UpdateScoreDisplay()
    {
        if (_scoreLabel != null)
        {
            _scoreLabel.Text = "Score: " + (int)_score;
        }
    }

    private void OnPlayerDied()
    {
        _gameOver = true;

        // Save score and transition to game over screen
        GameData.LastScore = (int)_score;

        // Load high score
        int highScore = LoadHighScore();
        if ((int)_score > highScore)
        {
            SaveHighScore((int)_score);
            GameData.IsNewHighScore = true;
        }
        else
        {
            GameData.IsNewHighScore = false;
        }
        GameData.HighScore = Mathf.Max(highScore, (int)_score);

        // Brief delay before switching to game over screen
        GetTree().CreateTimer(0.5).Timeout += () =>
        {
            GetTree().ChangeSceneToFile("res://scenes/GameOver.tscn");
        };
    }

    private int LoadHighScore()
    {
        var config = new ConfigFile();
        Error error = config.Load("user://highscore.cfg");
        if (error != Error.Ok)
            return 0;
        return (int)config.GetValue("score", "high_score", 0);
    }

    private void SaveHighScore(int score)
    {
        var config = new ConfigFile();
        config.SetValue("score", "high_score", score);
        config.Save("user://highscore.cfg");
    }
}

// Static class to pass data between scenes
public static class GameData
{
    public static int LastScore { get; set; }
    public static int HighScore { get; set; }
    public static bool IsNewHighScore { get; set; }
}
