# Lesson 31 Exercises

## Exercise 1: Replay System (Advanced Command Pattern)
**Difficulty:** Hard
**Description:** Record all player actions during a game session and replay them automatically.
**Requirements:**
1. Create a `ReplayRecorder` that stores all commands with their timestamps (relative to game start).
2. Create a `ReplayPlayer` that executes stored commands at the correct times.
3. When the player dies, offer a "Watch Replay" button.
4. During replay:
   - Spawn a ghost player (semi-transparent) that follows the recorded commands.
   - The ghost should move and shoot exactly as the player did.
   - Display "REPLAY" text on screen.
5. Replay speed: normal (1x), fast (2x), slow (0.5x) -- toggle with number keys 1/2/3.
**Hints:**
- Create a `TimestampedCommand` class with `float Timestamp` and `ICommand Command`.
- The replay player tracks `_currentCommandIndex` and `_elapsedTime`.
- Multiply `delta` by the replay speed factor for time scaling.
- For the ghost player, duplicate the Player scene and set `Modulate = new Color(1, 1, 1, 0.4f)`.

## Exercise 2: Flyweight Pattern for Bullets
**Difficulty:** Medium
**Description:** Optimize bullet memory usage by sharing common data (speed, damage, color) across all bullets of the same type.
**Requirements:**
1. Create a `BulletData` class (the flyweight) that holds shared properties: `Speed`, `Damage`, `Color`, `Size`.
2. Create a `BulletDataLibrary` singleton that stores named bullet types:
   - `"standard"` -- speed 800, damage 10, yellow, 16x4
   - `"heavy"` -- speed 400, damage 30, red, 24x8
   - `"rapid"` -- speed 1200, damage 5, green, 12x3
3. Modify the `Bullet` class to reference a `BulletData` instead of storing its own speed/damage.
4. When the pool activates a bullet, it receives a `BulletData` reference.
5. Log memory savings: `"Using N bullet instances with 3 shared data objects"`.
**Hints:**
- Use `init` keyword for flyweight properties: `public float Speed { get; init; }`.
- The library is a static class with a `Dictionary<string, BulletData>`.
