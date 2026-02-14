# Lesson 30 Exercises

## Exercise 1: Event Bus (Advanced Observer via Singleton)
**Difficulty:** Hard
**Description:** Create a centralized Event Bus singleton that any system can publish to or subscribe to, without needing a direct reference to the publisher.
**Requirements:**
1. Create an `EventBus` singleton with methods:
   - `Subscribe<T>(Action<T> handler)` -- listen for events of type T
   - `Publish<T>(T eventData)` -- broadcast an event to all subscribers
   - `Unsubscribe<T>(Action<T> handler)` -- stop listening
2. Define event classes:
   - `EnemyKilledEvent` with `EnemyType Type`, `int ScoreValue`, `Vector2 Position`
   - `PlayerDamagedEvent` with `int Damage`, `int RemainingHealth`
   - `WaveCompletedEvent` with `int WaveNumber`, `int EnemiesDefeated`
3. Refactor the HUD to subscribe to `EventBus` instead of directly to `GameManager`.
4. Add a `ComboTracker` that listens for `EnemyKilledEvent` and awards bonus points for rapid kills (3 kills within 2 seconds = combo bonus).
**Hints:**
- Use a `Dictionary<Type, List<Delegate>>` to store subscribers.
- For the combo tracker, maintain a `List<float>` of kill timestamps and check if 3 or more fall within a 2-second window.

## Exercise 2: Object Pool Statistics Dashboard
**Difficulty:** Medium
**Description:** Add a visual dashboard that shows real-time object pool statistics, helping you understand pool behavior.
**Requirements:**
1. Display in the top-right corner:
   - Bullet pool: `Active: 5 / Available: 15 / Total: 20`
   - Enemy count: `Alive: 8 / Spawned: 12`
   - FPS counter
2. Update the display every frame.
3. Color-code the bullet pool status:
   - Green: more than 50% available
   - Yellow: 25-50% available
   - Red: less than 25% available (pool is stressed)
4. Add a pool `HighWaterMark` that tracks the maximum simultaneous active count.
5. Toggle the dashboard visibility with the **F3** key.
**Hints:**
- Add `ActiveCount` and `HighWaterMark` properties to `ObjectPool<T>`.
- Use `Engine.GetFramesPerSecond()` for the FPS counter.
- Create a `PoolDashboard` script attached to a Label in the UI.
