# Lesson 20: Exercises

## Exercise 1: SoundManager Singleton

**Difficulty:** Easy

**Description:**
Create an AutoLoad singleton called `SoundManager` that provides a centralized
way to play sound effects and background music from any script in the game.
This manager should expose simple methods so other scripts never interact with
AudioStreamPlayer nodes directly.

**Requirements:**
- Create a scene `SoundManager.tscn` with a root Node, an AudioStreamPlayer
  child for BGM, and an AudioStreamPlayer child for SFX
- Register it as an AutoLoad named "SoundManager" in Project Settings
- Implement the following public methods:
  - `PlaySFX(string path)` -- loads and plays a one-shot sound effect
  - `PlayMusic(string path)` -- loads and plays background music (looping)
  - `StopMusic()` -- stops the current background music
  - `StopAll()` -- stops both SFX and music
- Do not restart the music if the same track is already playing
- Null-check all audio streams before playing

**Hints:**
- Use `GD.Load<AudioStream>(path)` to load audio files at runtime
- To make music loop, import your `.ogg` file and enable the **Loop** flag in
  the Godot import settings (or set it in code for OGG files)
- Compare `_bgm.Stream` to the newly loaded stream to avoid restarting the
  same track
- Access the singleton from any script:
  ```csharp
  var soundManager = GetNode<SoundManager>("/root/SoundManager");
  soundManager.PlaySFX("res://audio/jump.wav");
  soundManager.PlayMusic("res://audio/level1_bgm.ogg");
  ```

**Expected behavior:**
- Calling `PlaySFX` plays a short sound effect to completion
- Calling `PlayMusic` starts a looping background track that persists across
  scene changes
- Calling `PlayMusic` with the same track path while that track is playing
  does nothing (no restart)
- Calling `StopAll` silences everything

---

## Exercise 2: Volume Control UI

**Difficulty:** Medium

**Description:**
Build a settings panel with three HSlider controls that let the player adjust
the Master, SFX, and Music volume independently. The sliders should use
Godot's audio bus system so that all sounds routed to a given bus are affected
at once.

**Requirements:**
- Create a "Music" audio bus and an "SFX" audio bus in the Godot Audio tab
  (both routed to Master)
- Create a settings UI scene (or add a panel to an existing scene) with:
  - An HSlider for Master volume (range 0 to 1, step 0.05, default 1.0)
  - An HSlider for Music volume (range 0 to 1, step 0.05, default 1.0)
  - An HSlider for SFX volume (range 0 to 1, step 0.05, default 1.0)
  - A Label next to each slider showing the current percentage (e.g., "75%")
- When a slider value changes, convert the linear value to decibels using
  `Mathf.LinearToDb()` and apply it to the corresponding audio bus
- When the slider is at 0, mute the bus entirely

**Hints:**
- Get the bus index: `int index = AudioServer.GetBusIndex("Music");`
- Set bus volume: `AudioServer.SetBusVolumeDb(index, db);`
- Mute a bus: `AudioServer.SetBusMute(index, true);`
- Connect each slider's `ValueChanged` signal to a handler:
  ```csharp
  private void OnMusicSliderChanged(double value)
  {
      int busIndex = AudioServer.GetBusIndex("Music");
      if (value <= 0.0)
      {
          AudioServer.SetBusMute(busIndex, true);
      }
      else
      {
          AudioServer.SetBusMute(busIndex, false);
          AudioServer.SetBusVolumeDb(busIndex, Mathf.LinearToDb((float)value));
      }
      _musicLabel.Text = $"{(int)(value * 100)}%";
  }
  ```
- Place your music AudioStreamPlayer on the "Music" bus and your SFX players
  on the "SFX" bus using the Bus property

**Expected behavior:**
- Moving the Master slider affects the overall volume of all sounds
- Moving the Music slider only affects background music
- Moving the SFX slider only affects sound effects
- Setting any slider to 0 mutes that bus completely
- The percentage labels update in real time as the sliders move

---

## Exercise 3: Positional Audio

**Difficulty:** Medium

**Description:**
Add an AudioStreamPlayer2D to an object in your scene (for example, a
campfire or generator) so that the sound gets louder as the player approaches
and quieter as the player moves away. This exercise demonstrates how Godot's
2D audio attenuation works.

**Requirements:**
- Create a Node2D (e.g., "Campfire") with an AudioStreamPlayer2D child that
  plays a looping ambient sound
- Set the AudioStreamPlayer2D's `MaxDistance` property so the sound fades out
  at a reasonable range (e.g., 500 pixels)
- Set `Autoplay` to true so the sound starts automatically
- Place the campfire at a fixed position in the scene
- Add a player character that can move around with arrow keys or WASD
- Verify that the sound volume changes as the player moves toward and away
  from the campfire

**Hints:**
- AudioStreamPlayer2D automatically handles attenuation; you do not need to
  write distance-calculation code yourself
- Key properties to configure in the Inspector or in code:
  ```csharp
  var ambientSound = GetNode<AudioStreamPlayer2D>("AmbientSound");
  ambientSound.MaxDistance = 500.0f;   // Sound fades to silence at 500px
  ambientSound.Attenuation = 1.0f;    // 1.0 = linear falloff (default)
  ambientSound.Autoplay = true;
  ```
- The `Attenuation` property controls the falloff curve. A value of 1.0 is
  linear falloff. Higher values make the sound drop off faster
- For the listener, the Camera2D (or the viewport center) acts as the
  listener position by default. If your player has a Camera2D child, the
  listener follows the camera automatically
- If you want the listener to be the player instead of the camera, add an
  `AudioListener2D` node as a child of the player and call
  `MakeCurrent()` on it
- Place multiple AudioStreamPlayer2D nodes around the scene to create a rich
  soundscape (e.g., a campfire, a waterfall, a wind zone)

**Expected behavior:**
- The ambient sound is loud when the player stands near the campfire
- The sound fades gradually as the player walks away
- The sound is inaudible once the player moves beyond `MaxDistance`
- The panning shifts left/right as the player moves horizontally relative
  to the sound source
