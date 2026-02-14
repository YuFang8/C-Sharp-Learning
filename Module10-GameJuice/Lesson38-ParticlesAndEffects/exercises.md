# Lesson 38 Exercises

## Exercise 1: Landing Dust Effect
**Difficulty:** Easy
**Description:** Spawn a puff of dust particles when the player stops moving after going fast.
**Requirements:**
1. Track whether the player was moving fast (velocity above 150 threshold).
2. When the player stops AND was previously moving fast, spawn dust particles at the player's feet.
3. The dust: 8 translucent gray particles, 180-degree spread, low velocity (20-50), brief lifetime (0.4s), slight downward gravity.
4. Dust appears at player's feet position (offset Y by +16 from center).
**Hints:**
- Add `_wasFastMoving` and `_fastMoveThreshold = 150.0f` to Player.cs.
- Check: `if (!isMoving && _wasMoving && _wasFastMoving)` then spawn dust.
- Track: `_wasFastMoving = Velocity.Length() > _fastMoveThreshold;`

## Exercise 2: Bullet Trail Effect
**Difficulty:** Medium
**Description:** Add a fading trail behind bullets as they fly using small colored rectangles.
**Requirements:**
1. Every 30 milliseconds, the bullet spawns a small `ColorRect` at its current position.
2. Each trail piece: size 4x2, semi-transparent yellow, fades to transparent orange over 0.2s, shrinks to scale 0.1, self-destructs.
3. Trail is added to the scene root (not as a bullet child), so it stays in place.
**Hints:**
- Use a trail timer: `_trailTimer += (float)delta; if (_trailTimer >= 0.03f) { SpawnTrailParticle(); _trailTimer = 0f; }`
- Create a ColorRect, add to `GetTree().Root`, tween its modulate and scale, then QueueFree via TweenCallback.
- Use `SetParallel(true)` for simultaneous fade and shrink, then `SetParallel(false)` for the cleanup callback.
