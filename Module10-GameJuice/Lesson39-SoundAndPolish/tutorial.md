# Lesson 39: Sound Effects, Music, and Final Polish

## Learning Objectives
- Combine all juice effects into a unified, layered TakeDamage system
- Understand the before-vs-after impact of game juice
- Set up complete game scenes with all polish systems integrated
- Learn when to use each effect type and how to scale intensity
- Review all C# concepts used across the game juice module

## Content

### Combining Everything -- The Complete TakeDamage

Here is the complete `TakeDamage()` method in the enemy, showing how all juice effects layer together:

```csharp
public void TakeDamage(int damage)
{
    Health -= damage;

    // 1. DAMAGE NUMBER -- Shows exact damage dealt
    DamageNumber.Spawn(GetTree().Root,
        GlobalPosition + new Vector2(0, -20),
        damage, new Color(1, 1, 0.3f));

    // 2. HIT FLASH -- Brief white flash on the sprite
    FlashColor(new Color(1, 1, 1, 1), 0.1f);

    // 3. HIT STOP -- Brief game freeze for impact
    HitStop.Instance?.Freeze(0.04f, 0.05f);

    // 4. PARTICLES -- Burst of colored particles
    ParticleSpawner.SpawnHitEffect(GetTree().Root,
        GlobalPosition, new Color(1, 0.5f, 0.2f));

    // 5. SCREEN SHAKE -- Camera jiggles
    var camera = GetTree().GetFirstNodeInGroup("Player")
        ?.GetNode<ScreenShake>("Camera2D");
    camera?.Shake(0.2f, 0.15f);

    // 6. KNOCKBACK -- Push enemy away from player
    if (_player != null && IsInstanceValid(_player))
    {
        Vector2 dir = (GlobalPosition - _player.GlobalPosition).Normalized();
        _knockbackVelocity = dir * 300.0f;
    }

    // 7. SCALE PUNCH -- Brief grow/shrink
    var tween = CreateTween();
    tween.TweenProperty(this, "scale", new Vector2(1.3f, 1.3f), 0.05f);
    tween.TweenProperty(this, "scale", Vector2.One, 0.1f);

    if (Health <= 0) Die();
}
```

### The Juice Comparison

| Effect | Without Juice | With Juice |
|--------|--------------|------------|
| Hit visual | Nothing | White flash + particles + damage number |
| Hit feel | None | Hit stop (game freezes 0.04s) |
| Hit motion | None | Knockback + scale punch + screen shake |
| Death visual | Enemy disappears | Explosion particles + big screen shake |
| Death feel | None | Long hit stop (0.08s) |
| Shooting | Bullet appears | Muzzle flash + recoil + scale punch |
| Movement | Moves/stops | Squash on stop, stretch on start |

Every single one of these effects is small (0.03-0.3 seconds). But together, they transform the game from flat and unresponsive to punchy and satisfying.

### Sound Effect Integration

While this project uses placeholder `GD.Print("[Audio]")` calls, here is how you would integrate real audio:

```csharp
// Load audio resources
private AudioStreamPlayer2D _hitSound;

public override void _Ready()
{
    _hitSound = new AudioStreamPlayer2D();
    _hitSound.Stream = GD.Load<AudioStream>("res://audio/hit.wav");
    _hitSound.PitchScale = 1.0f;
    AddChild(_hitSound);
}

// Play with random pitch variation for variety
public void PlayHitSound()
{
    _hitSound.PitchScale = (float)GD.RandRange(0.9, 1.1);
    _hitSound.Play();
}
```

**Random pitch variation** -- Playing the same sound at slightly different pitches (0.9-1.1x) prevents repetitive audio when the same effect triggers rapidly.

### 2D Lighting

2D Lighting adds atmosphere and visual depth to your game. Godot provides several nodes for this: **CanvasModulate**, **PointLight2D**, **DirectionalLight2D**, and **LightOccluder2D**.

#### CanvasModulate -- Ambient Darkness

Add a **CanvasModulate** node to your scene and set its `Color` to a dark value like `Color(0.15, 0.15, 0.2, 1.0)`. This darkens the entire scene, creating a base level of darkness. Lights added to the scene will then illuminate specific areas.

#### PointLight2D -- Torch, Lantern, Campfire

A PointLight2D illuminates areas around a single point, like a torch or lantern.

Create `res://scripts/TorchLight.cs`:

```csharp
// PointLight2D -- a light source at a position (torch, lantern, campfire)
public partial class TorchLight : PointLight2D
{
    private float _flickerTimer = 0;

    public override void _Ready()
    {
        // Basic setup (can also be done in editor)
        Texture = GD.Load<Texture2D>("res://icon.svg"); // any white texture works
        TextureScale = 3.0f;
        Color = new Color(1.0f, 0.8f, 0.4f); // warm orange
        Energy = 1.0f;

        // Enable shadows (optional, more expensive)
        ShadowEnabled = true;
    }

    public override void _Process(double delta)
    {
        // Flicker effect
        _flickerTimer += (float)delta * 10;
        Energy = 0.9f + (float)Math.Sin(_flickerTimer) * 0.1f;
    }
}
```

#### Player Light (Torch / Flashlight)

Add a PointLight2D as a child of the Player node. The light moves with the player automatically.

```csharp
// For a flashlight that follows the mouse:
public override void _Process(double delta)
{
    var light = GetNode<PointLight2D>("Flashlight");
    Vector2 mouseDir = (GetGlobalMousePosition() - GlobalPosition).Normalized();
    light.Rotation = mouseDir.Angle();
}
```

#### LightOccluder2D -- Shadows

LightOccluder2D blocks light and creates shadows behind obstacles. Set up the scene tree like this:

```
# Scene tree for shadows:
Wall (StaticBody2D)
  CollisionShape2D
  ColorRect
  LightOccluder2D
    OccluderPolygon2D (draw the shape matching the wall)
```

```csharp
// LightOccluder2D blocks light and creates shadows
// 1. Add LightOccluder2D as child of wall/obstacle nodes
// 2. Draw the OccluderPolygon2D to match the obstacle shape
// 3. PointLight2D with ShadowEnabled = true will cast shadows
```

#### Key Concepts

- **CanvasModulate** sets the base darkness level for the entire scene.
- **PointLight2D** illuminates areas around a point (radius-based).
- **DirectionalLight2D** illuminates in a direction (like sunlight).
- **LightOccluder2D** blocks light to create shadows.
- **Energy** controls brightness; **TextureScale** controls light size.
- **Tip**: Use subtle lighting for atmosphere. Not every game needs a full lighting system -- even a simple CanvasModulate with one or two PointLight2D nodes can dramatically improve the mood.

### Setting Up the Main Scene

1. Create a new scene with **Node2D** root. Name it `Main`.
2. Add a **Node** child named `HitStop`. Attach `res://scripts/HitStop.cs`.
3. Add a **ColorRect** child named `Background`: Size 1280 x 720, Color `(0.08, 0.08, 0.12, 1)`.
4. Instance the Player scene. Position: `(640, 360)`.
5. Instance the Enemy scene 5 times at different positions.
6. Add a **Timer** named `SpawnTimer`: wait_time=3.0, autostart=true.
7. Add a **CanvasLayer** named `UI` with instruction and score labels.
8. Save as `res://scenes/Main.tscn`.

### Player Scene Setup

1. **CharacterBody2D** root named `Player`. Group: Player. Layer: 1, Mask: 2.
2. **CollisionShape2D**: RectangleShape2D, 32x32.
3. **ColorRect** named `Sprite`: offsets -16/-16/16/16, blue.
4. **Marker2D** named `Muzzle`: position (20, 0).
5. **Camera2D**: Attach `res://scripts/ScreenShake.cs`.
6. Attach `res://scripts/Player.cs`. Assign Bullet.tscn to BulletScene export.
7. Save as `res://scenes/Player.tscn`.

### Testing Checklist

Press **F5** and verify:
- WASD moves the player with squash/stretch on start/stop.
- Shooting creates muzzle flash particles and a brief recoil/scale punch.
- Hitting an enemy triggers: white flash, knockback, damage number, hit particles, screen shake, hit stop.
- Killing an enemy triggers: explosion particles, bigger screen shake, longer hit stop.
- The game feels dramatically more satisfying than a plain version.

### C# Concepts Summary

| Concept | Where Used | Description |
|---------|-----------|-------------|
| Singleton pattern | HitStop | `static Instance` for global access |
| `Engine.TimeScale` | HitStop | Control game speed |
| `ProcessMode.Always` | HitStop timer | Process during time freeze |
| `Camera2D.Offset` | ScreenShake | Camera position offset |
| `CreateTween()` | Multiple | Smooth property animation |
| `SetParallel(true)` | DamageNumber | Run tweens simultaneously |
| Easing functions | DamageNumber | `SetEase()` and `SetTrans()` |
| `TweenCallback` | DamageNumber | Run code after tween completes |
| `Callable.From()` | DamageNumber | Convert lambda to Callable |
| Static factory method | DamageNumber | `Spawn()` for easy creation |
| `CpuParticles2D` | ParticleSpawner | Code-created particle effects |
| `static class` | ParticleSpawner | Utility class with no instances |
| `Vector2.Lerp()` | Enemy knockback | Smooth velocity decay |
| `GetFirstNodeInGroup()` | Enemy | Find player for knockback direction |
| `Modulate` property | Flash effect | Affect node + children color |
| `CreateTimer().Timeout` | Flash effect | One-shot delayed action |
| `GD.RandRange()` | Multiple | Random variation for natural feel |

### Complete File List

```
project/
  project.godot          -- Project config (input map, physics layers)
  GameJuice.csproj       -- C# project file
  scenes/
    Main.tscn            -- Main scene with HitStop, player, enemies
    Player.tscn          -- Player (CharacterBody2D, ScreenShake camera)
    Enemy.tscn           -- Enemy (CharacterBody2D, chase + juicy damage)
    Bullet.tscn          -- Bullet (Area2D, trail particles, impact)
  scripts/
    Player.cs            -- Juicy player (squash/stretch, muzzle flash, recoil)
    Enemy.cs             -- Juicy enemy (knockback, flash, damage numbers)
    Bullet.cs            -- Juicy bullet (trail particles, impact particles)
    ScreenShake.cs       -- Camera shake effect
    HitStop.cs           -- Freeze frame effect
    DamageNumber.cs      -- Floating damage text
    ParticleSpawner.cs   -- Static utility for particle effects
```

## Summary
- Game juice is the art of layering multiple brief effects to create satisfying game feel.
- Seven effects layered together on a single hit create a dramatically impactful experience.
- Each effect is small (0.03-0.3 seconds) but their combination transforms the game.
- Sound effects benefit from random pitch variation to avoid repetitive audio.
- Scaling effect intensity (normal hit vs. death) creates a clear hierarchy of impact.
- These are the same techniques used in professional game development.

## Next Steps
Congratulations on completing the Game Juice module. You now have the tools to make any game feel satisfying to play. Apply these techniques to your own projects -- even simple games feel dramatically better with screen shake, hit stop, particles, and damage numbers layered together.
