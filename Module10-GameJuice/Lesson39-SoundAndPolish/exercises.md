# Lesson 39 Exercises

## Exercise 1: Enemy Death Explosion Combo
**Difficulty:** Medium
**Description:** Create a dramatic enemy death effect that combines all juice techniques at once for maximum impact.
**Requirements:**
1. When an enemy dies, trigger ALL simultaneously:
   - Explosion particles (24 particles, red/orange, larger than hit particles)
   - Strong screen shake (intensity 0.5, duration 0.25s)
   - Long hit stop (duration 0.08s, timeScale 0.02)
   - Big damage number (score value in red)
2. The death should feel dramatically different from a normal hit.
3. Normal hit: subtle shake, brief freeze, small particles.
4. Death: strong shake, noticeable freeze, large explosion.
**Hints:**
- Create a separate `Die()` method in Enemy.cs.
- Use `ParticleSpawner.SpawnExplosion()` for the bigger particle burst.
- The combination of all effects at the SAME INSTANT creates maximum impact.

## Exercise 2: Shoot Recoil and Muzzle Flash
**Difficulty:** Easy
**Description:** Add visual feedback to the shooting action with recoil, scale punch, and muzzle flash particles.
**Requirements:**
1. When the player shoots, apply a brief scale punch: squeeze to (0.9, 1.1) and back over 0.1s total.
2. Push the player position slightly backward (3 pixels opposite to bullet direction).
3. Spawn a small burst of yellow particles at the muzzle position.
4. The combination should make shooting feel punchy and responsive.
**Hints:**
- Recoil: `Position -= bulletDirection * 3.0f;`
- Scale punch with tween: scale to (0.9, 1.1) over 0.05s, then to (1, 1) over 0.05s.
- Create a `SpawnMuzzleFlash()` method in ParticleSpawner with fewer, faster particles.

## Exercise 3: Full Polish Comparison
**Difficulty:** Easy
**Description:** Create a toggle that enables/disables all juice effects at once, so you can compare the game with and without polish.
**Requirements:**
1. Press **F2** to toggle all juice effects on/off.
2. When disabled: no screen shake, no hit stop, no particles, no damage numbers, no squash/stretch.
3. When enabled: all effects active (default).
4. Display "JUICE: ON" or "JUICE: OFF" in the UI corner.
5. Play the game for 30 seconds with juice off, then toggle on. Notice the dramatic difference.
**Hints:**
- Create a static `bool JuiceEnabled = true` that all effect systems check before triggering.
- Wrap each effect call in an `if (JuiceSettings.Enabled)` check.
- Toggle with: `if (Input.IsActionJustPressed("toggle_juice")) JuiceSettings.Enabled = !JuiceSettings.Enabled;`
