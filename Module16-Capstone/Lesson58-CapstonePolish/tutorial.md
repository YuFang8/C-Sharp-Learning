# Lesson 58: Capstone Polish

## Learning Objectives
- Add screen shake for impact feedback on attacks and damage
- Implement floating damage numbers that rise and fade out
- Apply visual feedback: invincibility flashing, hit coloring, boss charge warnings
- Add item floating animations and enemy death effects
- Understand where to find free sound effects and how to add audio
- Review the complete project architecture and game flow
- Identify opportunities for further expansion

## Content

### Screen Shake

Screen shake is already implemented in `PlayerController.cs`. The camera offsets randomly for a brief duration when taking damage or attacking:

```csharp
private void ApplyScreenShake(float intensity, float duration)
{
    _shakeIntensity = intensity;
    _shakeDuration = duration;
}

private void UpdateScreenShake(double delta)
{
    if (_shakeDuration > 0)
    {
        _shakeDuration -= (float)delta;
        var camera = GetNodeOrNull<Camera2D>("Camera2D");
        if (camera != null)
        {
            camera.Offset = new Vector2(
                (float)GD.RandRange(-_shakeIntensity, _shakeIntensity),
                (float)GD.RandRange(-_shakeIntensity, _shakeIntensity)
            );
        }

        if (_shakeDuration <= 0)
        {
            var camera2 = GetNodeOrNull<Camera2D>("Camera2D");
            if (camera2 != null)
            {
                camera2.Offset = Vector2.Zero;
            }
        }
    }
}
```

The shake intensity and duration vary by context:
- **Player hit**: intensity 5.0, duration 0.2 seconds
- **Player attack (hitting enemy)**: intensity 3.0, duration 0.1 seconds
- **Boss charge hit**: much larger shake would be appropriate

---

### Damage Numbers

Floating damage numbers are implemented in `BaseEnemy.cs`. When an enemy takes damage, a label appears, rises upward, and fades out:

```csharp
private void ShowDamageNumber(int damage)
{
    var label = new Label();
    label.Text = damage.ToString();
    label.Position = new Vector2(-10, -30);
    label.AddThemeColorOverride("font_color", new Color(1, 0.3f, 0.3f));
    AddChild(label);

    var tween = CreateTween();
    tween.TweenProperty(label, "position:y", -60.0f, 0.6f);
    tween.Parallel().TweenProperty(label, "modulate:a", 0.0f, 0.6f);
    tween.TweenCallback(Callable.From(() =>
    {
        if (IsInstanceValid(label))
            label.QueueFree();
    }));
}
```

The `CreateTween()` method creates a Tween that animates two properties in parallel:
- **position:y** moves the label upward over 0.6 seconds
- **modulate:a** fades the label to transparent over 0.6 seconds

After the animation completes, the label is freed.

---

### Visual Feedback Summary

The project includes several types of visual feedback:

- **Player flashes white** during invincibility frames. The sprite alternates between the normal color and a semi-transparent white every 100ms.
- **Enemies flash white** when hit. A brief 0.1-second flash indicates the hit registered.
- **Boss has a charge-up color change** (yellow) before charging. This gives the player a visual warning.
- **Items bob up and down** with a floating animation using a looping Tween.
- **Enemies shrink and fade** on death using a scale and alpha tween.
- **Boss expands and fades** on death for a more dramatic effect.

---

### Item Floating Animation

Items use a looping Tween to bob up and down, making them easy to spot:

```csharp
// In Item._Ready():
var tween = CreateTween();
tween.SetLoops();
tween.TweenProperty(this, "position:y", Position.Y - 4, 0.5f)
     .SetTrans(Tween.TransitionType.Sine);
tween.TweenProperty(this, "position:y", Position.Y + 4, 0.5f)
     .SetTrans(Tween.TransitionType.Sine);
```

---

### Enemy Death Effects

Standard enemies shrink to zero scale:
```csharp
var tween = CreateTween();
tween.TweenProperty(this, "scale", Vector2.Zero, 0.3f);
tween.TweenCallback(Callable.From(() => QueueFree()));
```

The boss expands and fades for a more dramatic death:
```csharp
var tween = CreateTween();
tween.TweenProperty(this, "scale", new Vector2(2, 2), 0.3f);
tween.TweenProperty(this, "modulate:a", 0.0f, 0.5f);
tween.TweenCallback(Callable.From(() => QueueFree()));
```

---

### Where to Find Free Sound Effects

If you want to add audio, here are good free resources:

- **Freesound.org** -- Large library of free sound effects (various licenses).
- **OpenGameArt.org** -- Game-specific assets including audio (CC-licensed).
- **Kenney.nl** -- High quality, public domain game assets.
- **BFXR/SFXR** -- Tools for generating retro 8-bit/16-bit sound effects.
- **Incompetech (Kevin MacLeod)** -- Free music for games (CC Attribution).

### Adding Audio (Guidance)

In Godot, create an `AudioStreamPlayer` or `AudioStreamPlayer2D` for each sound:

```csharp
// Preload audio
[Export] public AudioStream HitSound;
[Export] public AudioStream DeathSound;

private AudioStreamPlayer2D _audioPlayer;

public override void _Ready()
{
    _audioPlayer = GetNode<AudioStreamPlayer2D>("AudioPlayer");
}

private void PlaySound(AudioStream sound)
{
    _audioPlayer.Stream = sound;
    _audioPlayer.Play();
}
```

---

### Complete Game Review

Congratulations on completing the capstone project. You have built a complete 2D roguelike that demonstrates:

- **Procedural generation** with the BSP-style dungeon algorithm.
- **Entity management** with a base class for enemies and specific AI subclasses.
- **Item and inventory systems** with typed items and limited inventory slots.
- **Combat mechanics** with attack, defense, damage calculation, and invincibility frames.
- **Save/Load** using JSON serialization to persist progress between sessions.
- **Permadeath** with stats displayed on the death screen.
- **Difficulty scaling** that increases enemy stats and count per floor.
- **UI systems** including HUD, inventory panel, and minimap.
- **Visual polish** with screen shake, damage numbers, death animations, and floating items.
- **Game architecture** using autoload singletons for cross-system communication.

---

### Further Expansion Ideas

From here, you could expand the game with:
- More enemy types and boss patterns.
- Equipment (weapons, armor) that the player wears.
- Merchants that sell items for gold.
- Special room types (treasure rooms, trap rooms).
- Achievement tracking.
- Audio and music.
- Publishing on itch.io.

This is the end of the course. You now have the skills to build, polish, and publish 2D games with Godot 4.6 and C#.

## Summary
- **Screen shake** offsets the camera randomly for a brief duration, creating impact feedback on hits.
- **Damage numbers** use Tweens to animate labels upward while fading their opacity to zero.
- **Visual feedback** includes invincibility flashing, hit coloring, charge warnings, floating items, and death animations.
- **Tweens** are the primary animation tool: `CreateTween()` chains property animations, parallel animations, and callbacks.
- **Free audio resources** include Freesound.org, OpenGameArt.org, Kenney.nl, and BFXR/SFXR.
- The complete project combines procedural generation, combat, inventory, save/load, UI, and polish into a finished game.

## Next Steps
This is the final lesson of the course. Take what you have built and make it your own. Add new features, new enemy types, new items, audio, and share your game with others.
