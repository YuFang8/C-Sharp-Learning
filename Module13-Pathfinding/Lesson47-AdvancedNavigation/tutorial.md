# Lesson 47: Advanced Navigation

## Learning Objectives
- Implement steering behaviors: seek, flee, arrive, and wander
- Build obstacle avoidance using raycasts
- Create enemy behavior patterns: chaser, patrol, and flanker
- Use debug drawing to visualize navigation paths
- Combine pathfinding with steering for natural-looking movement
- Set up the complete pathfinding demo project

## Content

### Steering Behaviors

Steering behaviors produce natural-looking movement. Instead of rigidly following waypoints, characters accelerate, decelerate, and smoothly adjust their direction.

#### The Steering Model

Craig Reynolds defined steering behaviors in 1999. The core idea is simple:

```
steering force = desired velocity - current velocity
```

The character has a **desired velocity** (where it wants to go) and a **current velocity** (where it is actually going). The difference is the **steering force** that adjusts movement.

#### Seek

**Seek** steers toward a target at maximum speed:

```csharp
public Vector2 Seek(Vector2 targetPosition)
{
    Vector2 desired = (targetPosition - GlobalPosition).Normalized() * MaxSpeed;
    Vector2 steering = desired - _velocity;

    // Limit steering force
    if (steering.Length() > MaxForce)
    {
        steering = steering.Normalized() * MaxForce;
    }

    return steering;
}
```

#### Flee

**Flee** is the opposite of seek -- steer away from a target:

```csharp
public Vector2 Flee(Vector2 threatPosition)
{
    Vector2 desired = (GlobalPosition - threatPosition).Normalized() * MaxSpeed;
    Vector2 steering = desired - _velocity;

    if (steering.Length() > MaxForce)
    {
        steering = steering.Normalized() * MaxForce;
    }

    return steering;
}
```

#### Arrive

**Arrive** is like seek, but the character slows down as it approaches the target:

```csharp
public Vector2 Arrive(Vector2 targetPosition, float slowingRadius = 100.0f)
{
    Vector2 toTarget = targetPosition - GlobalPosition;
    float distance = toTarget.Length();

    if (distance < 1.0f)
        return -_velocity; // Stop

    float desiredSpeed;
    if (distance < slowingRadius)
    {
        // Slow down proportionally
        desiredSpeed = MaxSpeed * (distance / slowingRadius);
    }
    else
    {
        desiredSpeed = MaxSpeed;
    }

    Vector2 desired = toTarget.Normalized() * desiredSpeed;
    Vector2 steering = desired - _velocity;

    if (steering.Length() > MaxForce)
    {
        steering = steering.Normalized() * MaxForce;
    }

    return steering;
}
```

#### Wander

**Wander** creates a natural-looking random walk. The technique projects a circle in front of the character and picks a random point on that circle:

```csharp
private float _wanderAngle = 0.0f;
private RandomNumberGenerator _rng = new RandomNumberGenerator();

public Vector2 Wander(float circleDistance = 80.0f, float circleRadius = 40.0f,
                       float angleChange = 0.5f)
{
    // Slightly adjust the wander angle each frame
    _wanderAngle += _rng.RandfRange(-angleChange, angleChange);

    // Project a circle in front of the character
    Vector2 circleCenter = _velocity.Length() > 0.01f
        ? _velocity.Normalized() * circleDistance
        : Vector2.Right * circleDistance;

    // Pick a point on the circle
    Vector2 displacement = new Vector2(
        Mathf.Cos(_wanderAngle) * circleRadius,
        Mathf.Sin(_wanderAngle) * circleRadius
    );

    Vector2 wanderForce = circleCenter + displacement;

    return wanderForce.Normalized() * MaxForce;
}
```

#### Combining Steering Forces

You can combine multiple steering behaviors by adding their forces together with weights:

```csharp
public override void _PhysicsProcess(double delta)
{
    Vector2 steering = Vector2.Zero;

    // Combine behaviors with weights
    steering += Seek(targetPosition) * 1.0f;
    steering += AvoidObstacles() * 2.0f; // Higher weight = higher priority

    // Apply steering to velocity
    _velocity += steering;

    // Limit to max speed
    if (_velocity.Length() > MaxSpeed)
    {
        _velocity = _velocity.Normalized() * MaxSpeed;
    }

    Velocity = _velocity;
    MoveAndSlide();
}
```

---

### Obstacle Avoidance

Obstacle avoidance uses raycasts to detect walls ahead and steer away from them:

```csharp
public Vector2 AvoidObstacles(float rayLength = 100.0f)
{
    if (_velocity.Length() < 0.1f)
        return Vector2.Zero;

    Vector2 ahead = _velocity.Normalized();

    // Cast rays in three directions: ahead, slightly left, slightly right
    var spaceState = GetWorld2D().DirectSpaceState;

    Vector2[] rayDirections = new Vector2[]
    {
        ahead,
        ahead.Rotated(Mathf.DegToRad(-30)),
        ahead.Rotated(Mathf.DegToRad(30)),
    };

    Vector2 avoidForce = Vector2.Zero;

    foreach (var dir in rayDirections)
    {
        var query = PhysicsRayQueryParameters2D.Create(
            GlobalPosition,
            GlobalPosition + dir * rayLength
        );
        query.CollideWithAreas = false;
        query.CollideWithBodies = true;

        var result = spaceState.IntersectRay(query);
        if (result.Count > 0)
        {
            Vector2 hitPoint = (Vector2)result["position"];
            Vector2 hitNormal = (Vector2)result["normal"];
            float distance = GlobalPosition.DistanceTo(hitPoint);

            // Stronger avoidance when closer to obstacle
            float strength = 1.0f - (distance / rayLength);
            avoidForce += hitNormal * strength * MaxForce;
        }
    }

    return avoidForce;
}
```

---

### Enemy Behavior Patterns

#### Chaser Enemy

The chaser always moves directly toward the player:

```csharp
// Continuously updates target to player position
// Uses NavigationAgent2D for path around obstacles
// Simple and aggressive -- always heading for the player
```

#### Patrol Enemy

The patrol enemy walks between preset waypoints. When the player gets close, it switches to chase mode:

```csharp
private enum PatrolState
{
    Patrolling,
    Chasing,
    Returning,
}

// In Patrolling state: move between waypoints in sequence
// When player enters detection range: switch to Chasing
// When player leaves detection range: switch to Returning
// In Returning: navigate back to last waypoint, then resume patrol
```

#### Flanker Enemy

The flanker does not go directly for the player. Instead, it calculates a position behind the player and navigates there:

```csharp
private Vector2 GetFlankPosition(Node2D player)
{
    // Calculate position behind the player (opposite of player's facing direction)
    Vector2 playerVelocity = Vector2.Zero;
    if (player is CharacterBody2D body)
    {
        playerVelocity = body.Velocity;
    }

    Vector2 behindDirection;
    if (playerVelocity.Length() > 10.0f)
    {
        // Go behind the player's movement direction
        behindDirection = -playerVelocity.Normalized();
    }
    else
    {
        // If player is stationary, flank from the opposite side
        behindDirection = (GlobalPosition - player.GlobalPosition).Normalized();
    }

    return player.GlobalPosition + behindDirection * FlankDistance;
}
```

---

### Debug Drawing

Visualizing navigation paths is essential for debugging. You can toggle debug drawing to see the paths enemies are following:

```csharp
public partial class DebugDraw : Node2D
{
    public static DebugDraw Instance { get; private set; }

    private List<(Vector2[] points, Color color)> _lines = new();
    private List<(Vector2 position, float radius, Color color)> _circles = new();
    private bool _enabled = false;

    public override void _Ready()
    {
        Instance = this;
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("toggle_debug"))
        {
            _enabled = !_enabled;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        if (!_enabled)
        {
            _lines.Clear();
            _circles.Clear();
            return;
        }

        foreach (var line in _lines)
        {
            for (int i = 0; i < line.points.Length - 1; i++)
            {
                DrawLine(line.points[i], line.points[i + 1], line.color, 2.0f);
            }
        }

        foreach (var circle in _circles)
        {
            DrawArc(circle.position, circle.radius, 0, Mathf.Tau, 32,
                     circle.color, 1.0f);
        }

        _lines.Clear();
        _circles.Clear();
    }

    public void AddPath(Vector2[] points, Color color)
    {
        if (_enabled)
            _lines.Add((points, color));
    }

    public void AddCircle(Vector2 position, float radius, Color color)
    {
        if (_enabled)
            _circles.Add((position, radius, color));
    }
}
```

---

### Building the Project

#### Project Structure

```
Module13-Pathfinding/
  project/
    project.godot
    PathfindingDemo.csproj
    scenes/
      Main.tscn
      Player.tscn
      EnemyChaser.tscn
      EnemyPatrol.tscn
      EnemyFlanker.tscn
    scripts/
      Player.cs
      EnemyChaser.cs
      EnemyPatrol.cs
      EnemyFlanker.cs
      GameManager.cs
      DebugDraw.cs
```

#### Scene Setup

**Main.tscn** contains:
- A `Node2D` root with the `GameManager` script
- A `NavigationRegion2D` with the walkable area defined
- Wall obstacles as `StaticBody2D` nodes with `ColorRect` visuals
- The player instance
- Enemy instances (one of each type)
- A `DebugDraw` node for path visualization

**Player.tscn** contains:
- `CharacterBody2D` root with the `Player` script
- `ColorRect` for the visual (blue square)
- `CollisionShape2D` with `RectangleShape2D`

**Enemy scenes** each contain:
- `CharacterBody2D` root with the respective enemy script
- `ColorRect` for the visual (different colors per enemy type)
- `CollisionShape2D` with `RectangleShape2D`
- `NavigationAgent2D` for pathfinding

#### Input Map Configuration

Set up these input actions in Project Settings:
- `move_left`: A key
- `move_right`: D key
- `move_up`: W key
- `move_down`: S key
- `toggle_debug`: F1 key

## Summary
- Steering behaviors (seek, flee, arrive, wander) create natural-looking character movement.
- Obstacle avoidance uses raycasts to detect and steer around walls.
- Combining pathfinding with steering gives you both global route planning and local smooth movement.
- Enemy behavior patterns (chaser, patrol, flanker) demonstrate different AI strategies.
- Debug visualization with custom draw calls helps tune navigation behavior.
- The complete project showcases three distinct enemy types navigating a world with obstacles.

## Next Steps
You have completed Module 13. Continue to the next module to learn about additional game development topics, building on the pathfinding and navigation concepts covered here.
