using Godot;

public partial class Main : Node
{
    [Export]
    public PackedScene EnemyScene { get; set; }

    private int _score;

    public override void _Ready()
    {
        // Connect timer signals
        GetNode<Timer>("ScoreTimer").Timeout += OnScoreTimerTimeout;
        GetNode<Timer>("StartTimer").Timeout += OnStartTimerTimeout;
        GetNode<Timer>("EnemyTimer").Timeout += OnEnemyTimerTimeout;

        // Connect player hit signal
        GetNode<Player>("Player").Hit += GameOver;

        // Connect HUD start signal
        GetNode<HUD>("HUD").StartGame += NewGame;
    }

    public void GameOver()
    {
        GetNode<Timer>("ScoreTimer").Stop();
        GetNode<Timer>("EnemyTimer").Stop();
        GetNode<HUD>("HUD").ShowGameOver();
    }

    public void NewGame()
    {
        // Remove any remaining enemies
        GetTree().CallGroup("enemies", Node.MethodName.QueueFree);

        _score = 0;
        var player = GetNode<Player>("Player");
        var startPosition = GetNode<Marker2D>("StartPosition");
        player.Start(startPosition.Position);
        GetNode<Timer>("StartTimer").Start();
        GetNode<HUD>("HUD").UpdateScore(_score);
        GetNode<HUD>("HUD").ShowMessage("Get Ready!");
    }

    private void OnScoreTimerTimeout()
    {
        _score++;
        GetNode<HUD>("HUD").UpdateScore(_score);
    }

    private void OnStartTimerTimeout()
    {
        GetNode<Timer>("EnemyTimer").Start();
        GetNode<Timer>("ScoreTimer").Start();
    }

    private void OnEnemyTimerTimeout()
    {
        var enemy = EnemyScene.Instantiate<RigidBody2D>();

        var spawnLocation = GetNode<PathFollow2D>("EnemyPath/EnemySpawnLocation");
        spawnLocation.ProgressRatio = GD.Randf();

        float direction = spawnLocation.Rotation + Mathf.Pi / 2;
        direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);

        enemy.Position = spawnLocation.Position;
        enemy.Rotation = direction;

        var velocity = new Vector2((float)GD.RandRange(150.0, 250.0), 0);
        enemy.LinearVelocity = velocity.Rotated(direction);

        AddChild(enemy);
    }
}
