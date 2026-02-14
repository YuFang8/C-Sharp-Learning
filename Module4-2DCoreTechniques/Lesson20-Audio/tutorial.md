# Lesson 20: Audio

## Overview

Audio is essential for game feel. Sound effects provide feedback for player actions,
and background music sets the mood. In this lesson, you will learn about Godot's
audio nodes, how to play sounds on game events, how to manage background music
with an AutoLoad singleton, and the basics of audio buses.

Note: The project included with this lesson does not contain actual audio files,
but demonstrates the code patterns with null-safe handling. When you have your own
`.wav`, `.ogg`, or `.mp3` files, you can drop them into the project and they will
work immediately.

---

## 20.1 Audio Node Types

Godot provides three audio player nodes. Each serves a different purpose:

### AudioStreamPlayer

Plays audio with **no spatial positioning**. The sound is equally loud everywhere.

**Use for:**
- Background music (BGM)
- UI sounds (button clicks, menu transitions)
- Announcements ("Game Over!", "Level Complete!")
- Any sound that should not change based on position

```csharp
var player = GetNode<AudioStreamPlayer>("BGM");
player.Stream = GD.Load<AudioStream>("res://audio/music.ogg");
player.Play();
```

### AudioStreamPlayer2D

Plays audio with **2D positional effects**. The sound gets louder as the listener
approaches and quieter as they move away. Panning shifts left/right based on
relative position.

**Use for:**
- Footsteps
- Explosions
- Enemy sounds
- Environmental sounds (waterfall, fire, machinery)

```csharp
var sfx = GetNode<AudioStreamPlayer2D>("FootstepSound");
sfx.Stream = GD.Load<AudioStream>("res://audio/footstep.wav");
sfx.Play();
// The sound pans and attenuates based on the listener's position
```

### AudioStreamPlayer3D

Plays audio with **3D spatial effects**. Used in 3D games for full surround sound.
Not typically used in 2D games.

### Comparison Table

| Feature | AudioStreamPlayer | AudioStreamPlayer2D | AudioStreamPlayer3D |
|---------|-------------------|---------------------|---------------------|
| Positional | No | Yes (2D) | Yes (3D) |
| Panning | No | Left/Right | Full surround |
| Attenuation | No | Yes (distance) | Yes (distance) |
| Best for | Music, UI | SFX in 2D games | SFX in 3D games |

---

## 20.2 Playing Sounds on Events

The most common pattern is to play sounds in response to game events. Here is how
to set it up:

### Adding Audio Nodes to a Scene

```
Player (CharacterBody2D)
  +-- CollisionShape2D
  +-- ColorRect
  +-- JumpSound (AudioStreamPlayer2D)
  +-- HitSound (AudioStreamPlayer2D)
  +-- CollectSound (AudioStreamPlayer2D)
```

### Assigning Audio Streams

In the Godot editor:
1. Select the AudioStreamPlayer2D node
2. In the Inspector, click the **Stream** property
3. Click **Load** and select your audio file (`.wav`, `.ogg`, or `.mp3`)

Or in code:
```csharp
var jumpSound = GetNode<AudioStreamPlayer2D>("JumpSound");
jumpSound.Stream = GD.Load<AudioStream>("res://audio/jump.wav");
```

### Playing Sounds in Response to Actions

```csharp
public partial class Player : CharacterBody2D
{
    private AudioStreamPlayer2D _jumpSound;
    private AudioStreamPlayer2D _hitSound;
    private AudioStreamPlayer2D _collectSound;

    public override void _Ready()
    {
        _jumpSound = GetNode<AudioStreamPlayer2D>("JumpSound");
        _hitSound = GetNode<AudioStreamPlayer2D>("HitSound");
        _collectSound = GetNode<AudioStreamPlayer2D>("CollectSound");
    }

    public override void _PhysicsProcess(double delta)
    {
        // ... movement code ...

        // Play jump sound when jumping
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
            PlaySound(_jumpSound);
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        PlaySound(_hitSound);
    }

    public void CollectItem()
    {
        PlaySound(_collectSound);
    }

    // Helper that safely plays a sound (handles null stream)
    private void PlaySound(AudioStreamPlayer2D player)
    {
        if (player?.Stream != null)
        {
            player.Play();
        }
    }
}
```

### Audio Format Recommendations

| Format | Compression | Looping | Best For |
|--------|------------|---------|----------|
| `.wav` | None (large) | No | Short sound effects (< 5 sec) |
| `.ogg` | Vorbis (small) | Yes | Music, long ambient sounds |
| `.mp3` | MP3 (small) | Approximate | Music (less precise looping than .ogg) |

- Use `.wav` for short, frequently-played sound effects (lowest CPU load)
- Use `.ogg` for music and long sounds (small file size, good looping)
- Avoid `.mp3` for looped music (has a tiny gap at the loop point)

---

## 20.3 Background Music Management

Background music should persist across scene changes. The standard pattern is to
use an **AutoLoad** (singleton) node.

### What Is AutoLoad?

An AutoLoad is a scene or script that Godot loads automatically when the game
starts. It exists for the entire lifetime of the application and is not destroyed
when scenes change.

**Common AutoLoad uses:**
- Music manager (play music across scenes)
- Game state (score, settings, save data)
- Audio manager (centralized sound control)

### Setting Up a Music Manager AutoLoad

#### Step 1: Create the MusicManager Scene

Create a new scene with a **Node** root and an AudioStreamPlayer child:

```
MusicManager (Node)
  +-- BGM (AudioStreamPlayer)
```

Attach this script:

```csharp
using Godot;

public partial class MusicManager : Node
{
    private AudioStreamPlayer _bgm;

    public override void _Ready()
    {
        _bgm = GetNode<AudioStreamPlayer>("BGM");
    }

    public void PlayMusic(string path)
    {
        var stream = GD.Load<AudioStream>(path);
        if (stream == null)
        {
            GD.PrintErr($"MusicManager: Audio file not found: {path}");
            return;
        }

        // Do not restart if already playing the same track
        if (_bgm.Stream == stream && _bgm.Playing)
            return;

        _bgm.Stream = stream;
        _bgm.Play();
    }

    public void StopMusic()
    {
        _bgm.Stop();
    }

    public void SetVolume(float db)
    {
        _bgm.VolumeDb = db;
    }

    public bool IsPlaying()
    {
        return _bgm.Playing;
    }
}
```

#### Step 2: Register as AutoLoad

1. Open **Project > Project Settings**
2. Click the **Autoload** tab
3. Click the folder icon and select your MusicManager scene (`.tscn`)
4. Set the **Node Name** to "MusicManager"
5. Click **Add**

#### Step 3: Use from Any Script

Because it is an AutoLoad, you can access it from anywhere:

```csharp
// Access the singleton from any script
var musicManager = GetNode<MusicManager>("/root/MusicManager");
musicManager.PlayMusic("res://audio/level1_bgm.ogg");

// Or stop the music
musicManager.StopMusic();

// Change volume (-10 dB = quieter, 0 = normal, +10 = louder)
musicManager.SetVolume(-5);
```

---

## 20.4 Volume Control (VolumeDb)

Audio volume in Godot uses **decibels** (dB), not a 0-1 linear scale.

### Decibel Scale

| dB Value | Perceived Volume |
|----------|-----------------|
| `+6` | Twice as loud |
| `0` | Normal (default) |
| `-6` | Half as loud |
| `-20` | Very quiet |
| `-80` | Essentially silent |

### Converting Linear to Decibels

If you want a 0-to-1 slider for volume in your UI, convert it to dB:

```csharp
// Convert a 0.0 to 1.0 slider value to decibels
float linearValue = 0.5f;  // 50% volume
float db = Mathf.LinearToDb(linearValue);  // approximately -6 dB

// Set volume
audioPlayer.VolumeDb = db;

// Convert back to linear for displaying in UI
float linear = Mathf.DbToLinear(audioPlayer.VolumeDb);
```

### Muting

To mute a sound, set VolumeDb to a very low value or just stop playback:

```csharp
// Mute (still playing but inaudible)
audioPlayer.VolumeDb = -80;

// Unmute
audioPlayer.VolumeDb = 0;

// Or just stop
audioPlayer.Stop();
```

---

## 20.5 Audio Bus Basics

Audio buses let you group sounds and apply effects to entire categories.

### Default Bus Layout

Godot starts with a single **Master** bus. All audio goes through it. You can add
more buses to separate music, sound effects, and UI sounds.

```
Master Bus
  |
  +-- Music Bus       <- all background music
  +-- SFX Bus         <- all sound effects
  +-- UI Bus          <- all UI sounds
```

### Creating Audio Buses

1. Open the **Audio** tab at the bottom of the Godot editor
2. Click **"Add Bus"** to create a new bus
3. Name it (e.g., "Music", "SFX")
4. Route it to the Master bus (default)

### Assigning Audio to a Bus

```csharp
// In the Inspector: set the "Bus" property to "Music"
// Or in code:
audioPlayer.Bus = "Music";
```

### Controlling Bus Volume

```csharp
// Get the bus index by name
int musicBusIndex = AudioServer.GetBusIndex("Music");

// Set the volume of the entire bus
AudioServer.SetBusVolumeDb(musicBusIndex, -10);

// Mute the entire bus
AudioServer.SetBusMute(musicBusIndex, true);
```

### Why Use Buses?

| Scenario | Without Buses | With Buses |
|----------|--------------|------------|
| Mute all SFX | Loop through every AudioStreamPlayer | One call: mute the SFX bus |
| Volume slider for music | Find the music player and adjust it | Adjust the Music bus volume |
| Add reverb to all SFX | Add reverb to each sound individually | Add reverb effect to the SFX bus |

---

## 20.6 Common Audio Patterns

### One-Shot Sound Effects

For sounds that play once and are done (explosions, clicks):

```csharp
// Play from the start every time
_explosionSound.Play();

// If you want to overlap multiple instances, use multiple AudioStreamPlayer nodes
// or create them dynamically:
private void PlayOneShotSound(AudioStream stream, Vector2 position)
{
    var player = new AudioStreamPlayer2D();
    player.Stream = stream;
    player.Position = position;
    player.Bus = "SFX";
    AddChild(player);
    player.Play();

    // Remove the node after it finishes playing
    player.Finished += () => player.QueueFree();
}
```

### Preventing Sound Spam

If a sound can trigger rapidly (e.g., footsteps), prevent overlapping:

```csharp
private void PlayIfNotPlaying(AudioStreamPlayer2D player)
{
    if (player?.Stream != null && !player.Playing)
    {
        player.Play();
    }
}
```

### Crossfading Music

When changing music tracks, fade out the old and fade in the new:

```csharp
private async void CrossfadeMusic(string newTrackPath, float duration = 1.0f)
{
    // Fade out current
    var fadeOut = CreateTween();
    fadeOut.TweenProperty(_bgm, "volume_db", -80.0f, duration);
    await ToSignal(fadeOut, Tween.SignalName.Finished);

    // Switch track
    _bgm.Stream = GD.Load<AudioStream>(newTrackPath);
    _bgm.VolumeDb = -80;
    _bgm.Play();

    // Fade in
    var fadeIn = CreateTween();
    fadeIn.TweenProperty(_bgm, "volume_db", 0.0f, duration);
}
```

---

## 20.7 Project Notes

The project included with this lesson demonstrates the audio code patterns but
does not include actual audio files. The scripts use null checks to gracefully
handle missing audio streams:

```csharp
if (player?.Stream != null)
{
    player.Play();
}
```

To make the project produce actual sound:
1. Download or create some `.wav` files for sound effects
2. Download or create an `.ogg` file for background music
3. Place them in a `res://audio/` folder in the project
4. Assign them to the AudioStreamPlayer nodes in the Inspector
   or load them in code with `GD.Load<AudioStream>("res://audio/filename.wav")`

### Recommended Free Audio Resources

- **Freesound.org** -- large library of free sound effects
- **Kenney.nl/assets** -- free game assets including audio
- **Incompetech.com** -- royalty-free music by Kevin MacLeod

---

## Summary

Key takeaways:

1. **AudioStreamPlayer** for non-positional audio (music, UI)
2. **AudioStreamPlayer2D** for positional audio (SFX in 2D games)
3. Play sounds in response to game events (jump, hit, collect)
4. Use **AutoLoad singletons** for persistent music across scenes
5. **VolumeDb** uses decibels; convert from linear with `Mathf.LinearToDb()`
6. **Audio buses** group sounds for easy volume control and effects
7. Use `.wav` for short SFX and `.ogg` for music
8. Always null-check audio streams before playing

This completes Module 4: 2D Core Techniques. You now have the fundamental skills
to create 2D games with movement, animation, enemy AI, UI, and audio.
