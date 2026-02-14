using Godot;
using System.Collections.Generic;

/// <summary>
/// Main game controller that ties all patterns together:
/// - Singleton: accesses GameManager and AudioManager
/// - Observer: subscribes to player/enemy events
/// - Object Pool: manages bullet pool
/// - Factory: creates enemies
/// </summary>
public partial class ArenaMain : Node2D
{
    [Export] public PackedScene BulletScene { get; set; }
    [Export] public PackedScene ChaserScene { get; set; }
    [Export] public PackedScene StraferScene { get; set; }
    [Export] public PackedScene TurretScene { get; set; }
    [Export] public float SpawnInterval = 2.0f;

    private ArenaPlayer _player;
    private HUD _hud;
    private Timer _spawnTimer;
    private EnemyFactory _factory;

    // Object pool for bullets
    private ObjectPool<Bullet> _bulletPool;

    // Wave tracking
    private int _enemiesPerWave = 3;
    private int _enemiesSpawned = 0;
    private int _enemiesAlive = 0;
    private List<BaseEnemy> _activeEnemies = new();

    public override void _Ready()
    {
        _player = GetNode<ArenaPlayer>("Player");
        _hud = GetNode<HUD>("HUD");
        _spawnTimer = GetNode<Timer>("SpawnTimer");

        // Factory pattern: set up enemy factory with scenes
        _factory = new EnemyFactory
        {
            ChaserScene = ChaserScene,
            StraferScene = StraferScene,
            TurretScene = TurretScene
        };

        // Object Pool pattern: pre-create bullet pool
        var bulletContainer = GetNode<Node2D>("BulletContainer");
        _bulletPool = new ObjectPool<Bullet>(BulletScene, bulletContainer, 20);

        // Observer pattern: connect player events
        _player.HealthChanged += OnPlayerHealthChanged;
        _player.Died += OnPlayerDied;

        // Give player a callback for shooting (connects to pool)
        _player.ShootCallback = SpawnBullet;

        // Connect spawn timer
        _spawnTimer.WaitTime = SpawnInterval;
        _spawnTimer.Timeout += OnSpawnTimerTimeout;

        // Initialize UI
        _hud.UpdateHealth(_player.Health, _player.MaxHealth);

        // Start first wave
        StartWave();
    }

    // --- Bullet Pool Integration ---

    private void SpawnBullet(Vector2 position, Vector2 direction)
    {
        Bullet bullet = _bulletPool.Get();
        bullet.Activate(position, direction);

        // Detach any prior handler to avoid duplicate subscriptions
        bullet.Expired -= OnBulletExpired;
        bullet.Expired += OnBulletExpired;
    }

    private void OnBulletExpired(Bullet bullet)
    {
        bullet.Expired -= OnBulletExpired;
        _bulletPool.Return(bullet);
    }

    // --- Wave Spawning (Factory Pattern) ---

    private void StartWave()
    {
        _enemiesSpawned = 0;
        _enemiesPerWave = 3 + (GameManager.Instance.Wave - 1) * 2;
        _spawnTimer.Start();
        GD.Print($"Wave {GameManager.Instance.Wave}: {_enemiesPerWave} enemies");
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
        // Factory pattern: factory decides configuration based on type
        EnemyType type = _factory.GetRandomType();
        BaseEnemy enemy = _factory.CreateEnemy(type);
        if (enemy == null) return;

        // Spawn at random screen edge
        Vector2 spawnPos = GetRandomEdgePosition();
        enemy.GlobalPosition = spawnPos;

        // Observer pattern: subscribe to enemy death
        enemy.Died += OnEnemyDied;

        AddChild(enemy);
        _activeEnemies.Add(enemy);
        _enemiesAlive++;

        // Initialize enemy state (State pattern)
        enemy.ChangeState(new EnemyIdleState());
    }

    private Vector2 GetRandomEdgePosition()
    {
        var viewport = GetViewportRect().Size;
        int side = (int)(GD.Randi() % 4);
        return side switch
        {
            0 => new Vector2((float)GD.RandRange(0, viewport.X), -40),
            1 => new Vector2((float)GD.RandRange(0, viewport.X), viewport.Y + 40),
            2 => new Vector2(-40, (float)GD.RandRange(0, viewport.Y)),
            _ => new Vector2(viewport.X + 40, (float)GD.RandRange(0, viewport.Y))
        };
    }

    private void OnEnemyDied(BaseEnemy enemy)
    {
        _enemiesAlive--;
        _activeEnemies.Remove(enemy);
        enemy.QueueFree();

        // Check wave completion
        if (_enemiesAlive <= 0 && _enemiesSpawned >= _enemiesPerWave)
        {
            GameManager.Instance.AdvanceWave();
            GetTree().CreateTimer(2.0).Timeout += StartWave;
        }
    }

    // --- Player Events (Observer Pattern) ---

    private void OnPlayerHealthChanged(int current, int max)
    {
        _hud.UpdateHealth(current, max);
    }

    private void OnPlayerDied()
    {
        _spawnTimer.Stop();
    }
}
