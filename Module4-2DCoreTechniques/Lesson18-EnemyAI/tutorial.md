# Lesson 18: Enemy AI

## Overview

Enemies make games challenging and engaging. In this lesson, you will learn how to
create two fundamental AI behaviors: **patrol** (walking back and forth) and **chase**
(pursuing the player when detected). You will also learn about the state machine
pattern, which is the standard approach for organizing AI behavior.

---

## 18.1 AI Design Patterns for 2D Games

### The State Machine Approach

Most game AI can be modeled as a set of **states** with **transitions** between them:

```
                 player detected
  [Idle] -----> [Chase] -----> [Attack]
    ^              |               |
    |              v               |
    +------- [Patrol] <-----------+
                 player lost       attack done
```

Each state defines:
- **What the enemy does** (behavior)
- **When to switch** to another state (transition conditions)

For simple enemies, you can use an enum and a switch statement. For complex AI,
you would create a full state machine class.

### Simple State Machine with Enum

```csharp
public enum EnemyState
{
    Idle,
    Patrol,
    Chase,
    Attack
}

private EnemyState _currentState = EnemyState.Idle;

public override void _PhysicsProcess(double delta)
{
    switch (_currentState)
    {
        case EnemyState.Idle:
            ProcessIdle(delta);
            break;
        case EnemyState.Patrol:
            ProcessPatrol(delta);
            break;
        case EnemyState.Chase:
            ProcessChase(delta);
            break;
        case EnemyState.Attack:
            ProcessAttack(delta);
            break;
    }
}
```

---

## 18.2 Patrol AI: Back and Forth

The patrol pattern makes an enemy walk between two points (or a set distance from
its starting position), then turn around. This is the most basic enemy behavior.

### How It Works

1. Record the starting position when the enemy spawns
2. Move in one direction at a constant speed
3. When the enemy has traveled `PatrolDistance` from start, reverse direction
4. Also reverse when hitting a wall

### Implementation

```csharp
using Godot;

public partial class PatrolEnemy : CharacterBody2D
{
    [Export] public float Speed = 100.0f;
    [Export] public float PatrolDistance = 200.0f;
    [Export] public float Gravity = 980.0f;

    private Vector2 _startPosition;
    private int _direction = 1;  // 1 = right, -1 = left

    public override void _Ready()
    {
        _startPosition = Position;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Apply gravity
        if (!IsOnFloor())
            velocity.Y += Gravity * (float)delta;

        // Move horizontally
        velocity.X = _direction * Speed;

        // Reverse when we've gone far enough
        float distanceFromStart = Position.X - _startPosition.X;
        if (Mathf.Abs(distanceFromStart) > PatrolDistance)
        {
            _direction *= -1;
        }

        // Reverse on wall collision
        if (IsOnWall())
        {
            _direction *= -1;
        }

        Velocity = velocity;
        MoveAndSlide();
    }
}
```

### Key Points

- `_startPosition` is saved in `_Ready()` so we know the patrol center
- `_direction` is either 1 (right) or -1 (left), flipped by multiplying by -1
- We check distance from start to know when to turn around
- `IsOnWall()` handles the case where the enemy hits a wall before reaching the distance

---

## 18.3 Chase AI: Detect and Pursue

The chase pattern makes an enemy pursue the player when the player comes within
detection range. When the player is out of range, the enemy stops.

### How It Works

1. Find a reference to the player node (using groups)
2. Each frame, calculate the distance to the player
3. If within detection range, move toward the player
4. If outside detection range, stop (or return to patrol)

### Finding the Player with Groups

Groups are the recommended way to find specific nodes. The player adds itself to
the "player" group:

```csharp
// In Player._Ready():
AddToGroup("player");
```

Then any enemy can find the player:

```csharp
var player = GetTree().GetFirstNodeInGroup("player") as Node2D;
```

### Implementation

```csharp
using Godot;

public partial class ChaseEnemy : CharacterBody2D
{
    [Export] public float Speed = 80.0f;
    [Export] public float DetectionRange = 300.0f;
    [Export] public float Gravity = 980.0f;

    private Node2D _player;

    public override void _Ready()
    {
        // Find the player using groups
        _player = GetTree().GetFirstNodeInGroup("player") as Node2D;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_player == null) return;

        Vector2 velocity = Velocity;

        // Apply gravity
        if (!IsOnFloor())
            velocity.Y += Gravity * (float)delta;

        // Calculate distance to player
        float distance = Position.DistanceTo(_player.Position);

        if (distance < DetectionRange)
        {
            // Chase: move toward the player
            float direction = Mathf.Sign(_player.Position.X - Position.X);
            velocity.X = direction * Speed;
        }
        else
        {
            // Out of range: decelerate and stop
            velocity.X = Mathf.MoveToward(velocity.X, 0, Speed);
        }

        Velocity = velocity;
        MoveAndSlide();
    }
}
```

### Key Points

- `DistanceTo()` calculates the straight-line distance between two positions
- `Mathf.Sign()` returns -1, 0, or 1 based on the sign of the input value
- `Mathf.MoveToward()` gradually moves a value toward a target (smooth deceleration)
- We check for `_player == null` in case the player is destroyed

---

## 18.4 State Machine Concept

For enemies with multiple behaviors, a state machine keeps the code organized.
Here is a patrol enemy that also chases:

```csharp
using Godot;

public enum EnemyState
{
    Patrol,
    Chase,
    Idle
}

public partial class SmartEnemy : CharacterBody2D
{
    [Export] public float PatrolSpeed = 100.0f;
    [Export] public float ChaseSpeed = 150.0f;
    [Export] public float DetectionRange = 250.0f;
    [Export] public float LoseRange = 350.0f;
    [Export] public float PatrolDistance = 200.0f;
    [Export] public float Gravity = 980.0f;

    private EnemyState _state = EnemyState.Patrol;
    private Node2D _player;
    private Vector2 _startPosition;
    private int _patrolDirection = 1;

    public override void _Ready()
    {
        _startPosition = Position;
        _player = GetTree().GetFirstNodeInGroup("player") as Node2D;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Gravity
        if (!IsOnFloor())
            velocity.Y += Gravity * (float)delta;

        // State transitions
        UpdateState();

        // State behavior
        switch (_state)
        {
            case EnemyState.Patrol:
                velocity.X = _patrolDirection * PatrolSpeed;

                // Turn around at patrol bounds
                float dist = Position.X - _startPosition.X;
                if (Mathf.Abs(dist) > PatrolDistance || IsOnWall())
                    _patrolDirection *= -1;
                break;

            case EnemyState.Chase:
                if (_player != null)
                {
                    float dir = Mathf.Sign(_player.Position.X - Position.X);
                    velocity.X = dir * ChaseSpeed;
                }
                break;

            case EnemyState.Idle:
                velocity.X = Mathf.MoveToward(velocity.X, 0, PatrolSpeed);
                break;
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    private void UpdateState()
    {
        if (_player == null) return;

        float distance = Position.DistanceTo(_player.Position);

        switch (_state)
        {
            case EnemyState.Patrol:
                if (distance < DetectionRange)
                {
                    _state = EnemyState.Chase;
                    GD.Print("Enemy: Player detected! Chasing!");
                }
                break;

            case EnemyState.Chase:
                if (distance > LoseRange)
                {
                    _state = EnemyState.Patrol;
                    _startPosition = Position;  // Patrol from current position
                    GD.Print("Enemy: Lost the player. Returning to patrol.");
                }
                break;
        }
    }
}
```

### Detection Range vs Lose Range

Notice that `DetectionRange` (250) is smaller than `LoseRange` (350). This creates
**hysteresis**: the enemy starts chasing at 250px but does not stop until the player
is 350px away. Without this gap, the enemy would rapidly switch between chase and
patrol when the player is near the detection boundary (flickering behavior).

---

## 18.5 Using Groups to Find the Player

### Adding to a Group (Player Side)

```csharp
// In Player._Ready():
AddToGroup("player");
```

Or in the Godot editor:
1. Select the Player node
2. Click the **Node** tab (top right, next to Inspector)
3. Click **Groups**
4. Type "player" and click **Add**

### Finding from a Group (Enemy Side)

```csharp
// Get the first node in the "player" group
var player = GetTree().GetFirstNodeInGroup("player") as Node2D;

// Get ALL nodes in a group
var allPlayers = GetTree().GetNodesInGroup("player");
```

### Why Groups Instead of Direct References?

- Groups work even if the player is in a different scene
- Groups survive scene changes (if the player is in an autoload)
- Groups make it easy to support multiple players
- No hardcoded node paths that break when you reorganize the scene tree

---

## 18.6 Distance-Based Detection

### Basic Distance Check

```csharp
float distance = Position.DistanceTo(_player.Position);
if (distance < DetectionRange)
{
    // Player is within range
}
```

### Direction to Player

```csharp
// Get the direction vector from enemy to player
Vector2 directionToPlayer = (_player.Position - Position).Normalized();

// Or just get the horizontal direction sign
float horizontalDirection = Mathf.Sign(_player.Position.X - Position.X);
```

### Using Area2D for Detection (Alternative)

Instead of calculating distance every frame, you can use an Area2D as a detection
radius:

```
ChaseEnemy (CharacterBody2D)
  +-- CollisionShape2D
  +-- ColorRect
  +-- DetectionZone (Area2D)
        +-- CollisionShape2D (CircleShape2D, radius = 200)
```

```csharp
private bool _playerInRange = false;

public override void _Ready()
{
    var detectionZone = GetNode<Area2D>("DetectionZone");
    detectionZone.BodyEntered += OnDetectionBodyEntered;
    detectionZone.BodyExited += OnDetectionBodyExited;
}

private void OnDetectionBodyEntered(Node2D body)
{
    if (body.IsInGroup("player"))
        _playerInRange = true;
}

private void OnDetectionBodyExited(Node2D body)
{
    if (body.IsInGroup("player"))
        _playerInRange = false;
}
```

Both approaches work. Distance checks are simpler for basic cases; Area2D is better
when you need precise shape-based detection (circles, cones, etc.).

---

## 18.7 RayCast2D for Line of Sight

Distance-based detection tells you how far the player is, but it cannot tell you
whether a wall is blocking the view. A **RayCast2D** solves this problem. Think of
it as a laser beam that shoots from a point in a straight line and reports what it
hits first. If the ray hits the player, the enemy has a clear line of sight. If it
hits a wall or obstacle instead, something is blocking the view.

### Common Uses for RayCast2D

- **Line of sight**: Can the enemy actually see the player, or is a wall in the way?
- **Ground detection**: Is there ground ahead of the enemy, or is it at a ledge?
- **Wall detection**: Is there a wall in front of the enemy?
- **Bullet hit detection**: What does a projectile hit first along its path?

### Setting Up in the Editor

1. Add a **RayCast2D** as a child of the enemy node
2. Set **Target Position** (e.g., `Vector2(200, 0)` for 200px to the right)
3. Set **Collision Mask** to the layer(s) you want the ray to detect (e.g., the player's layer)
4. Make sure the RayCast2D is **enabled** (it is enabled by default)

### Line-of-Sight Implementation

```csharp
// RayCast2D detects what is in a straight line from a point
// Use cases: line of sight, ground detection, wall checks

// Setup in editor:
// 1. Add RayCast2D as child of enemy
// 2. Set Target Position (e.g., Vector2(200, 0) for 200px to the right)
// 3. Set Collision Mask to the player's layer
// 4. Enable the raycast

public partial class SightEnemy : CharacterBody2D
{
    private RayCast2D _sightRay;

    public override void _Ready()
    {
        _sightRay = GetNode<RayCast2D>("SightRay");
    }

    public override void _PhysicsProcess(double delta)
    {
        // Point the ray toward the player
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        if (player == null) return;

        Vector2 dirToPlayer = (player.GlobalPosition - GlobalPosition).Normalized();
        _sightRay.TargetPosition = dirToPlayer * 300; // 300px range

        // Force update to get current results
        _sightRay.ForceRaycastUpdate();

        if (_sightRay.IsColliding())
        {
            var collider = _sightRay.GetCollider();
            if (collider is CharacterBody2D body && body.IsInGroup("Player"))
            {
                // Can see the player -- chase!
                ChasePlayer(player, delta);
            }
            else
            {
                // Wall or obstacle blocking view -- patrol
                Patrol(delta);
            }
        }
    }
}
```

### How This Works

1. Each physics frame, the ray is pointed from the enemy toward the player's position.
2. `ForceRaycastUpdate()` ensures the ray recalculates immediately (by default, rays
   update once per physics frame, but we changed the target this frame so we force it).
3. `IsColliding()` returns `true` if the ray hit something.
4. `GetCollider()` returns the first object the ray hit. If that object is the player,
   the enemy has a clear line of sight. If it is anything else (a wall, a platform),
   the player is hidden behind it.

### Ground Detection for Platformer AI

A common use of RayCast2D for patrol enemies is **edge detection**. Add a downward-facing
RayCast2D at the front of the enemy. When the ray stops colliding, the enemy is at
a ledge and should turn around instead of walking off the edge.

```csharp
// Ground check raycast (useful for edge detection in patrol AI)
// Add RayCast2D pointing downward at the front of the enemy
// If it stops colliding, the enemy is at a ledge -- turn around

private RayCast2D _groundCheck;

public override void _PhysicsProcess(double delta)
{
    if (!_groundCheck.IsColliding())
    {
        // No ground ahead -- turn around
        _direction *= -1;
    }
}
```

For this to work, position the RayCast2D slightly ahead of the enemy (e.g., at
`Vector2(20, 0)`) and set its Target Position to point downward (e.g., `Vector2(0, 30)`).
When the enemy flips direction, flip the RayCast2D position as well (or use `Scale.X = -1`
on the enemy to mirror all children).

### RayCast2D vs Area2D

| Feature | RayCast2D | Area2D |
|---------|-----------|--------|
| Shape | Straight line (point to point) | Any shape (circle, rectangle, polygon) |
| Best for | Line of sight, ground checks | Radius-based detection zones |
| Reports | First object hit along the line | All objects inside the area |
| Performance | Very fast (single line test) | Slightly heavier (shape overlap test) |

Use **RayCast2D** when you need to know what is directly in front of, below, or
between two points. Use **Area2D** when you need to detect everything within a
radius or region regardless of what is between them.

---

## Summary

Key takeaways:

1. **Patrol AI**: Save start position, move in one direction, reverse at distance
   or wall
2. **Chase AI**: Find player with groups, calculate distance, move toward if in range
3. **State machine**: Use an enum + switch to organize multiple behaviors
4. **Groups**: Tag nodes for easy lookup without hardcoded paths
5. **Hysteresis**: Use different detect/lose ranges to prevent flickering
6. **Distance-based detection**: Simple and effective for most 2D games
7. **Area2D detection**: Alternative for shape-based trigger zones
8. **RayCast2D**: Detects what is in a straight line -- use for line of sight and ground checks
9. Use RayCast2D for directional checks, Area2D for radius-based detection

Next up: Lesson 19 -- UI System.
