# Lesson 36 Exercises

## Exercise 1: Hurt State for the Enemy
**Difficulty:** Medium
**Description:** Add a Hurt state that briefly stuns the enemy after taking damage, with knockback that decelerates over time.
**Requirements:**
1. Create `res://scripts/EnemyStates/HurtState.cs` implementing `IState`.
2. Duration: 0.5 seconds. Enemy turns white. Knockback pushes enemy away from player at 200 speed.
3. Knockback decelerates using `Lerp` in PhysicsUpdate.
4. After stun: if alive, transition to Chase (if player nearby) or Patrol. If dead, transition to Death.
5. Modify `Enemy.TakeDamage()` to transition to Hurt state.
**Hints:**
- `_enemy.Velocity = _enemy.Velocity.Lerp(Vector2.Zero, 0.1f);`
- Knockback direction: `(_enemy.GlobalPosition - _enemy.PlayerNode.GlobalPosition).Normalized()`

## Exercise 2: Death State with Fade-Out
**Difficulty:** Medium
**Description:** Add a Death state that plays a shrink and fade animation before removing the enemy.
**Requirements:**
1. Create `res://scripts/EnemyStates/DeathState.cs` implementing `IState`.
2. Duration: 0.6 seconds. Enemy shrinks to scale 0.1 and fades to transparent simultaneously.
3. Disable collision on Enter. Call `QueueFree()` when animation completes.
4. Use `SetParallel(true)` for simultaneous scale and modulate tweens.
5. Chain with Hurt state: Hurt -> Death when health reaches zero.
**Hints:**
- `var tween = _enemy.CreateTween(); tween.SetParallel(true);`
- Tween both `scale` and `modulate` properties simultaneously.
- `_enemy.CollisionLayer = 0; _enemy.CollisionMask = 0;` to disable collision.

## Exercise 3: Enhanced Patrol with Waypoints
**Difficulty:** Hard
**Description:** Replace the random patrol target system with a configurable waypoint path that enemies follow in sequence.
**Requirements:**
1. Define waypoints as an array of Vector2 positions on the Enemy node.
2. The enemy moves to each waypoint in order, then loops back to the first.
3. Add a configurable wait time at each waypoint.
4. Draw the patrol path using `_Draw()` or Line2D for debugging.
5. Allow switching between random patrol and waypoint patrol modes.
**Hints:**
- Use `[Export] public Vector2[] Waypoints` on the Enemy script.
- Track `_currentWaypointIndex` and increment on arrival.
- Loop with modulo: `_currentWaypointIndex = (_currentWaypointIndex + 1) % _waypoints.Length;`
