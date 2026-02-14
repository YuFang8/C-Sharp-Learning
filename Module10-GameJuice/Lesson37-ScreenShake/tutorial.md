# Lesson 37: Screen Shake, Camera Effects, and Hit Stop

## Learning Objectives
- Understand what "game juice" is and why it transforms a game's feel
- Implement screen shake using Camera2D offset with intensity decay
- Build a hit stop (freeze frame) system using Engine.TimeScale
- Learn the key principles of game juice: exaggerate, layer, keep it brief
- Use ProcessMode.Always for timers that must run during time freezes

## Content

### What Is "Game Juice"? Why Does It Matter?

"Game juice" refers to the small visual and audio effects that make a game **feel** good to play. These effects do not change the core mechanics -- they enhance the player's perception of what is happening.

### The Juice Manifesto

Consider shooting an enemy in two versions of the same game:

**Without juice:**
- Bullet hits enemy.
- Enemy health decreases.
- Enemy disappears when health reaches zero.

**With juice:**
- Bullet hits enemy.
- Screen shakes briefly.
- Game freezes for 50 milliseconds (hit stop).
- Enemy flashes white.
- Enemy is knocked backward.
- A damage number floats up and fades out ("10").
- Particles burst from the impact point.
- When the enemy dies: bigger screen shake, bigger explosion, longer freeze frame.

Both versions have identical mechanics, but the juicy version feels dramatically better.

### Key Principles

1. **Exaggerate**: Real physics are boring. Make effects bigger than realistic.
2. **Layer effects**: One effect is subtle. Three effects at once are dramatic.
3. **Brief is better**: Most effects last 0.05-0.3 seconds. Longer feels sluggish.
4. **Respond to player input**: Every action should have visible feedback.

### Screen Shake (Camera2D Offset)

Screen shake is the single most impactful juice technique. When something dramatic happens, the camera briefly jiggles.

#### How It Works

The `Camera2D` node has an `Offset` property. By rapidly changing it to random values and then decaying back to zero, we create a shake effect.

Create `res://scripts/ScreenShake.cs` and attach it to a Camera2D node:

```csharp
using Godot;

public partial class ScreenShake : Camera2D
{
    private float _shakeIntensity = 0.0f;
    private float _shakeDecay = 5.0f;
    private float _maxOffset = 10.0f;

    public override void _Process(double delta)
    {
        if (_shakeIntensity > 0)
        {
            // Random offset each frame
            Offset = new Vector2(
                (float)GD.RandRange(-_maxOffset, _maxOffset) * _shakeIntensity,
                (float)GD.RandRange(-_maxOffset, _maxOffset) * _shakeIntensity);

            // Decay over time
            _shakeIntensity -= _shakeDecay * (float)delta;

            if (_shakeIntensity <= 0)
            {
                _shakeIntensity = 0;
                Offset = Vector2.Zero; // Reset to center
            }
        }
    }

    public void Shake(float intensity = 0.5f, float duration = 0.3f)
    {
        _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
        _shakeDecay = intensity / duration;
    }
}
```

#### Key Concepts

**`Mathf.Max(_shakeIntensity, intensity)`** -- If a new shake is triggered while one is already active, we use the larger intensity. This prevents a weaker shake from overriding a stronger one.

**Decay calculation** -- `_shakeDecay = intensity / duration;` ensures the shake goes from `intensity` to 0 over exactly `duration` seconds.

#### Using Screen Shake

```csharp
// Get the camera and trigger a shake
var camera = GetNode<ScreenShake>("Camera2D");
camera.Shake(0.3f, 0.2f);  // Medium shake, 0.2 seconds

// Bigger shake for dramatic moments
camera.Shake(0.6f, 0.3f);  // Strong shake, 0.3 seconds
```

### Hit Stop / Freeze Frames

Hit stop (also called "hit lag" or "freeze frame") is a brief pause when an impact occurs. It gives the player's brain a moment to register the hit.

#### How It Works

Godot's `Engine.TimeScale` controls the speed of time. Setting it to 0.05 makes everything run at 5% speed. After a brief moment, we restore it to 1.0.

Create `res://scripts/HitStop.cs`:

```csharp
using Godot;

public partial class HitStop : Node
{
    public static HitStop Instance { get; private set; }

    private Timer _timer;
    private bool _isFrozen;

    public override void _Ready()
    {
        Instance = this;

        _timer = new Timer();
        _timer.OneShot = true;
        _timer.ProcessMode = ProcessModeEnum.Always;
        _timer.Timeout += OnFreezeEnd;
        AddChild(_timer);
    }

    public void Freeze(float duration = 0.05f, float timeScale = 0.05f)
    {
        if (_isFrozen) return;

        _isFrozen = true;
        Engine.TimeScale = timeScale;
        _timer.WaitTime = duration;
        _timer.Start();
    }

    private void OnFreezeEnd()
    {
        Engine.TimeScale = 1.0;
        _isFrozen = false;
    }
}
```

#### Key Concepts

**`ProcessMode = ProcessModeEnum.Always`** -- This is critical. When `Engine.TimeScale` is set to near-zero, most timers run extremely slowly. Setting `ProcessMode` to `Always` makes this timer run at real time regardless of the time scale.

**Singleton pattern** -- `Instance` allows any script to call `HitStop.Instance.Freeze()` without needing a direct reference.

**Guard against stacking** -- `if (_isFrozen) return;` prevents multiple enemies hit in the same frame from resetting the timer.

#### Typical Hit Stop Values

| Event | Duration | TimeScale | Feel |
|-------|----------|-----------|------|
| Normal hit | 0.03-0.05s | 0.05 | Subtle impact |
| Strong hit | 0.06-0.10s | 0.02 | Dramatic impact |
| Kill | 0.08-0.12s | 0.01 | Very dramatic |

### Scene Transitions

Scene transitions add polish between level changes. Instead of an instant, jarring cut to the next scene, a fade effect smoothly guides the player between levels, menus, and game states.

#### How It Works

The common approach uses a **CanvasLayer** with a **ColorRect** that fades in and out. The CanvasLayer ensures the fade renders on top of all game content, and registering the node as an Autoload singleton keeps it alive across scene changes.

Create `res://scripts/SceneTransition.cs`:

```csharp
// Scene transitions add polish between level changes
// Common approach: a CanvasLayer with a ColorRect that fades in/out

public partial class SceneTransition : CanvasLayer
{
    private ColorRect _fadeRect;

    public override void _Ready()
    {
        // Full-screen black rectangle, starts transparent
        _fadeRect = new ColorRect();
        _fadeRect.Color = new Color(0, 0, 0, 0);
        _fadeRect.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        // MouseFilter.Ignore so it does not block input
        _fadeRect.MouseFilter = Control.MouseFilterEnum.Ignore;
        AddChild(_fadeRect);

        // Ensure this layer renders on top of everything
        Layer = 10;
    }

    public async void TransitionTo(string scenePath)
    {
        // Fade to black
        var tween = CreateTween();
        tween.TweenProperty(_fadeRect, "color:a", 1.0f, 0.3f);
        await ToSignal(tween, Tween.SignalName.Finished);

        // Change scene
        GetTree().ChangeSceneToFile(scenePath);

        // Fade from black
        var tween2 = CreateTween();
        tween2.TweenProperty(_fadeRect, "color:a", 0.0f, 0.3f);
    }
}

// Usage (register SceneTransition as an Autoload):
// var transition = GetNode<SceneTransition>("/root/SceneTransition");
// transition.TransitionTo("res://scenes/Level2.tscn");
```

#### Variations

```csharp
// Fade to white (death screen)
_fadeRect.Color = new Color(1, 1, 1, 0);

// Longer dramatic fade
tween.TweenProperty(_fadeRect, "color:a", 1.0f, 1.0f);

// Fade with delay in the middle
public async void TransitionWithDelay(string scenePath, float delay)
{
    var tween = CreateTween();
    tween.TweenProperty(_fadeRect, "color:a", 1.0f, 0.3f);
    await ToSignal(tween, Tween.SignalName.Finished);

    // Hold on black screen
    await ToSignal(GetTree().CreateTimer(delay), SceneTreeTimer.SignalName.Timeout);

    GetTree().ChangeSceneToFile(scenePath);

    var tween2 = CreateTween();
    tween2.TweenProperty(_fadeRect, "color:a", 0.0f, 0.3f);
}
```

#### Key Concepts

**Autoload singleton** -- Register the SceneTransition scene in **Project > Project Settings > Autoload** so it persists across scene changes. Without this, the transition node would be destroyed when `ChangeSceneToFile()` replaces the current scene.

**CanvasLayer** -- The CanvasLayer ensures the fade rectangle renders on top of all game content regardless of node order or z-index in the main scene.

**MouseFilter.Ignore** -- Without this, the full-screen ColorRect would intercept all mouse clicks even when transparent.

## Summary
- Game juice transforms flat mechanics into satisfying experiences through layered visual effects.
- Screen shake uses Camera2D offset with random values and intensity decay for camera jitter.
- Hit stop briefly freezes time using Engine.TimeScale for dramatic impact moments.
- ProcessMode.Always ensures timers run correctly during time freezes.
- Effects should be brief (0.03-0.3 seconds) and exaggerated beyond realism.
- Layering multiple effects (shake + freeze + flash) at the same instant creates the strongest impact.

## Next Steps
In the next lesson, you will learn about particle systems, damage numbers, tweens for smooth animation, and visual feedback effects like flash-on-hit and squash-and-stretch.
