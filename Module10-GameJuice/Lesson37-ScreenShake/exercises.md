# Lesson 37 Exercises

## Exercise 1: Enemy Death Explosion
**Difficulty:** Medium
**Description:** Create a dramatic enemy death effect that combines particles, screen shake, and hit stop for maximum impact.
**Requirements:**
1. When an enemy dies (health reaches 0), trigger ALL of these simultaneously:
   - **Explosion particles**: 24 particles, larger and faster than hit particles.
   - **Strong screen shake**: Intensity 0.5 (vs 0.2 for normal hit), duration 0.25s.
   - **Long hit stop**: Duration 0.08s at timeScale 0.02 (vs 0.04s at 0.05 for normal hit).
   - **Big damage number**: Show the score value in red, larger than normal.
2. The explosion particles should be red/orange colored.
3. Compare the feel of killing an enemy with and without these effects.
**Hints:**
- Create a separate `Die()` method in Enemy.cs.
- Use `ParticleSpawner.SpawnExplosion()` for larger particle bursts.
- Access the camera via `GetTree().GetFirstNodeInGroup("Player")?.GetNode<ScreenShake>("Camera2D")`.
- The combination of all three effects at the SAME INSTANT creates the powerful feeling.

## Exercise 2: Trauma-Based Shake System
**Difficulty:** Hard
**Description:** Replace the simple shake intensity with a trauma-based system where multiple rapid hits stack for increasingly violent shaking.
**Requirements:**
1. Track "trauma" (0.0 to 1.0) instead of a single shake intensity.
2. Each hit adds trauma (e.g., +0.2 per hit).
3. Shake intensity = trauma squared (exponential curve).
4. Trauma decays over time (e.g., 1.5 per second).
5. Multiple rapid hits stack for increasingly violent shaking.
**Hints:**
- Add `_trauma` field and `AddTrauma(float amount)` method.
- In `_Process`: `float shake = _trauma * _trauma;` for exponential feel.
- Clamp trauma to 1.0 maximum: `_trauma = Mathf.Min(_trauma + amount, 1.0f);`
