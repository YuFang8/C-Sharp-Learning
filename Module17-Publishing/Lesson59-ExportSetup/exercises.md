# Lesson 59 Exercises

## Exercise 1: Add a Settings Menu

**Difficulty:** Medium

**Description:** Add a settings menu accessible from the title screen with volume, resolution, and fullscreen options.

**Requirements:**
1. Add a "Settings" button to the title screen.
2. Create a Settings scene with:
   - **Master Volume** slider (0-100, default 80).
   - **Fullscreen** toggle checkbox.
   - **Resolution** dropdown (1280x720, 1920x1080, 960x540).
   - **Back** button to return to the title screen.
3. Apply settings immediately when changed.
4. Save settings to a file so they persist between game sessions.

**Hints:**
- Use `AudioServer.SetBusVolumeDb()` for volume:
  ```csharp
  float db = Mathf.LinearToDb(volume / 100.0f);
  AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), db);
  ```
- Use `DisplayServer.WindowSetMode()` for fullscreen:
  ```csharp
  if (isFullscreen)
      DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
  else
      DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
  ```
- Save settings with `ConfigFile`:
  ```csharp
  var config = new ConfigFile();
  config.SetValue("audio", "master_volume", 80);
  config.SetValue("display", "fullscreen", false);
  config.Save("user://settings.cfg");
  ```

---

## Exercise 2: Add Screen Transitions

**Difficulty:** Medium

**Description:** Add smooth fade-to-black transitions between all scene changes.

**Requirements:**
1. Create a `SceneTransition` autoload singleton.
2. When changing scenes, fade to black over 0.5 seconds, change the scene, then fade back in over 0.5 seconds.
3. Use a `ColorRect` overlay for the fade effect.
4. Provide a `TransitionToScene(string scenePath)` method that other scripts call instead of `GetTree().ChangeSceneToFile()`.

**Hints:**
- Use a `Tween` for the fade animation:
  ```csharp
  public async void TransitionToScene(string scenePath)
  {
      var tween = CreateTween();
      tween.TweenProperty(_fadeRect, "color:a", 1.0f, 0.5f);
      await ToSignal(tween, Tween.SignalName.Finished);

      GetTree().ChangeSceneToFile(scenePath);

      var tween2 = CreateTween();
      tween2.TweenProperty(_fadeRect, "color:a", 0.0f, 0.5f);
  }
  ```
- The `ColorRect` should be on a `CanvasLayer` with a high layer number (e.g., 100) so it renders on top of everything.
- Set the `ColorRect` mouse filter to `Ignore` so it does not block input during gameplay.

---

## Exercise 3: Add a Pause Menu

**Difficulty:** Medium

**Description:** Add an in-game pause menu that pauses all gameplay.

**Requirements:**
1. Press Escape during gameplay to toggle the pause menu.
2. The pause menu shows: "PAUSED" title, Resume button, Settings button, Quit to Menu button.
3. Gameplay freezes while paused (no movement, no spawning, no timers).
4. The pause menu itself must remain interactive.
5. Resuming returns to gameplay seamlessly.

**Hints:**
- Use `GetTree().Paused = true` to pause the game.
- Set the pause menu's `ProcessMode` to `Always` so it works while paused:
  ```csharp
  // In the pause menu's _Ready
  ProcessMode = ProcessModeEnum.Always;
  ```
- All other nodes default to `Inherit`, which means they pause when the tree is paused.
- Toggle with:
  ```csharp
  public override void _UnhandledInput(InputEvent @event)
  {
      if (@event.IsActionPressed("pause"))
      {
          TogglePause();
      }
  }
  ```

---

## Exercise 4: Export for Multiple Platforms

**Difficulty:** Hard

**Description:** Export the Sky Dodge game for all three desktop platforms and verify each build.

**Requirements:**
1. Export for **macOS** as a `.zip` containing the `.app` bundle.
2. Export for **Windows** as a `.exe` (with embedded PCK).
3. Export for **Linux** as an `x86_64` binary.
4. Test each build (if you have access to the platforms, or use virtual machines).
5. Document the file sizes and any issues you encounter.

**Deliverable:**
- Three exported builds (one per platform).
- A short report listing:
  - File size per platform.
  - Any export warnings or errors.
  - Whether each build ran successfully.
  - Steps you took to resolve any issues.

---

## Exercise 5: Add Particle Effects

**Difficulty:** Medium

**Description:** Add visual polish with particle effects: a trail behind the player, an explosion when hitting an obstacle, and background particles.

**Requirements:**
1. Add a `GpuParticles2D` to the player that emits a subtle trail while moving.
2. When the player collides with an obstacle, show an explosion particle burst.
3. Add slow-falling background particles (snow or dust) for visual atmosphere.
4. All particles should use simple shapes (no image assets needed).

**Hints:**
- Configure particles in code if you prefer:
  ```csharp
  var particles = new GpuParticles2D();
  var material = new ParticleProcessMaterial();
  material.Direction = new Vector3(0, 1, 0);
  material.Spread = 15.0f;
  material.InitialVelocityMin = 50.0f;
  material.InitialVelocityMax = 100.0f;
  material.GravityOverride = new Vector3(0, 0, 0);
  particles.ProcessMaterial = material;
  particles.Amount = 20;
  particles.Lifetime = 0.5;
  ```
- For one-shot explosions, set `OneShot = true` and `Emitting = true`.
