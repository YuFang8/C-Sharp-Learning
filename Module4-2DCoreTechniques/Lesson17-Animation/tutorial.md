# Lesson 17: Animation

## Overview

Animation brings your game to life. In this lesson, you will learn about Godot's
animation systems: AnimatedSprite2D for sprite frame animations and AnimationPlayer
for property-based keyframe animations. Since we do not have art assets, we will
use AnimationPlayer with ColorRect property changes to demonstrate the concepts.

---

## 17.1 AnimatedSprite2D (Concept)

AnimatedSprite2D plays frame-by-frame animations, like a flipbook. This is the
standard approach for character animations in pixel art games.

### How It Works (Conceptual)

1. Create an AnimatedSprite2D node
2. Assign a **SpriteFrames** resource to it
3. In the SpriteFrames editor, create named animations (e.g., "idle", "run", "jump")
4. Add image frames to each animation
5. Set the FPS (frames per second) for each animation
6. Call `Play("animation_name")` from code

### Setup Steps in the Editor

1. Select the AnimatedSprite2D node
2. In the Inspector, click **Sprite Frames** > **New SpriteFrames**
3. Click the SpriteFrames resource to open the animation editor at the bottom
4. You will see a "default" animation -- rename it or create new ones
5. For each animation:
   - Click **Add Frame** (the folder icon) and select your sprite images
   - Set the **FPS** (8-12 is typical for pixel art)
   - Toggle **Loop** on or off

### Playing Animations from Code

```csharp
private AnimatedSprite2D _sprite;

public override void _Ready()
{
    _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
}

private void UpdateAnimation(float direction)
{
    // Flip the sprite horizontally based on direction
    if (direction != 0)
        _sprite.FlipH = direction < 0;

    // Choose animation based on state
    if (!IsOnFloor())
    {
        _sprite.Play("jump");
    }
    else if (direction != 0)
    {
        _sprite.Play("run");
    }
    else
    {
        _sprite.Play("idle");
    }
}
```

### Sprite Flipping (FlipH)

Instead of creating separate left-facing and right-facing sprites, use `FlipH`:

```csharp
// When moving left, flip the sprite horizontally
_sprite.FlipH = direction < 0;
```

This mirrors the sprite across its vertical axis. `FlipV` does the same vertically.

---

## 17.2 AnimationPlayer Node

AnimationPlayer is Godot's general-purpose animation system. Unlike AnimatedSprite2D
(which only plays sprite frames), AnimationPlayer can animate **any property** of
**any node**: position, color, scale, visibility, custom variables, and more.

### Why AnimationPlayer?

- Animate colors, sizes, positions, rotations
- Create complex multi-track animations
- Can animate multiple nodes simultaneously
- Supports looping, one-shot, and ping-pong modes
- Works without any image assets (perfect for prototyping)

### Creating Animations in the Editor

1. Add an **AnimationPlayer** node as a child of your scene
2. Select the AnimationPlayer
3. The Animation panel appears at the bottom of the editor
4. Click **"Animation"** > **"New"** and name your animation (e.g., "idle")
5. Click the **key icon** next to any property in the Inspector to add a keyframe
6. Move the timeline cursor and add keyframes at different times
7. The property will interpolate between keyframes automatically

### Keyframe Workflow

To animate a ColorRect changing from blue to red over 0.5 seconds:

1. Select the ColorRect node
2. Move the AnimationPlayer timeline to **0.0 seconds**
3. Set the color to blue in the Inspector
4. Click the **key icon** next to the Color property (this adds a keyframe)
5. Move the timeline to **0.5 seconds**
6. Change the color to red
7. Click the key icon again (adds another keyframe)
8. Play the animation -- the color interpolates from blue to red

---

## 17.3 Controlling AnimationPlayer from Code

### Basic Playback

```csharp
private AnimationPlayer _animPlayer;

public override void _Ready()
{
    _animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
}

// Play an animation by name
_animPlayer.Play("idle");

// Play an animation from a specific position
_animPlayer.Play("run");
_animPlayer.Seek(0.5);  // Start at 0.5 seconds in

// Stop the current animation
_animPlayer.Stop();

// Check if an animation is currently playing
if (_animPlayer.IsPlaying())
{
    GD.Print($"Currently playing: {_animPlayer.CurrentAnimation}");
}
```

### Playback Controls

```csharp
// Play backwards
_animPlayer.PlayBackwards("run");

// Pause (keeps current position)
_animPlayer.Pause();

// Set playback speed (2.0 = double speed)
_animPlayer.SpeedScale = 2.0f;

// Queue an animation to play after the current one finishes
_animPlayer.Queue("idle");
```

### Animation Finished Signal

AnimationPlayer emits a signal when an animation completes:

```csharp
public override void _Ready()
{
    _animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
    _animPlayer.AnimationFinished += OnAnimationFinished;
}

private void OnAnimationFinished(StringName animName)
{
    GD.Print($"Animation '{animName}' finished!");

    // Return to idle after a one-shot animation
    if (animName == "hurt")
    {
        _animPlayer.Play("idle");
    }
}
```

---

## 17.4 Animation State Management Pattern

As your game grows, managing which animation to play becomes complex. A simple
pattern is to use a method that evaluates the current state and sets the
animation accordingly:

```csharp
public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 300.0f;
    [Export] public float JumpVelocity = -400.0f;
    [Export] public float Gravity = 980.0f;

    private AnimationPlayer _animPlayer;
    private bool _isHurt = false;

    public override void _Ready()
    {
        _animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        _animPlayer.AnimationFinished += OnAnimationFinished;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        if (!IsOnFloor())
            velocity.Y += Gravity * (float)delta;

        if (Input.IsActionJustPressed("jump") && IsOnFloor())
            velocity.Y = JumpVelocity;

        float direction = Input.GetAxis("move_left", "move_right");
        velocity.X = direction * Speed;

        Velocity = velocity;
        MoveAndSlide();

        // Update animation every frame (unless a priority animation is playing)
        if (!_isHurt)
        {
            UpdateAnimation(direction);
        }
    }

    private void UpdateAnimation(float direction)
    {
        if (!IsOnFloor())
        {
            _animPlayer.Play("jump");
        }
        else if (Mathf.Abs(direction) > 0.1f)
        {
            _animPlayer.Play("run");
        }
        else
        {
            _animPlayer.Play("idle");
        }
    }

    public void PlayHurt()
    {
        _isHurt = true;
        _animPlayer.Play("hurt");
    }

    private void OnAnimationFinished(StringName animName)
    {
        if (animName == "hurt")
        {
            _isHurt = false;  // Allow normal animations again
        }
    }
}
```

### Key Principles

1. **Priority system**: Some animations (like "hurt") take priority over movement
   animations. Use a flag to prevent overwriting them.
2. **Check state, not input**: Base your animation on the character's state
   (on floor? moving? jumping?) rather than on raw input.
3. **AnimationFinished callback**: Use the signal to know when a one-shot animation
   ends, then return to the default state.

---

## 17.5 Creating Animations with Code (Without the Editor)

You can also create animations entirely in code. This is useful for procedural
effects:

```csharp
// Create a simple flash effect programmatically
private async void FlashRed()
{
    var colorRect = GetNode<ColorRect>("ColorRect");
    Color originalColor = colorRect.Color;

    // Flash to red
    colorRect.Color = new Color(1, 0, 0);

    // Wait 0.1 seconds
    await ToSignal(GetTree().CreateTimer(0.1), SceneTreeTimer.SignalName.Timeout);

    // Return to original color
    colorRect.Color = originalColor;
}
```

Or using a Tween (Godot's procedural animation system):

```csharp
private void FlashRedWithTween()
{
    var colorRect = GetNode<ColorRect>("ColorRect");
    Color originalColor = colorRect.Color;

    var tween = CreateTween();
    tween.TweenProperty(colorRect, "color", new Color(1, 0, 0), 0.05);
    tween.TweenProperty(colorRect, "color", originalColor, 0.05);
}
```

### Tweens vs AnimationPlayer

| Feature | Tween | AnimationPlayer |
|---------|-------|-----------------|
| Created in | Code | Editor or Code |
| Best for | Simple, procedural transitions | Complex, reusable animations |
| Keyframes | No (only start/end) | Yes (multiple keyframes) |
| Multiple tracks | Chained only | Yes |
| Reusable | No (created fresh each time) | Yes (saved as resource) |

---

## 17.6 Project: Animation Without Sprites

Since we do not have sprite image assets, our project demonstrates animation using
AnimationPlayer to animate ColorRect properties:

- **idle**: Slow color pulse (blue cycles between bright and dark)
- **run**: Fast color pulse (blue cycles quickly) and slight horizontal oscillation
- **jump**: Color changes to cyan
- **hurt**: Flashes red briefly

The AnimationPlayer approach teaches the same concepts as sprite-based animation
(states, transitions, signals) without requiring art.

### Scene Structure

```
Main (Node2D)
  +-- Player (CharacterBody2D)
  |     +-- CollisionShape2D
  |     +-- ColorRect
  |     +-- AnimationPlayer
  +-- Ground (StaticBody2D)
  |     +-- CollisionShape2D
  |     +-- ColorRect
  +-- Instructions (Label)
```

---

## 17.7 AnimationTree: State Machine-Based Animation

As character animation grows more complex, manually calling `Play()` in code and
managing priorities becomes unwieldy. Godot provides **AnimationTree**, which adds
state machine logic on top of AnimationPlayer, letting you define animation states
and the transitions between them visually.

### How the Three Animation Systems Relate

| System | Purpose | Best For |
|--------|---------|----------|
| **AnimatedSprite2D** | Simple frame-by-frame playback | Pixel art characters with a few animations |
| **AnimationPlayer** | Keyframe-based property animation | Animating position, scale, color, and other properties |
| **AnimationTree** | State machine on top of AnimationPlayer | Complex characters with many animation states and transitions |

- **AnimatedSprite2D** is the simplest option -- ideal for small games with a handful
  of sprite-sheet animations.
- **AnimationPlayer** handles property animations (position, scale, modulate, etc.)
  and is used for both character animation and environmental effects.
- **AnimationTree** builds on AnimationPlayer by adding a state machine that manages
  which animation is active and how transitions occur. Use it when your character has
  many states (idle, run, jump, fall, attack, hurt, climb, etc.) and you want smooth,
  automatic transitions between them.

### Setting Up AnimationTree in the Editor

1. Add an **AnimationTree** node as a child of your character (alongside your AnimationPlayer)
2. In the Inspector, set **Animation Player** to your AnimationPlayer node
3. Set **Tree Root** to **AnimationNodeStateMachine**
4. Open the AnimationTree editor at the bottom of the screen
5. Add states: Idle, Run, Jump, Attack (each referencing an AnimationPlayer animation)
6. Connect transitions between states by dragging from one state to another
7. Set transition conditions (auto, at end, or from code)

### Controlling AnimationTree from C#

```csharp
// AnimationTree provides state-machine-based animation control
// Setup in editor:
// 1. Add AnimationTree node as child of your character
// 2. Set Animation Player to your AnimationPlayer
// 3. Set Tree Root to "AnimationNodeStateMachine"
// 4. Add states: Idle, Run, Jump, Attack
// 5. Connect transitions between states

// Controlling AnimationTree from C#
public partial class AnimatedCharacter : CharacterBody2D
{
    private AnimationTree _animTree;
    private AnimationNodeStateMachinePlayback _stateMachine;

    public override void _Ready()
    {
        _animTree = GetNode<AnimationTree>("AnimationTree");
        _stateMachine = (AnimationNodeStateMachinePlayback)
            _animTree.Get("parameters/playback");
    }

    public override void _PhysicsProcess(double delta)
    {
        // Travel to a state (with transition)
        if (Velocity.Length() > 0)
            _stateMachine.Travel("Run");
        else
            _stateMachine.Travel("Idle");

        if (Input.IsActionJustPressed("jump") && IsOnFloor())
            _stateMachine.Travel("Jump");
    }
}
```

### How the State Machine Works

- Each **state** in the AnimationTree corresponds to an animation defined in the
  AnimationPlayer (e.g., "Idle", "Run", "Jump").
- **Transitions** define how the state machine moves from one state to another.
  You draw these connections in the editor.
- `Travel("StateName")` tells the state machine to navigate to a target state,
  following the defined transition path. If no direct transition exists, it finds
  the shortest path through intermediate states.
- The state machine handles blending and timing automatically based on the transition
  settings you configure in the editor (crossfade time, switch mode, etc.).

### Blend Trees (Advanced)

For more advanced scenarios, AnimationTree supports **BlendSpace2D**, which blends
between multiple animations based on a 2D parameter (such as movement direction).
This is commonly used for top-down games where the character can face any direction.

```csharp
// BlendSpace2D -- blend animations based on movement direction
// Set blend position from code:
_animTree.Set("parameters/BlendSpace2D/blend_position",
    new Vector2(Velocity.X, Velocity.Y).Normalized());
```

BlendSpace2D is useful when you have directional animations (walk up, walk down,
walk left, walk right) and want Godot to smoothly blend between them based on the
character's actual movement vector.

---

## Summary

Key takeaways:

1. **AnimatedSprite2D** plays frame-by-frame sprite animations (requires image assets)
2. **AnimationPlayer** animates any property on any node (works with ColorRects too)
3. Use **Play()**, **Stop()**, and **AnimationFinished** signal for control
4. Implement a **state-based animation manager** to keep animations in sync with gameplay
5. **FlipH** mirrors sprites horizontally without needing separate left/right sprites
6. **Tweens** are great for simple one-off transitions; AnimationPlayer for reusable animations
7. Priority animations (like "hurt") should override movement animations temporarily
8. **AnimationTree** adds state machine logic on top of AnimationPlayer for complex characters
9. Use `Travel()` to navigate between animation states with automatic transitions

Next up: Lesson 18 -- Enemy AI.
