# Lesson 36: Enemy AI State Machines

## Learning Objectives
- Implement enemy AI using the same state machine system as the player
- Build Patrol, Chase, and Attack states for enemy behavior
- Understand hysteresis in detection to prevent state flickering
- Create patrol waypoint systems with random target selection
- Wire the enemy state machine into a CharacterBody2D
- Set up a complete scene with player and multiple enemies for testing

## Content

### Enemy States Overview

The enemy uses the same `IState` interface and `StateMachine` class but with different states:

| From | To | Condition |
|------|-----|-----------|
| Patrol | Chase | Player within detection range |
| Chase | Patrol | Player beyond 1.5x detection range |
| Chase | Attack | Player within attack range |
| Chase | Patrol | Player node invalid (destroyed) |
| Attack | Chase | Player beyond 1.2x attack range |
| Attack | Patrol | Player node invalid (destroyed) |

### PatrolState

Create `res://scripts/EnemyStates/PatrolState.cs`:

```csharp
using Godot;

public class EnemyPatrolState : IState
{
    private readonly Enemy _enemy;
    private readonly StateMachine _stateMachine;

    private Vector2 _patrolTarget;
    private float _waitTimer;
    private float _waitDuration = 1.5f;
    private bool _isWaiting;

    public EnemyPatrolState(Enemy enemy, StateMachine stateMachine)
    {
        _enemy = enemy;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _isWaiting = false;
        PickNewPatrolTarget();

        var sprite = _enemy.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1.0f, 0.2f, 0.2f, 1.0f); // Normal red
    }

    public void Exit() { }

    public void Update(double delta)
    {
        // Check for player in detection range
        if (_enemy.PlayerNode != null
            && GodotObject.IsInstanceValid(_enemy.PlayerNode))
        {
            float dist = _enemy.GlobalPosition.DistanceTo(
                _enemy.PlayerNode.GlobalPosition);
            if (dist <= _enemy.DetectionRange)
            {
                _stateMachine.TransitionTo("Chase");
                return;
            }
        }

        if (_isWaiting)
        {
            _waitTimer += (float)delta;
            if (_waitTimer >= _waitDuration)
            {
                _isWaiting = false;
                PickNewPatrolTarget();
            }
        }
    }

    public void PhysicsUpdate(double delta)
    {
        if (_isWaiting)
        {
            _enemy.Velocity = Vector2.Zero;
            _enemy.MoveAndSlide();
            return;
        }

        float dist = _enemy.GlobalPosition.DistanceTo(_patrolTarget);
        if (dist < 10.0f)
        {
            _isWaiting = true;
            _waitTimer = 0.0f;
            _enemy.Velocity = Vector2.Zero;
        }
        else
        {
            Vector2 dir = (_patrolTarget - _enemy.GlobalPosition).Normalized();
            _enemy.Velocity = dir * _enemy.PatrolSpeed;
        }

        _enemy.MoveAndSlide();
    }

    private void PickNewPatrolTarget()
    {
        float offsetX = (float)GD.RandRange(-150.0, 150.0);
        float offsetY = (float)GD.RandRange(-150.0, 150.0);
        _patrolTarget = _enemy.StartPosition + new Vector2(offsetX, offsetY);

        var viewport = _enemy.GetViewportRect().Size;
        _patrolTarget.X = Mathf.Clamp(_patrolTarget.X, 50, viewport.X - 50);
        _patrolTarget.Y = Mathf.Clamp(_patrolTarget.Y, 50, viewport.Y - 50);
    }
}
```

#### Key Concepts for Patrol

**Start position as patrol center** -- The enemy remembers where it spawned (`StartPosition`) and patrols around that area. Random offsets are clamped to the viewport.

**Arrival detection** -- When the enemy gets within 10 pixels of its target, it waits before picking a new target.

**Player detection happens in Update, not PhysicsUpdate** -- Detection is a gameplay decision, not a physics operation.

### ChaseState

Create `res://scripts/EnemyStates/ChaseState.cs`:

```csharp
using Godot;

public class EnemyChaseState : IState
{
    private readonly Enemy _enemy;
    private readonly StateMachine _stateMachine;

    public EnemyChaseState(Enemy enemy, StateMachine stateMachine)
    {
        _enemy = enemy;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        var sprite = _enemy.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1.0f, 0.6f, 0.0f, 1.0f); // Orange
    }

    public void Exit() { }

    public void Update(double delta)
    {
        if (_enemy.PlayerNode == null
            || !GodotObject.IsInstanceValid(_enemy.PlayerNode))
        {
            _stateMachine.TransitionTo("Patrol");
            return;
        }

        float dist = _enemy.GlobalPosition.DistanceTo(
            _enemy.PlayerNode.GlobalPosition);

        if (dist <= _enemy.AttackRange)
        {
            _stateMachine.TransitionTo("Attack");
            return;
        }

        // Lose interest if player gets far away
        if (dist > _enemy.DetectionRange * 1.5f)
        {
            _stateMachine.TransitionTo("Patrol");
        }
    }

    public void PhysicsUpdate(double delta)
    {
        if (_enemy.PlayerNode == null
            || !GodotObject.IsInstanceValid(_enemy.PlayerNode))
        {
            _enemy.Velocity = Vector2.Zero;
            _enemy.MoveAndSlide();
            return;
        }

        Vector2 dir = (_enemy.PlayerNode.GlobalPosition
            - _enemy.GlobalPosition).Normalized();
        _enemy.Velocity = dir * _enemy.ChaseSpeed;
        _enemy.MoveAndSlide();
    }
}
```

#### Key Concepts for Chase

**Hysteresis in detection**
```csharp
if (dist > _enemy.DetectionRange * 1.5f)
```
The enemy detects the player at `DetectionRange` (200) but only stops chasing at `DetectionRange * 1.5` (300). This prevents "flickering" between Patrol and Chase when the player is right at the detection boundary.

### AttackState

Create `res://scripts/EnemyStates/AttackState.cs`:

```csharp
using Godot;

public class EnemyAttackState : IState
{
    private readonly Enemy _enemy;
    private readonly StateMachine _stateMachine;

    private float _attackTimer;
    private float _attackCooldown = 0.8f;
    private bool _canAttack = true;

    public EnemyAttackState(Enemy enemy, StateMachine stateMachine)
    {
        _enemy = enemy;
        _stateMachine = stateMachine;
    }

    public void Enter()
    {
        _attackTimer = 0.0f;
        _canAttack = true;

        var sprite = _enemy.GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1.0f, 0.0f, 0.0f, 1.0f); // Bright red
    }

    public void Exit() { }

    public void Update(double delta)
    {
        if (_enemy.PlayerNode == null
            || !GodotObject.IsInstanceValid(_enemy.PlayerNode))
        {
            _stateMachine.TransitionTo("Patrol");
            return;
        }

        float dist = _enemy.GlobalPosition.DistanceTo(
            _enemy.PlayerNode.GlobalPosition);

        if (dist > _enemy.AttackRange * 1.2f)
        {
            _stateMachine.TransitionTo("Chase");
            return;
        }

        // Cooldown logic
        if (!_canAttack)
        {
            _attackTimer += (float)delta;
            if (_attackTimer >= _attackCooldown)
            {
                _canAttack = true;
                _attackTimer = 0.0f;
            }
        }

        if (_canAttack)
        {
            PerformAttack();
            _canAttack = false;
        }
    }

    public void PhysicsUpdate(double delta)
    {
        _enemy.Velocity = Vector2.Zero;
        _enemy.MoveAndSlide();
    }

    private void PerformAttack()
    {
        if (_enemy.PlayerNode.HasMethod("TakeDamage"))
        {
            _enemy.PlayerNode.Call("TakeDamage", _enemy.AttackDamage);

            // Scale pulse for visual feedback
            var tween = _enemy.CreateTween();
            tween.TweenProperty(_enemy, "scale",
                new Vector2(1.3f, 1.3f), 0.1f);
            tween.TweenProperty(_enemy, "scale",
                new Vector2(1.0f, 1.0f), 0.1f);
        }
    }
}
```

### Visual Color Feedback

Each enemy state changes color on `Enter()`:
- **Patrol**: Red `(1.0, 0.2, 0.2)`
- **Chase**: Orange `(1.0, 0.6, 0.0)`
- **Attack**: Bright red `(1.0, 0.0, 0.0)`

### Setting Up the Main Scene

1. Create a new scene with **Node2D** root. Name it `Main`.
2. Add a **ColorRect** child named `Background`: Size 1280 x 720, Color `(0.1, 0.1, 0.15, 1)`.
3. Instance the Player scene. Position: `(640, 360)`.
4. Instance the Enemy scene three times at different positions:
   - Enemy1: `(200, 200)`
   - Enemy2: `(1000, 500)`
   - Enemy3: `(300, 600)`
5. Add a **CanvasLayer** child named `UI`.
6. Add a **Label** to UI named `InstructionLabel`: text "WASD: Move | Space: Jump | Left Click: Attack"
7. Save as `res://scenes/Main.tscn`.

### Testing

Press **F5** and verify:
- WASD moves the player. The state label shows "Idle" when still, "Run" when moving.
- Space triggers the jump (scale animation + cyan color). Label shows "Jump".
- Left click triggers the attack (white flash + yellow hitbox). Label shows "Attack".
- Enemies patrol randomly. Their labels show "Patrol".
- Walking near an enemy causes it to chase (label: "Chase", color: orange).
- Getting very close to an enemy causes it to attack (label: "Attack", color: bright red).
- Moving away from a chasing enemy causes it to return to patrol.

### C# Concepts Summary

| Concept | Where Used | Description |
|---------|-----------|-------------|
| `interface` | IState | Defines a contract that all states must follow |
| `Dictionary<string, IState>` | StateMachine | Maps state names to state instances |
| `readonly` fields | All states | Prevents reassignment after construction |
| Constructor injection | All states | States receive dependencies through constructors |
| Null-conditional `?.` | StateMachine | Safe method calls on potentially null objects |
| `TryGetValue` | StateMachine | Safe dictionary lookup without exceptions |
| `CreateTween()` | JumpState, AttackState | Smooth property animation |
| `Area2D` creation in code | AttackState | Dynamic collision detection |
| `HasMethod()` + `Call()` | AttackState | Duck typing for damage system |
| `GodotObject.IsInstanceValid()` | Multiple | Check if a freed node is still valid |
| `GetFirstNodeInGroup()` | Enemy | Find player by group membership |
| `Mathf.Clamp()` | PatrolState | Keep values within bounds |
| `DistanceTo()` | Enemy states | Calculate distance between two points |

## Summary
- Enemy AI uses the same IState/StateMachine architecture as the player.
- Patrol state wanders randomly around a start position with wait-at-target behavior.
- Chase state pursues the player with hysteresis to prevent flickering at detection boundaries.
- Attack state deals damage on a cooldown and disengages when the player escapes.
- Visual color changes provide immediate feedback about which state each enemy is in.
- The state machine system is fully reusable -- any entity can use it by registering its own states.

## Next Steps
In the next module, you will learn game juice and polish techniques -- screen shake, hit stop, damage numbers, particles, and more -- that make games feel satisfying to play.
