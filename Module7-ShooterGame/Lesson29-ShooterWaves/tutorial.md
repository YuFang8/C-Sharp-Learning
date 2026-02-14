# Lesson 29: Shooter Game -- Wave System, UI, and Final Integration

## Learning Objectives
- Build a wave-based enemy spawning system with progressive difficulty
- Use the C# `switch` expression for multi-way branching
- Connect signals at runtime using `Callable` and `Connect()`
- Implement edge-of-screen spawning with random position calculation
- Create a UI layer with score, wave, and health labels
- Test and balance a complete game with configurable parameters

## Content

In this final Shooter Game lesson, you will create the Main scene, implement the wave-based spawning system with the GameManager, add UI elements for score and wave tracking, and connect everything for the complete game.

---

### Step 8: Create the Main Scene

The Main scene contains the player, spawn system, and UI.

1. Create a new scene with a **Node2D** root. Rename to `Main`.
2. Add a **ColorRect** child for the background:
   - Size: `1280 x 720` (fill screen).
   - Color: dark `Color(0.1, 0.1, 0.15, 1)`.
   - Rename to `Background`.
3. Instance the Player scene:
   - Set position to `(640, 360)` (center of screen).
4. Add a **Timer** child. Rename to `SpawnTimer`.
   - Wait Time: `2.0`.
5. Add a **CanvasLayer** child. Rename to `UI`.
6. Add Labels to UI:
   - `ScoreLabel` -- Position: top-left `(20, 20)`, text: `Score: 0`, font size: 20.
   - `WaveLabel` -- Position: below score `(20, 50)`, text: `Wave: 1`, font size: 20.
   - `HealthLabel` -- Position: below wave `(20, 80)`, text: `HP: 100`, font size: 20.
7. Save as `res://scenes/Main.tscn`.

Scene tree:
```
Main (Node2D)
  +-- Background (ColorRect)
  +-- Player (instanced)
  +-- SpawnTimer (Timer)
  +-- UI (CanvasLayer)
       +-- ScoreLabel (Label)
       +-- WaveLabel (Label)
       +-- HealthLabel (Label)
```

---

### Step 9: GameManager Script

The GameManager handles wave-based enemy spawning, score tracking, and game flow.

1. Attach a script to the Main node, save as `res://scripts/GameManager.cs`.
2. Replace contents with:

```csharp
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
            0 => new Vector2((float)GD.RandRange(0, viewport.X), -40),            // top
            1 => new Vector2((float)GD.RandRange(0, viewport.X), viewport.Y + 40), // bottom
            2 => new Vector2(-40, (float)GD.RandRange(0, viewport.Y)),             // left
            _ => new Vector2(viewport.X + 40, (float)GD.RandRange(0, viewport.Y))  // right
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
```

### Key Concepts Explained

**Wave System**
```csharp
_enemiesPerWave = 3 + (_wave - 1) * 2;
```
Wave 1 has 3 enemies, wave 2 has 5, wave 3 has 7, and so on. This creates a steady difficulty ramp.

**Edge Spawning with `switch` Expression**
```csharp
int side = (int)(GD.Randi() % 4);
Vector2 spawnPos = side switch
{
    0 => new Vector2(...), // top
    1 => new Vector2(...), // bottom
    2 => new Vector2(...), // left
    _ => new Vector2(...)  // right
};
```
This C# switch expression randomly picks one of four screen edges and calculates a random position along that edge, offset by 40 pixels outside the screen.

**`enemy.Connect("Died", new Callable(this, nameof(OnEnemyDied)))`**
This connects the enemy's `Died` signal to the GameManager's `OnEnemyDied` method using Godot's signal system. `nameof()` ensures the method name is checked at compile time.

**Wave Completion Check**
```csharp
if (_enemiesAlive <= 0 && _enemiesSpawned >= _enemiesPerWave)
```
We check both conditions: all enemies for the wave have been spawned AND all spawned enemies have been killed. Only then do we advance to the next wave (with a 1.5 second delay).

**Spawn Speed Scaling**
```csharp
_spawnTimer.WaitTime = Mathf.Max(MinSpawnInterval, SpawnInterval - _wave * SpawnSpeedUp);
```
Each wave, the spawn interval decreases (enemies appear faster), but never goes below `MinSpawnInterval`.

---

### Step 10: Add UI Elements

The UI is already set up in the Main scene tree (Step 8). Here is what each element does:

#### Score Label
- Shows `Score: X` where X increases as you kill enemies.
- Updated in `UpdateUI()` whenever an enemy dies.

#### Wave Label
- Shows `Wave: X` at the start of each wave.
- Changes to `GAME OVER - Score: X` when the player dies.

#### Health Label
- Shows `HP: X` showing the player's remaining health.
- To connect this to the player's HealthChanged signal, add this to `_Ready()` in GameManager:
```csharp
if (_player is ShootingPlayer shootingPlayer)
{
    shootingPlayer.HealthChanged += (newHealth) =>
    {
        _healthLabel.Text = $"HP: {newHealth}";
    };
}
```

---

### Step 11: Test and Balance

#### Assign the Enemy Scene

1. Open `Main.tscn`.
2. Select the Main node.
3. In the Inspector, drag `Enemy.tscn` into the **Enemy Scene** export field.

#### Also Assign the Bullet Scene

1. Select the Player instance in Main.tscn.
2. In the Inspector, drag `Bullet.tscn` into the **Bullet Scene** export field.

#### Set the Main Scene

Go to **Project > Project Settings > Application > Run** and set Main Scene to `res://scenes/Main.tscn`.

#### Test

Press **F5** and verify:
- WASD moves the player.
- Left click or Space shoots yellow bullets toward the mouse cursor.
- Enemies spawn from screen edges and chase the player.
- Bullets damage enemies (3 hits to kill with default values: 10 damage per bullet, 30 HP enemy).
- Killing an enemy adds 100 to the score.
- Clearing all enemies starts the next wave after 1.5 seconds.
- Each wave has more enemies that spawn faster.
- Game over when the player is destroyed.

#### Balancing Suggestions

| Parameter | Default | Effect of Increasing |
|-----------|---------|---------------------|
| Player Speed | 200 | Player moves faster, easier to dodge |
| Fire Rate | 0.2s | Lower = faster shooting |
| Bullet Speed | 800 | Bullets travel faster, easier to hit |
| Bullet Damage | 10 | Enemies die in fewer hits |
| Enemy Speed | 80 | Enemies are harder to outrun |
| Enemy Health | 30 | Enemies take more hits to kill |
| SpawnInterval | 2.0s | More time between enemy spawns |
| EnemiesPerWave | 3 + wave*2 | Modify formula in StartWave() |

#### Troubleshooting

| Problem | Solution |
|---------|----------|
| Bullets do not hit enemies | Check Bullet collision: Layer=3, Mask=2. Check Enemy collision: Layer=2 |
| Enemies ignore player | Check Enemy collision: Mask=1. Check Player: Layer=1 |
| Bullets hit the player | Bullet mask should be 2 (enemies only), not 1 |
| No shooting | Verify BulletScene is assigned on the Player node |
| Enemies do not spawn | Verify EnemyScene is assigned on the Main node |
| Game does not detect player death | Ensure GameManager checks `IsInstanceValid(_player)` in `_Process` |

---

### Summary of C# Concepts Used

| Concept | Where Used | Description |
|---------|-----------|-------------|
| `PackedScene` + `Instantiate` | Bullets, Enemies | Create new node instances from templates |
| `Marker2D` | Player muzzle | Defines a position in local space (bullet spawn point) |
| `GetGlobalMousePosition()` | ShootingPlayer | Get mouse position in world coordinates |
| Fire rate with Timer | ShootingPlayer | Cooldown between shots |
| `HasMethod()` + `Call()` | Bullet | Duck typing -- call methods by name |
| `GetFirstNodeInGroup()` | Enemy | Find a node by its group membership |
| `IsInstanceValid()` | Enemy, GameManager | Null-safe check for freed nodes |
| `switch` expression | GameManager | Modern C# pattern for multi-way branching |
| `Callable` + `Connect()` | GameManager | Runtime signal connection |
| `CreateTimer()` | Enemy, GameManager | One-shot delayed execution |
| Lambda expressions `() =>` | Multiple | Inline signal handlers |
| Physics layers/masks | All scenes | Control which objects can collide |
| `[Signal]` with parameters | Enemy | Pass data through signals |
| `nameof()` | GameManager | Compile-time safe method name reference |

---

### Complete File List

```
project/
  project.godot          -- Project config (1280x720, input map, physics layers)
  ShooterGame.csproj     -- C# project file
  scenes/
    Main.tscn            -- Main game scene with UI and spawn timer
    Player.tscn          -- Player (CharacterBody2D, blue square, muzzle)
    Enemy.tscn           -- Enemy (CharacterBody2D, red square)
    Bullet.tscn          -- Bullet (Area2D, yellow rectangle)
  scripts/
    GameManager.cs       -- Wave system, spawning, score, game over
    ShootingPlayer.cs    -- WASD movement, mouse aiming, shooting
    Enemy.cs             -- Chase AI, take damage, die with score
    Bullet.cs            -- Move in direction, damage on hit, auto-destroy
```

---

## Summary
- The wave-based spawning system progressively increases difficulty by adding more enemies per wave and reducing spawn intervals.
- C# `switch` expressions provide clean multi-way branching for edge-of-screen spawn position calculation.
- `Callable` and `Connect()` allow runtime signal connections between dynamically created enemies and the GameManager.
- The complete Shooter Game features mouse aiming, fire rate cooldown, chase AI enemies, wave progression, and score tracking.

## Next Steps
You have completed the Shooter Game and all three game modules. You now have experience building three different game genres in Godot 4.6 with C#: a dodge game, a platformer, and a top-down shooter. Each project introduced new node types, physics concepts, and C# programming patterns.
