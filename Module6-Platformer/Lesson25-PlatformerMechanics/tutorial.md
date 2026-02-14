# Lesson 25: Platformer -- Coins, Enemies, and Game Systems

## Learning Objectives
- Create collectible coins using Area2D with custom signals
- Build patrol enemies with back-and-forth AI movement
- Use Groups to identify node types ("Player", "coins", "enemies")
- Write a GameManager that dynamically connects signals from all group members
- Understand C# pattern matching with `is` keyword
- Use `foreach` loops and `GetTree().GetNodesInGroup()` for bulk operations
- Create a death zone using Area2D below the screen

## Content

In this lesson, you will add the interactive game elements: collectible coins, patrol enemies, a death zone for falling off screen, and a GameManager that coordinates scoring, enemy collisions, and respawning.

---

### Step 5: Create the Coin Scene

Coins use **Area2D** because they need to detect the player entering their space but have no physics response.

1. Create a new scene with an **Area2D** root. Rename to `Coin`.
2. Add to group `coins`.
3. Add a **CollisionShape2D** child:
   - Shape: **RectangleShape2D**, size `12 x 12`.
4. Add a **ColorRect** child. Rename to `Sprite`.
   - Offsets: `left=-6, top=-6, right=6, bottom=6`.
   - Color: yellow `Color(1, 0.9, 0.1, 1)`.
5. Save as `res://scenes/Coin.tscn`.

Scene tree:
```
Coin (Area2D) [Group: coins]
  +-- Sprite (ColorRect)   -- 12x12 yellow square
  +-- CollisionShape2D     -- 12x12 shape
```

---

### Step 6: Coin Script

1. Attach a script to Coin, save as `res://scripts/Coin.cs`.
2. Replace contents with:

```csharp
using Godot;

public partial class Coin : Area2D
{
    [Signal]
    public delegate void CollectedEventHandler();

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("Player"))
        {
            EmitSignal(SignalName.Collected);
            QueueFree();
        }
    }
}
```

### Key Concepts Explained

**`body.IsInGroup("Player")`**
This checks if the body that entered the coin's area belongs to the "Player" group. This is cleaner than checking the node name because it works regardless of what the node is called in the scene tree.

**Signal + QueueFree pattern**
The coin emits a `Collected` signal so the GameManager can track the score, then deletes itself with `QueueFree()`. This pattern separates the "what happened" (signal) from "who cares about it" (manager).

---

### Step 7: Create the Enemy Scene

Enemies are **CharacterBody2D** nodes with a separate **Area2D** child for detecting the player.

1. Create a new scene with a **CharacterBody2D** root. Rename to `PatrolEnemy`.
2. Add to group `enemies`.
3. Add a **CollisionShape2D** child:
   - Shape: **RectangleShape2D**, size `24 x 24`.
4. Add a **ColorRect** child. Rename to `Sprite`.
   - Offsets: `left=-12, top=-12, right=12, bottom=12`.
   - Color: red `Color(1, 0.2, 0.2, 1)`.
5. Add an **Area2D** child. Rename to `HitZone`.
6. Add a **CollisionShape2D** child to HitZone:
   - Shape: **RectangleShape2D**, size `26 x 26` (slightly larger than the body).
7. Save as `res://scenes/Enemy.tscn`.

Scene tree:
```
PatrolEnemy (CharacterBody2D) [Group: enemies]
  +-- Sprite (ColorRect)       -- 24x24 red square
  +-- CollisionShape2D         -- 24x24 body collision
  +-- HitZone (Area2D)         -- detects player overlap
       +-- HitShape (CollisionShape2D) -- 26x26 (slightly larger)
```

> **Why two collision shapes?** The CharacterBody2D collision keeps the enemy from falling through platforms. The Area2D HitZone detects when the player touches the enemy. They serve different purposes.

---

### Step 8: Enemy Patrol Script

1. Attach a script to PatrolEnemy, save as `res://scripts/PatrolEnemy.cs`.
2. Replace contents with:

```csharp
using Godot;

public partial class PatrolEnemy : CharacterBody2D
{
    [Export] public float Speed = 60.0f;
    [Export] public float PatrolDistance = 100.0f;
    [Export] public float Gravity = 800.0f;

    private float _direction = 1.0f;
    private Vector2 _startPosition;
    private ColorRect _sprite;

    public override void _Ready()
    {
        _startPosition = GlobalPosition;
        _sprite = GetNode<ColorRect>("Sprite");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Apply gravity
        if (!IsOnFloor())
        {
            velocity.Y += Gravity * (float)delta;
        }

        // Patrol back and forth
        velocity.X = _direction * Speed;

        // Reverse direction at patrol boundaries
        if (GlobalPosition.X > _startPosition.X + PatrolDistance)
        {
            _direction = -1.0f;
        }
        else if (GlobalPosition.X < _startPosition.X - PatrolDistance)
        {
            _direction = 1.0f;
        }

        Velocity = velocity;
        MoveAndSlide();
    }
}
```

### Key Concepts Explained

**Patrol Pattern**
The enemy records its starting position in `_Ready()`. Each frame, it moves in `_direction` (1 = right, -1 = left). When it travels more than `PatrolDistance` pixels from its start in either direction, it reverses. This creates a simple back-and-forth patrol.

**`[Export] public float PatrolDistance = 100.0f;`**
By making `PatrolDistance` an export, you can configure each enemy instance separately in the editor. One enemy might patrol 80 pixels, another 150.

---

### Step 9: GameManager Script

The GameManager coordinates everything: coin collection, death zone, and enemy collision handling.

1. Attach a script to the Main node, save as `res://scripts/GameManager.cs`.
2. Replace contents with:

```csharp
using Godot;

public partial class GameManager : Node
{
    private int _coinsCollected = 0;
    private int _totalCoins = 0;
    private Label _scoreLabel;
    private Player _player;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("UI/ScoreLabel");
        _player = GetNode<Player>("Player");

        // Connect all coins to the coin collection handler
        var coins = GetTree().GetNodesInGroup("coins");
        _totalCoins = coins.Count;
        foreach (var coinNode in coins)
        {
            if (coinNode is Coin coin)
            {
                coin.Collected += OnCoinCollected;
            }
        }

        // Connect death zone
        var deathZone = GetNode<Area2D>("DeathZone");
        deathZone.BodyEntered += OnDeathZoneBodyEntered;

        // Connect enemy collision areas
        var enemies = GetTree().GetNodesInGroup("enemies");
        foreach (var enemyNode in enemies)
        {
            if (enemyNode is CharacterBody2D enemy)
            {
                var hitZone = enemy.GetNode<Area2D>("HitZone");
                hitZone.BodyEntered += OnEnemyHitPlayer;
            }
        }

        UpdateUI();
    }

    private void OnCoinCollected()
    {
        _coinsCollected++;
        UpdateUI();

        if (_coinsCollected >= _totalCoins)
        {
            _scoreLabel.Text = $"Coins: {_coinsCollected}/{_totalCoins} - YOU WIN!";
        }
    }

    private void OnDeathZoneBodyEntered(Node2D body)
    {
        if (body.IsInGroup("Player") && body is Player player)
        {
            player.Respawn();
        }
    }

    private void OnEnemyHitPlayer(Node2D body)
    {
        if (body.IsInGroup("Player") && body is Player player)
        {
            player.Respawn();
        }
    }

    private void UpdateUI()
    {
        _scoreLabel.Text = $"Coins: {_coinsCollected}/{_totalCoins}";
    }
}
```

### Key Concepts Explained

**`GetTree().GetNodesInGroup("coins")`**
This returns all nodes in the scene tree that belong to the "coins" group. We use this to dynamically connect every coin's `Collected` signal without knowing how many coins exist.

**Pattern matching: `if (coinNode is Coin coin)`**
This C# pattern checks if `coinNode` is of type `Coin` and, if so, creates a variable `coin` of that type. It combines a type check and a cast in one line.

**`foreach` loop for signal connections**
Instead of manually connecting each coin in the editor, we iterate through all coins in the group and connect them programmatically. This means you can add or remove coins from the level without updating the GameManager code.

---

### Step 10: Add Death Zone

The death zone is an **Area2D** below the visible screen that respawns the player when they fall off.

1. In the Main scene, add an **Area2D** child. Rename to `DeathZone`.
   - Position: `(700, 800)` (below the screen bottom at Y=720).
2. Add a **CollisionShape2D** child:
   - Shape: **RectangleShape2D**, size `2000 x 40`.

This creates an invisible rectangle spanning the full width of the level, just below the screen. When the player falls off a platform and reaches Y=800, they hit the death zone and respawn.

---

## Summary
- Coins are Area2D nodes that emit a `Collected` signal when the player touches them, then self-destruct.
- Patrol enemies use CharacterBody2D with a simple direction-reversal AI based on distance from start.
- The GameManager uses `GetTree().GetNodesInGroup()` and `foreach` to dynamically connect all coins and enemies.
- C# pattern matching (`is` keyword) combines type checking and casting in one expression.
- A death zone Area2D below the screen respawns the player when they fall off.

## Next Steps
In the next lesson, you will add a Camera2D to follow the player, place coins and enemies in the level, add UI elements, and test the complete game with troubleshooting tips.
