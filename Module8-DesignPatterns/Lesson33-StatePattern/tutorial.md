# Lesson 33: The State Pattern and Factory Pattern

## Learning Objectives
- Understand the State pattern for managing complex behavior transitions
- Implement enemy states (Idle, Chasing, Attacking) with clean transitions
- Learn the Factory pattern for centralized object creation
- Build an EnemyFactory that produces configured enemy types
- Understand the Component pattern for modular, reusable behaviors
- Integrate all patterns into a complete arena game

## Content

### What Is the State Pattern?

The State pattern lets an object change its behavior when its internal state changes. Instead of writing complex if/else chains, each state is a separate class.

### Enemy States

Our enemies have three states:

```
[Idle] ---(player nearby)---> [Chasing] ---(in attack range)---> [Attacking]
  ^                              |                                    |
  |                              |                                    |
  +------(player far away)------+-----(player far away)--------------+
```

### State Interface

Create `res://scripts/IEnemyState.cs`:

```csharp
public interface IEnemyState
{
    void Enter(BaseEnemy enemy);
    void Update(BaseEnemy enemy, double delta);
    void Exit(BaseEnemy enemy);
    string StateName { get; }
}
```

### Concrete States

Create `res://scripts/EnemyIdleState.cs`:

```csharp
using Godot;

public class EnemyIdleState : IEnemyState
{
    public string StateName => "Idle";
    private float _detectionRange = 400.0f;

    public void Enter(BaseEnemy enemy)
    {
        // Enemies in idle state are slightly transparent
        enemy.SetSpriteAlpha(0.6f);
    }

    public void Update(BaseEnemy enemy, double delta)
    {
        Node2D player = enemy.GetPlayerTarget();
        if (player == null) return;

        float distance = enemy.GlobalPosition.DistanceTo(player.GlobalPosition);
        if (distance < _detectionRange)
        {
            enemy.ChangeState(new EnemyChaseState());
        }
    }

    public void Exit(BaseEnemy enemy)
    {
        enemy.SetSpriteAlpha(1.0f);
    }
}
```

Create `res://scripts/EnemyChaseState.cs`:

```csharp
using Godot;

public class EnemyChaseState : IEnemyState
{
    public string StateName => "Chasing";
    private float _attackRange = 50.0f;
    private float _loseRange = 600.0f;

    public void Enter(BaseEnemy enemy)
    {
        // Full opacity when chasing
        enemy.SetSpriteAlpha(1.0f);
    }

    public void Update(BaseEnemy enemy, double delta)
    {
        Node2D player = enemy.GetPlayerTarget();
        if (player == null) return;

        float distance = enemy.GlobalPosition.DistanceTo(player.GlobalPosition);

        // Move toward player
        Vector2 direction = (player.GlobalPosition - enemy.GlobalPosition).Normalized();
        enemy.Velocity = direction * enemy.MoveSpeed;
        enemy.MoveAndSlide();

        // Transition to attack if close enough
        if (distance < _attackRange)
        {
            enemy.ChangeState(new EnemyAttackState());
        }
        // Go back to idle if too far
        else if (distance > _loseRange)
        {
            enemy.ChangeState(new EnemyIdleState());
        }
    }

    public void Exit(BaseEnemy enemy)
    {
    }
}
```

Create `res://scripts/EnemyAttackState.cs`:

```csharp
using Godot;

public class EnemyAttackState : IEnemyState
{
    public string StateName => "Attacking";
    private float _attackCooldown = 1.0f;
    private float _timer = 0.0f;
    private float _disengageRange = 80.0f;

    public void Enter(BaseEnemy enemy)
    {
        _timer = 0.0f; // Attack immediately on entry
        enemy.SetSpriteAlpha(1.0f);
    }

    public void Update(BaseEnemy enemy, double delta)
    {
        Node2D player = enemy.GetPlayerTarget();
        if (player == null) return;

        float distance = enemy.GlobalPosition.DistanceTo(player.GlobalPosition);

        // Keep moving toward player (slowly)
        Vector2 direction = (player.GlobalPosition - enemy.GlobalPosition).Normalized();
        enemy.Velocity = direction * (enemy.MoveSpeed * 0.3f);
        enemy.MoveAndSlide();

        // Attack on cooldown
        _timer += (float)delta;
        if (_timer >= _attackCooldown)
        {
            enemy.PerformAttack(player);
            _timer = 0.0f;
        }

        // Disengage if player gets away
        if (distance > _disengageRange)
        {
            enemy.ChangeState(new EnemyChaseState());
        }
    }

    public void Exit(BaseEnemy enemy)
    {
    }
}
```

### Base Enemy Class

Create `res://scripts/BaseEnemy.cs`:

```csharp
using Godot;
using System;

public partial class BaseEnemy : CharacterBody2D
{
    [Export] public float MoveSpeed = 80.0f;
    [Export] public int Health = 30;
    [Export] public int ScoreValue = 100;
    [Export] public int AttackDamage = 10;

    // Event for when enemy dies (Observer pattern)
    public event Action<BaseEnemy> Died;

    // Event for returning to pool
    public event Action<BaseEnemy> ReturnToPool;

    // State pattern
    private IEnemyState _currentState;
    private Node2D _player;

    public override void _Ready()
    {
        _player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
    }

    public override void _PhysicsProcess(double delta)
    {
        _currentState?.Update(this, delta);
    }

    // --- State Management ---

    public void ChangeState(IEnemyState newState)
    {
        _currentState?.Exit(this);
        _currentState = newState;
        _currentState.Enter(this);
    }

    public string GetCurrentStateName()
    {
        return _currentState?.StateName ?? "None";
    }

    // --- Player Reference ---

    public Node2D GetPlayerTarget()
    {
        if (_player == null || !IsInstanceValid(_player))
        {
            _player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        }
        return _player;
    }

    // --- Combat ---

    public void TakeDamage(int damage)
    {
        Health -= damage;

        // Flash effect
        var sprite = GetNodeOrNull<ColorRect>("Sprite");
        if (sprite != null)
        {
            Color original = sprite.Color;
            sprite.Color = new Color(1, 1, 1, 1);
            GetTree().CreateTimer(0.1).Timeout += () =>
            {
                if (IsInstanceValid(this) && IsInstanceValid(sprite))
                    sprite.Color = original;
            };
        }

        if (Health <= 0)
        {
            OnDeath();
        }
    }

    public virtual void PerformAttack(Node2D target)
    {
        if (target.HasMethod("TakeDamage"))
        {
            target.Call("TakeDamage", AttackDamage);
        }
    }

    private void OnDeath()
    {
        GameManager.Instance.AddScore(ScoreValue);
        AudioManager.Instance.PlaySound("EnemyDeath");
        Died?.Invoke(this);
        ReturnToPool?.Invoke(this);
    }

    // --- Visual Helpers ---

    public void SetSpriteAlpha(float alpha)
    {
        var sprite = GetNodeOrNull<ColorRect>("Sprite");
        if (sprite != null)
        {
            Color c = sprite.Color;
            sprite.Color = new Color(c.R, c.G, c.B, alpha);
        }
    }

    // --- Pool Activation ---

    public void ActivateEnemy(Vector2 position, int health, float speed)
    {
        GlobalPosition = position;
        Health = health;
        MoveSpeed = speed;
        ChangeState(new EnemyIdleState());
    }
}
```

### What Is the Factory Pattern?

The Factory pattern centralizes object creation. Instead of scattering `new Enemy()` calls throughout the code, a factory method decides which type to create based on parameters.

### Enemy Types

| Type | Color | Speed | Health | Behavior |
|------|-------|-------|--------|----------|
| Chaser | Red | 100 | 30 | Runs straight at the player |
| Strafer | Green | 120 | 20 | Circles around the player |
| Turret | Purple | 0 | 50 | Stationary, attacks from afar |

### Enemy Factory

Create `res://scripts/EnemyFactory.cs`:

```csharp
using Godot;

public enum EnemyType
{
    Chaser,
    Strafer,
    Turret
}

public partial class EnemyFactory : Node
{
    [Export] public PackedScene ChaserScene { get; set; }
    [Export] public PackedScene StraferScene { get; set; }
    [Export] public PackedScene TurretScene { get; set; }

    /// <summary>
    /// Creates and configures an enemy of the specified type.
    /// The Factory pattern centralizes creation logic so that
    /// callers do not need to know the details of each enemy type.
    /// </summary>
    public BaseEnemy CreateEnemy(EnemyType type)
    {
        PackedScene scene = type switch
        {
            EnemyType.Chaser => ChaserScene,
            EnemyType.Strafer => StraferScene,
            EnemyType.Turret => TurretScene,
            _ => ChaserScene
        };

        if (scene == null)
        {
            GD.PrintErr($"No scene assigned for enemy type: {type}");
            return null;
        }

        BaseEnemy enemy = scene.Instantiate<BaseEnemy>();
        ConfigureEnemy(enemy, type);
        return enemy;
    }

    /// <summary>
    /// Returns a random enemy type, with weighted probabilities.
    /// </summary>
    public EnemyType GetRandomType()
    {
        float roll = (float)GD.RandRange(0, 1);

        if (roll < 0.5f)
            return EnemyType.Chaser;   // 50% chance
        else if (roll < 0.8f)
            return EnemyType.Strafer;  // 30% chance
        else
            return EnemyType.Turret;   // 20% chance
    }

    private void ConfigureEnemy(BaseEnemy enemy, EnemyType type)
    {
        switch (type)
        {
            case EnemyType.Chaser:
                enemy.MoveSpeed = 100.0f;
                enemy.Health = 30;
                enemy.ScoreValue = 100;
                enemy.AttackDamage = 10;
                break;

            case EnemyType.Strafer:
                enemy.MoveSpeed = 120.0f;
                enemy.Health = 20;
                enemy.ScoreValue = 150;
                enemy.AttackDamage = 8;
                break;

            case EnemyType.Turret:
                enemy.MoveSpeed = 0.0f;
                enemy.Health = 50;
                enemy.ScoreValue = 200;
                enemy.AttackDamage = 15;
                break;
        }
    }
}
```

### The Component Pattern

The Component pattern attaches reusable behavior modules to game objects. Instead of a deep inheritance hierarchy, you compose objects from independent components.

#### Health Component

Create `res://scripts/HealthComponent.cs`:

```csharp
using Godot;
using System;

public partial class HealthComponent : Node
{
    [Export] public int MaxHealth = 100;

    public int CurrentHealth { get; private set; }

    public event Action<int, int> HealthChanged; // current, max
    public event Action Died;

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(int amount)
    {
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        HealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth <= 0)
        {
            Died?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);
        HealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void Reset()
    {
        CurrentHealth = MaxHealth;
        HealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public float HealthPercent => MaxHealth > 0 ? (float)CurrentHealth / MaxHealth : 0f;
}
```

### Custom Resources

Custom Resources let you create reusable, data-driven game objects. They are saved as `.tres` files and can be edited visually in the Godot inspector. This approach separates data from logic, making it easy to tweak game balance without changing code.

#### Step 1: Define a Custom Resource Class

Create `res://scripts/WeaponData.cs`:

```csharp
// Custom Resources are saved as .tres files and can be edited in the Godot inspector

using Godot;

[GlobalClass]  // Makes it visible in the Godot editor
public partial class WeaponData : Resource
{
    [Export] public string Name { get; set; } = "Sword";
    [Export] public int Damage { get; set; } = 10;
    [Export] public float AttackSpeed { get; set; } = 1.0f;
    [Export] public float Range { get; set; } = 32.0f;
}
```

#### Step 2: Create .tres Files in the Editor

Right-click in the Godot FileSystem panel, select **New Resource**, and choose **WeaponData**. Fill in the fields -- for example, `Name="Fire Sword"`, `Damage=25`, `AttackSpeed=0.8`, `Range=48`. Save as `res://data/weapons/fire_sword.tres`.

#### Step 3: Use the Resource in Your Scripts

```csharp
public partial class Player : CharacterBody2D
{
    [Export] public WeaponData Weapon { get; set; }

    public void Attack()
    {
        GD.Print($"Attacking with {Weapon.Name} for {Weapon.Damage} damage!");
    }
}
```

Drag the `.tres` file onto the `Weapon` export in the inspector to assign it.

#### More Resource Examples

```csharp
// Enemy definition resource
[GlobalClass]
public partial class EnemyData : Resource
{
    [Export] public string Name { get; set; }
    [Export] public int MaxHealth { get; set; }
    [Export] public int Attack { get; set; }
    [Export] public int Defense { get; set; }
    [Export] public float MoveSpeed { get; set; }
    [Export] public PackedScene Scene { get; set; }
}

// Item database using resources
[GlobalClass]
public partial class ItemData : Resource
{
    [Export] public string Name { get; set; }
    [Export] public string Description { get; set; }
    [Export] public int Value { get; set; }
    [Export] public bool Stackable { get; set; }
    [Export] public int MaxStack { get; set; } = 99;
}

// Loading resources from code
var sword = GD.Load<WeaponData>("res://data/weapons/fire_sword.tres");
GD.Print(sword.Damage);  // 25
```

#### Key Benefits

- **Data-driven design**: Change game balance without editing code.
- **Inspector integration**: Edit values visually in the Godot editor.
- **Reusable**: Same resource class, many different `.tres` files.
- **Serializable**: Automatically saved and loaded by Godot.

**Convention**: Use the `[GlobalClass]` attribute so the resource appears in the editor's "New Resource" menu.

**Pattern connection**: Custom Resources replace hardcoded values and work especially well with the Factory pattern from the EnemyFactory above. Instead of configuring enemy stats in `ConfigureEnemy()`, you could load an `EnemyData` resource for each type.

### Complete Pattern Summary

| Pattern | Problem It Solves | Our Implementation |
|---------|-------------------|-------------------|
| Singleton | Global access to managers | GameManager, AudioManager autoloads |
| Observer | Loose coupling between systems | C# events for score, health, death |
| Object Pool | Performance from frequent spawning | Bullet pool with Get/Return |
| Command | Undo/redo, action history | MoveCommand + CommandHistory |
| State | Complex behavior transitions | Enemy states (Idle/Chase/Attack) |
| Factory | Varied enemy type creation | EnemyFactory with weighted random |
| Component | Reusable modular behaviors | HealthComponent node |

These patterns are not academic exercises -- they are the same patterns used in professional game development. Understanding them will make your code cleaner, more maintainable, and more performant as your games grow in complexity.

## Summary
- The State pattern organizes behavior into discrete state classes with Enter/Update/Exit methods.
- Each enemy state manages its own transitions, keeping logic self-contained.
- The Factory pattern centralizes object creation with configurable parameters.
- The Component pattern enables reusable, composable behaviors (like HealthComponent).
- All seven patterns work together in the arena game to create clean, maintainable code.

## Next Steps
In the next module, you will dive deeper into state machines with a formal IState interface, a reusable StateMachine class, and full player and enemy state implementations with Idle, Run, Jump, Attack, Patrol, Chase, and more.
