# Lesson 32 Exercises

## Exercise 1: Decorator Pattern for Weapons
**Difficulty:** Hard
**Description:** Use the Decorator pattern to create stackable weapon modifiers that change bullet behavior.
**Requirements:**
1. Create a base `IWeapon` interface with `Shoot(Vector2 position, Vector2 direction)` and `GetDescription()`.
2. Create a `BasicWeapon` that fires a single bullet.
3. Create decorators that wrap an existing weapon:
   - `SpreadShotDecorator` -- fires 3 bullets in a fan pattern
   - `RapidFireDecorator` -- halves the fire rate cooldown
   - `PiercingDecorator` -- bullets pass through enemies instead of stopping
   - `DoubleDamageDecorator` -- doubles bullet damage
4. Decorators should stack. For example: `new SpreadShotDecorator(new DoubleDamageDecorator(new BasicWeapon()))` fires 3 double-damage bullets.
5. Collect power-ups (colored squares) to add decorators. Each power-up lasts 10 seconds.
**Hints:**
- The decorator base class wraps an `IWeapon _inner` and delegates `Shoot()` to it.
- For spread shot, rotate the direction by +/- 15 degrees: `direction.Rotated(Mathf.DegToRad(15))`.

## Exercise 2: Builder Pattern for Waves
**Difficulty:** Medium
**Description:** Use the Builder pattern to construct complex wave configurations with a fluent API.
**Requirements:**
1. Create a `WaveBuilder` class with methods: `AddChasers(int)`, `AddStrafers(int)`, `AddTurrets(int)`, `SetSpawnDelay(float)`, `SetBossWave(bool)`, `Build()`.
2. Create a `WaveConfig` class that stores the configuration.
3. Create a `WaveDirector` that builds predefined wave sequences (waves 1-3: mostly chasers, 4-6: mix, 7-9: all types, 10: boss wave).
4. Replace the current wave spawning with the builder system.
**Hints:**
- Each builder method returns `this` for fluent chaining.
- Use `Queue<EnemyType>` in the wave config to determine spawn order.
- The director is a static class with a `BuildWave(int waveNumber)` method.
