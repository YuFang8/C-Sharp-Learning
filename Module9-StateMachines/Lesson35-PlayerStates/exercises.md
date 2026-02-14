# Lesson 35 Exercises

## Exercise 1: Hurt State for the Enemy
**Difficulty:** Medium
**Description:** Add a Hurt state that briefly stuns the enemy after taking damage. During the stun, the enemy cannot move or attack.
**Requirements:**
1. Create `res://scripts/EnemyStates/HurtState.cs` implementing `IState`.
2. Duration: 0.5 seconds (brief stun).
3. Enemy turns white during the stun.
4. Apply a knockback effect: push the enemy away from the player at 200 speed.
5. Knockback velocity decelerates over the stun duration using `Lerp`.
6. After the stun ends: if the enemy is still alive, transition to Chase (if player is in range) or Patrol. If health is zero, transition to Death (see next exercise) or call `QueueFree()`.
7. Modify `Enemy.TakeDamage()` to transition to the Hurt state instead of just flashing.
**Hints:**
- Knockback direction: `Vector2 knockbackDir = (_enemy.GlobalPosition - _enemy.PlayerNode.GlobalPosition).Normalized();`
- Decelerate with Lerp in PhysicsUpdate: `_enemy.Velocity = _enemy.Velocity.Lerp(Vector2.Zero, 0.1f);`

## Exercise 2: Death State with Fade-Out Effect
**Difficulty:** Medium
**Description:** Add a Death state for the enemy that plays a fade-out animation before removing the enemy from the scene.
**Requirements:**
1. Create `res://scripts/EnemyStates/DeathState.cs` implementing `IState`.
2. Duration: 0.6 seconds.
3. During this time, the enemy shrinks (scale from 1.0 to 0.1) and fades to transparent.
4. The enemy cannot move and collision is disabled.
5. After the animation completes, call `QueueFree()`.
6. Disable collision on Enter: `_enemy.CollisionLayer = 0; _enemy.CollisionMask = 0;`
7. Use `SetParallel(true)` for simultaneous scale and fade tweens.
8. Modify the Hurt state so that when the stun ends and `Health <= 0`, transition to Death.
**Hints:**
- Use `_enemy.CreateTween()` with `SetParallel(true)` for simultaneous scale and modulate tweens.
- The `modulate` property affects the entire node tree's appearance.
