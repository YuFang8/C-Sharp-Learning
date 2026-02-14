# Lesson 38: Particle Systems, Visual Feedback, and Tweens

## Learning Objectives
- Master the Godot Tween system for smooth property animations
- Build floating damage numbers that fade and disappear
- Implement squash and stretch for responsive character movement
- Create flash-on-hit effects using color and modulate
- Use CpuParticles2D for impact and explosion particle effects
- Implement knockback mechanics with velocity decay

## Content

### Tweens for Smooth Movement

Godot's Tween system animates property changes over time. This is essential for smooth, polished effects.

#### Creating a Tween

```csharp
var tween = CreateTween();
tween.TweenProperty(this, "position",
    new Vector2(100, 200), 0.5f);
```

This moves the node's position to (100, 200) over 0.5 seconds.

#### Chaining Tweens (Sequential)

```csharp
var tween = CreateTween();
// First: scale up over 0.1 seconds
tween.TweenProperty(this, "scale",
    new Vector2(1.3f, 1.3f), 0.1f);
// Then: scale back to normal over 0.1 seconds
tween.TweenProperty(this, "scale",
    Vector2.One, 0.1f);
```

By default, tweens play in sequence. The second tween starts after the first finishes.

#### Parallel Tweens

```csharp
var tween = CreateTween();
tween.SetParallel(true);
// These run simultaneously:
tween.TweenProperty(this, "scale",
    new Vector2(0.1f, 0.1f), 0.5f);
tween.TweenProperty(this, "modulate",
    new Color(1, 0, 0, 0), 0.5f);
```

`SetParallel(true)` makes all subsequent tween calls run at the same time.

#### Easing

```csharp
tween.TweenProperty(this, "position", target, 0.5f)
    .SetEase(Tween.EaseType.Out)
    .SetTrans(Tween.TransitionType.Cubic);
```

**Ease types:**
- `EaseType.In` -- Starts slow, ends fast
- `EaseType.Out` -- Starts fast, ends slow (most natural for movement)
- `EaseType.InOut` -- Slow start and end, fast in the middle

**Transition types:**
- `TransitionType.Linear` -- Constant speed
- `TransitionType.Cubic` -- Smooth curve (most common)
- `TransitionType.Bounce` -- Bouncy effect
- `TransitionType.Elastic` -- Spring effect

#### Tween Callbacks

```csharp
tween.TweenCallback(Callable.From(() =>
{
    GD.Print("Tween finished!");
    QueueFree();
}));
```

`TweenCallback` runs a function when the tween reaches that point.

### Damage Numbers

Floating damage numbers show the player exactly how much damage they dealt.

Create `res://scripts/DamageNumber.cs`:

```csharp
using Godot;

public partial class DamageNumber : Node2D
{
    private Label _label;
    private float _lifetime = 0.8f;
    private int _damage;
    private Color _color = new Color(1, 1, 1, 1);

    public static void Spawn(Node parent, Vector2 position,
        int damage, Color color)
    {
        var dmgNum = new DamageNumber();
        dmgNum.GlobalPosition = position;
        dmgNum._damage = damage;
        dmgNum._color = color;
        parent.AddChild(dmgNum);
    }

    public override void _Ready()
    {
        _label = new Label();
        _label.Text = _damage.ToString();
        _label.AddThemeColorOverride("font_color", _color);
        _label.AddThemeFontSizeOverride("font_size", 20);
        _label.HorizontalAlignment = HorizontalAlignment.Center;
        _label.Position = new Vector2(-20, -15);
        AddChild(_label);

        // Random horizontal offset
        float offsetX = (float)GD.RandRange(-15.0, 15.0);
        Position += new Vector2(offsetX, 0);

        // Float up and fade out
        var tween = CreateTween();
        tween.SetParallel(true);
        tween.TweenProperty(this, "position",
            Position + new Vector2(0, -50), _lifetime)
            .SetEase(Tween.EaseType.Out)
            .SetTrans(Tween.TransitionType.Cubic);
        tween.TweenProperty(this, "modulate",
            new Color(1, 1, 1, 0), _lifetime)
            .SetEase(Tween.EaseType.In);

        // Auto-destroy
        tween.SetParallel(false);
        tween.TweenCallback(Callable.From(QueueFree));
    }
}
```

#### Key Concepts

**Static factory method** -- `Spawn()` creates and configures the damage number. Callers just call `DamageNumber.Spawn(GetTree().Root, hitPosition, 25, Colors.Yellow);`.

**Random offset for variety** -- Each damage number appears at a slightly different horizontal position to prevent overlapping.

**Parallel float + fade** -- The number moves up (position tween) and fades out (modulate alpha) simultaneously.

### Squash and Stretch

Squash and stretch is a classic animation principle. Objects compress when landing and stretch when moving quickly.

```csharp
private bool _wasMoving = false;

public override void _PhysicsProcess(double delta)
{
    Vector2 direction = Input.GetVector(
        "move_left", "move_right", "move_up", "move_down");
    Velocity = direction * Speed;
    MoveAndSlide();

    bool isMoving = direction != Vector2.Zero;

    if (isMoving && !_wasMoving)
    {
        // Started moving: stretch
        ApplySquashStretch(0.85f, 1.15f);
    }
    else if (!isMoving && _wasMoving)
    {
        // Stopped moving: squash
        ApplySquashStretch(1.15f, 0.85f);
    }

    _wasMoving = isMoving;
}

private void ApplySquashStretch(float scaleX, float scaleY)
{
    var tween = CreateTween();
    tween.TweenProperty(this, "scale",
        new Vector2(scaleX, scaleY), 0.08f);
    tween.TweenProperty(this, "scale",
        Vector2.One, 0.08f);
}
```

**Brief duration (0.08s)** -- The squash/stretch happens so fast the player barely sees it consciously, but it makes the character feel alive.

### Flash Effect on Hit

```csharp
private void FlashWhite(float duration)
{
    var sprite = GetNode<ColorRect>("Sprite");
    var originalColor = sprite.Color;

    sprite.Color = new Color(1, 1, 1, 1); // White

    GetTree().CreateTimer(duration).Timeout += () =>
    {
        if (IsInstanceValid(this))
            sprite.Color = originalColor;
    };
}
```

**`IsInstanceValid(this)` check** -- If the character is destroyed during the flash, the timer callback would try to access a freed node. The validity check prevents this crash.

### Particle Effects Using CpuParticles2D

Create `res://scripts/ParticleSpawner.cs`:

```csharp
using Godot;

public static class ParticleSpawner
{
    public static void SpawnHitEffect(Node parent,
        Vector2 position, Color color)
    {
        var particles = new CpuParticles2D();
        particles.Position = position;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Explosiveness = 1.0f;
        particles.Amount = 12;
        particles.Lifetime = 0.3f;
        particles.Direction = new Vector2(0, -1);
        particles.Spread = 180.0f;
        particles.InitialVelocityMin = 80.0f;
        particles.InitialVelocityMax = 150.0f;
        particles.Gravity = new Vector2(0, 200);
        particles.ScaleAmountMin = 2.0f;
        particles.ScaleAmountMax = 4.0f;
        particles.Color = color;

        parent.AddChild(particles);
        AutoCleanup(particles, 1.0f);
    }

    public static void SpawnExplosion(Node parent,
        Vector2 position, Color color)
    {
        var particles = new CpuParticles2D();
        particles.Position = position;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Explosiveness = 0.9f;
        particles.Amount = 24;
        particles.Lifetime = 0.5f;
        particles.Direction = new Vector2(0, -1);
        particles.Spread = 180.0f;
        particles.InitialVelocityMin = 100.0f;
        particles.InitialVelocityMax = 250.0f;
        particles.Gravity = new Vector2(0, 300);
        particles.ScaleAmountMin = 3.0f;
        particles.ScaleAmountMax = 6.0f;
        particles.Color = color;

        parent.AddChild(particles);
        AutoCleanup(particles, 1.5f);
    }

    private static void AutoCleanup(CpuParticles2D particles, float delay)
    {
        var timer = new Timer();
        timer.WaitTime = delay;
        timer.OneShot = true;
        timer.ProcessMode = Node.ProcessModeEnum.Always;
        timer.Timeout += () =>
        {
            if (GodotObject.IsInstanceValid(particles))
                particles.QueueFree();
        };
        particles.AddChild(timer);
        timer.Start();
    }
}
```

#### Key CpuParticles2D Properties

| Property | Description | Typical Value |
|----------|-------------|---------------|
| `OneShot` | Emit once, then stop | `true` for effects |
| `Explosiveness` | 1.0 = all at once, 0.0 = over lifetime | 0.8-1.0 for bursts |
| `Amount` | Number of particles | 8-24 |
| `Lifetime` | How long each particle lives | 0.2-0.5 seconds |
| `Direction` | Base direction of emission | (0, -1) for upward |
| `Spread` | Spread angle in degrees | 180 for omnidirectional |
| `InitialVelocityMin/Max` | Speed range of particles | 50-250 |
| `Gravity` | Gravity affecting particles | (0, 200) for falling |
| `ScaleAmountMin/Max` | Size range of particles | 2-6 |
| `Color` | Particle color | Match the game element |

#### Auto-Cleanup Pattern

Particles need to be removed after they finish. `ProcessMode.Always` on the cleanup timer ensures it runs even during hit stop.

### Knockback

Knockback pushes an enemy away from the damage source on hit.

```csharp
private Vector2 _knockbackVelocity = Vector2.Zero;

public override void _PhysicsProcess(double delta)
{
    // Apply knockback (decays over time)
    if (_knockbackVelocity.Length() > 5.0f)
    {
        _knockbackVelocity = _knockbackVelocity.Lerp(Vector2.Zero, 0.15f);
        Velocity = _knockbackVelocity;
        MoveAndSlide();
        return; // Skip normal movement during knockback
    }

    // Normal chase behavior...
}

public void TakeDamage(int damage)
{
    Health -= damage;

    // Calculate knockback direction (away from player)
    if (_player != null && IsInstanceValid(_player))
    {
        Vector2 knockbackDir = (GlobalPosition - _player.GlobalPosition).Normalized();
        _knockbackVelocity = knockbackDir * 300.0f;
    }
}
```

**Velocity decay with Lerp** -- `Lerp` smoothly moves the knockback velocity toward zero. The `0.15f` factor means 15% of the remaining distance is covered each physics frame.

## Summary
- Tweens animate properties smoothly over time with support for chaining, parallel execution, easing, and callbacks.
- Damage numbers use a static factory method with parallel position and fade tweens.
- Squash and stretch applies brief scale distortion on movement start/stop for organic feel.
- Flash-on-hit changes sprite color briefly with an IsInstanceValid safety check.
- CpuParticles2D creates burst particle effects with auto-cleanup timers.
- Knockback uses Lerp for smooth velocity decay, overriding normal movement temporarily.

## Next Steps
In the next lesson, you will learn how to combine all juice effects into a complete system, set up the game scenes, and apply final polish techniques for a satisfying, professional-feeling game.
