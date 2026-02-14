# Lesson 55: Capstone Core Loop

## Learning Objectives
- Implement a player controller with movement, attack, and interaction mechanics
- Build a stat-based player with HP, Attack, Defense, and Speed
- Create a base enemy class with detection, chase, and attack behaviors
- Implement four enemy AI types: Slime (hopping), Skeleton (steady chase), Ghost (wall-phasing), Boss (charge attack)
- Build a combat manager that processes attacks and calculates damage
- Wire up dungeon generation, rendering, and entity spawning in the Game scene

## Content

### Player Stats

The player's stats drive all combat calculations:

```csharp
using Godot;

public class PlayerStats
{
    public int MaxHP { get; set; } = 100;
    public int CurrentHP { get; set; } = 100;
    public int Attack { get; set; } = 10;
    public int Defense { get; set; } = 5;
    public float Speed { get; set; } = 150.0f;
    public int Gold { get; set; } = 0;
    public int Keys { get; set; } = 0;

    public bool IsAlive => CurrentHP > 0;

    public void TakeDamage(int rawDamage)
    {
        int actualDamage = Mathf.Max(1, rawDamage - Defense);
        CurrentHP = Mathf.Max(0, CurrentHP - actualDamage);
    }

    public void Heal(int amount)
    {
        CurrentHP = Mathf.Min(MaxHP, CurrentHP + amount);
    }

    public void Reset()
    {
        CurrentHP = MaxHP;
        Attack = 10;
        Defense = 5;
        Speed = 150.0f;
        Gold = 0;
        Keys = 0;
    }
}
```

---

### Player Controller

The player is a `CharacterBody2D` with movement, attacking, item pickup, and invincibility frames:

```csharp
using Godot;
using System.Collections.Generic;

public partial class PlayerController : CharacterBody2D
{
    [Signal]
    public delegate void HealthChangedEventHandler(int current, int max);

    [Signal]
    public delegate void PlayerDiedEventHandler();

    [Signal]
    public delegate void StatsChangedEventHandler();

    [Signal]
    public delegate void GoldChangedEventHandler(int gold);

    public PlayerStats Stats { get; private set; } = new();
    public InventorySystem Inventory { get; private set; } = new(5);

    private float _attackCooldown = 0.4f;
    private float _attackTimer = 0.0f;
    private float _attackRange = 48.0f;
    private bool _isDead = false;
    private float _invincibilityTimer = 0.0f;
    private const float InvincibilityDuration = 0.5f;
    private ColorRect _sprite;
    private Color _normalColor = new Color(0.2f, 0.7f, 1.0f, 1.0f);

    // Screen shake
    private float _shakeIntensity = 0.0f;
    private float _shakeDuration = 0.0f;

    public override void _Ready()
    {
        _sprite = GetNode<ColorRect>("Sprite");
        _sprite.Color = _normalColor;
        EmitSignal(SignalName.HealthChanged, Stats.CurrentHP, Stats.MaxHP);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead) return;

        HandleMovement(delta);
        HandleAttack(delta);
        HandleInteraction();
        HandleInventoryToggle();
        UpdateInvincibility(delta);
        UpdateScreenShake(delta);
    }

    private void HandleMovement(double delta)
    {
        Vector2 inputDir = Vector2.Zero;

        if (Input.IsActionPressed("move_left")) inputDir.X -= 1;
        if (Input.IsActionPressed("move_right")) inputDir.X += 1;
        if (Input.IsActionPressed("move_up")) inputDir.Y -= 1;
        if (Input.IsActionPressed("move_down")) inputDir.Y += 1;

        inputDir = inputDir.Normalized();
        Velocity = inputDir * Stats.Speed;
        MoveAndSlide();
    }

    private void HandleAttack(double delta)
    {
        _attackTimer -= (float)delta;

        if (Input.IsActionJustPressed("attack") && _attackTimer <= 0)
        {
            _attackTimer = _attackCooldown;
            PerformAttack();
        }
    }

    private void PerformAttack()
    {
        var spaceState = GetWorld2D().DirectSpaceState;

        Vector2 mousePos = GetGlobalMousePosition();
        Vector2 attackDir = (mousePos - GlobalPosition).Normalized();
        Vector2 attackPoint = GlobalPosition + attackDir * _attackRange;

        CreateAttackVisual(attackDir);

        var query = PhysicsPointQueryParameters2D.Create(attackPoint);
        query.CollideWithAreas = true;
        query.CollideWithBodies = true;

        var results = spaceState.IntersectPoint(query);

        foreach (var result in results)
        {
            if (result["collider"].Obj is BaseEnemy enemy)
            {
                var combatManager = GetNode<CombatManager>("/root/CombatManager");
                combatManager.ProcessAttack(Stats.Attack, enemy);
                ApplyScreenShake(3.0f, 0.1f);
            }
        }
    }

    private void CreateAttackVisual(Vector2 direction)
    {
        var slash = new ColorRect();
        slash.Size = new Vector2(32, 8);
        slash.Color = new Color(1, 1, 1, 0.8f);
        slash.Position = direction * 24 - new Vector2(16, 4);
        slash.Rotation = direction.Angle();
        AddChild(slash);

        GetTree().CreateTimer(0.15).Timeout += () =>
        {
            if (IsInstanceValid(slash))
                slash.QueueFree();
        };
    }

    public void TakeDamage(int rawDamage)
    {
        if (_isDead || _invincibilityTimer > 0) return;

        Stats.TakeDamage(rawDamage);
        _invincibilityTimer = InvincibilityDuration;
        EmitSignal(SignalName.HealthChanged, Stats.CurrentHP, Stats.MaxHP);

        _sprite.Color = new Color(1, 0.3f, 0.3f, 1);
        ApplyScreenShake(5.0f, 0.2f);

        if (!Stats.IsAlive)
        {
            Die();
        }
    }

    private void Die()
    {
        _isDead = true;
        _sprite.Color = new Color(0.5f, 0, 0, 1);
        EmitSignal(SignalName.PlayerDied);

        GetTree().CreateTimer(1.0).Timeout += () =>
        {
            var gameManager = GetNode<GameManager>("/root/GameManager");
            gameManager.OnPlayerDeath();
        };
    }

    // ... (remaining methods: HandleInteraction, HandleInventoryToggle,
    //      UpdateInvincibility, UpdateScreenShake, PickUpItem, UseItem,
    //      CheckStairs, LoadStats)
}
```

Key features of the player controller:
- **Movement**: WASD input, normalized for consistent diagonal speed.
- **Attack**: Mouse-direction attack with cooldown. Uses physics queries to find enemies at the attack point.
- **Invincibility frames**: After taking damage, the player is briefly invulnerable with a flashing visual.
- **Screen shake**: Camera offsets randomly during hits for impact feedback.

---

### Base Enemy

All enemies inherit from `BaseEnemy`, which provides common functionality:

```csharp
using Godot;

public partial class BaseEnemy : CharacterBody2D
{
    [Signal]
    public delegate void EnemyDiedEventHandler();

    [Export] public int MaxHP = 30;
    [Export] public int Attack = 8;
    [Export] public int Defense = 2;
    [Export] public float Speed = 80.0f;
    [Export] public float DetectionRange = 200.0f;
    [Export] public float AttackRange = 40.0f;
    [Export] public float AttackCooldown = 1.0f;

    public int CurrentHP { get; protected set; }
    protected float AttackTimer = 0.0f;
    protected PlayerController Target;
    protected ColorRect Sprite;
    protected Color NormalColor;
    protected bool IsDead = false;

    public override void _Ready()
    {
        CurrentHP = MaxHP;
        Sprite = GetNode<ColorRect>("Sprite");
        NormalColor = Sprite.Color;
        AddToGroup("Enemies");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsDead) return;

        AttackTimer -= (float)delta;

        if (Target == null || !IsInstanceValid(Target))
        {
            FindPlayer();
        }

        if (Target != null && IsInstanceValid(Target))
        {
            UpdateAI(delta);
        }
    }

    protected virtual void UpdateAI(double delta)
    {
        float distanceToPlayer = GlobalPosition.DistanceTo(Target.GlobalPosition);

        if (distanceToPlayer <= AttackRange && AttackTimer <= 0)
        {
            AttackPlayer();
        }
        else if (distanceToPlayer <= DetectionRange)
        {
            ChasePlayer(delta);
        }
    }

    protected virtual void ChasePlayer(double delta)
    {
        Vector2 direction = (Target.GlobalPosition - GlobalPosition).Normalized();
        Velocity = direction * Speed;
        MoveAndSlide();
    }

    protected virtual void AttackPlayer()
    {
        AttackTimer = AttackCooldown;
        Target.TakeDamage(Attack);
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        int actualDamage = Mathf.Max(1, damage - Defense);
        CurrentHP -= actualDamage;

        Sprite.Color = new Color(1, 1, 1, 1);
        GetTree().CreateTimer(0.1).Timeout += () =>
        {
            if (IsInstanceValid(this) && !IsDead)
            {
                Sprite.Color = NormalColor;
            }
        };

        ShowDamageNumber(actualDamage);

        if (CurrentHP <= 0)
        {
            Die();
        }
    }

    public void ApplyDifficultyScaling(float multiplier)
    {
        MaxHP = (int)(MaxHP * multiplier);
        CurrentHP = MaxHP;
        Attack = (int)(Attack * multiplier);
        Defense = (int)(Defense * multiplier);
    }
}
```

---

### Enemy AI Types

**Slime** -- Hops toward the player in bursts:
```csharp
public partial class SlimeAI : BaseEnemy
{
    private float _hopTimer = 0;
    private float _hopInterval = 0.8f;

    public override void _Ready()
    {
        base._Ready();
        MaxHP = 20; CurrentHP = 20; Attack = 5; Defense = 0; Speed = 60.0f;
    }

    protected override void ChasePlayer(double delta)
    {
        _hopTimer -= (float)delta;
        if (_hopTimer <= 0)
        {
            _hopTimer = _hopInterval;
            Vector2 direction = (Target.GlobalPosition - GlobalPosition).Normalized();
            Velocity = direction * Speed * 2.5f;
            GetTree().CreateTimer(0.2).Timeout += () => { Velocity = Vector2.Zero; };
        }
        MoveAndSlide();
    }
}
```

**Skeleton** -- Steadily chases the player (uses default `ChasePlayer`):
```csharp
public partial class SkeletonAI : BaseEnemy
{
    public override void _Ready()
    {
        base._Ready();
        MaxHP = 40; CurrentHP = 40; Attack = 10; Defense = 3; Speed = 90.0f;
    }
}
```

**Ghost** -- Phases through walls, moves directly toward the player:
```csharp
public partial class GhostAI : BaseEnemy
{
    public override void _Ready()
    {
        base._Ready();
        MaxHP = 25; CurrentHP = 25; Attack = 12; Defense = 0; Speed = 110.0f;
        CollisionMask = 0; // Ignore wall collisions
    }

    protected override void ChasePlayer(double delta)
    {
        Vector2 direction = (Target.GlobalPosition - GlobalPosition).Normalized();
        Position += direction * Speed * (float)delta;
    }
}
```

**Boss** -- High HP, charge attack every 5 seconds:
```csharp
public partial class BossAI : BaseEnemy
{
    private float _chargeTimer = 5.0f;
    private bool _isCharging = false;
    private Vector2 _chargeDirection;

    public override void _Ready()
    {
        base._Ready();
        MaxHP = 200; CurrentHP = 200; Attack = 20; Defense = 8; Speed = 50.0f;
    }

    protected override void UpdateAI(double delta)
    {
        if (_isCharging) { /* charge logic */ return; }
        _chargeTimer -= (float)delta;
        if (_chargeTimer <= 0) { StartCharge(); return; }
        base.UpdateAI(delta);
    }
}
```

---

### Combat Manager

```csharp
using Godot;

public partial class CombatManager : Node
{
    public void ProcessAttack(int attackPower, BaseEnemy target)
    {
        if (target == null || !IsInstanceValid(target)) return;
        target.TakeDamage(attackPower);
    }

    public void ProcessEnemyAttack(int attackPower, PlayerController player)
    {
        if (player == null || !IsInstanceValid(player)) return;
        player.TakeDamage(attackPower);
    }

    public static int CalculateDamage(int attack, int defense)
    {
        return Mathf.Max(1, attack - defense);
    }
}
```

---

### Dungeon Generation and Game Scene

The `Game.cs` script ties everything together: generating the dungeon, rendering tiles, and spawning entities. See the project code for the full implementation which includes `RenderDungeon`, `SpawnPlayer`, `SpawnEnemies`, `SpawnItems`, and enemy type selection based on floor level.

## Summary
- The **PlayerController** handles movement, attacking toward the mouse, item pickup, and invincibility frames.
- **PlayerStats** holds HP, Attack, Defense, Speed, Gold, and Keys with damage and healing methods.
- **BaseEnemy** provides a template with detection, chase, attack, damage, and death behaviors.
- Four **enemy AI types** override the base behavior: Slime hops, Skeleton chases, Ghost ignores walls, Boss charges.
- The **CombatManager** centralizes attack processing and damage calculation.
- The **Game scene** coordinates dungeon generation, tile rendering, and entity spawning.

## Next Steps
In the next lesson, you will add level progression with difficulty scaling, the item and inventory system, and the dungeon generator with floor transitions.
