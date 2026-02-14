# Lesson 18: Exercises

## Exercise 1: Flee Behavior

Add a flee behavior to the chase enemy. When the enemy's health drops below 20%,
it should run away from the player instead of chasing.

**Requirements:**
- Add a `Health` and `MaxHealth` property to the chase enemy
- When `Health < MaxHealth * 0.2`, the enemy switches to a Flee state
- In the Flee state, the enemy moves in the opposite direction from the player
- Flee speed should be faster than chase speed (e.g., 120 vs 80)
- Print "Enemy is fleeing!" when entering the flee state

**Hints:**
- Add a new state to your state machine: `EnemyState.Flee`
- The flee direction is the opposite of the chase direction:
  ```csharp
  float fleeDirection = Mathf.Sign(Position.X - _player.Position.X);  // away from player
  ```
- For testing, you can reduce health with a timer or keyboard shortcut
- Add `if (Input.IsKeyPressed(Key.K)) Health -= 10;` for easy testing

**Expected behavior:**
- Enemy chases player normally when healthy
- Press K a few times to reduce enemy health
- When health drops below 20%, enemy runs away from the player
- Enemy moves faster when fleeing than when chasing

---

## Exercise 2: Patrol with Random Pauses

Modify the patrol enemy to randomly pause during its patrol. The enemy should stop
for a random duration (1-3 seconds), then resume walking.

**Requirements:**
- While patrolling, there is a random chance to pause at each turnaround point
- The pause duration is random: between 1.0 and 3.0 seconds
- During the pause, the enemy stands still (velocity.X = 0)
- After the pause, the enemy resumes patrolling
- Print "Pausing..." when stopping and "Resuming patrol" when starting again

**Hints:**
- Use a `_pauseTimer` variable: when > 0, the enemy is paused
- At each turnaround point, randomly decide to pause:
  ```csharp
  if (GD.Randf() < 0.5f)  // 50% chance
  {
      _pauseTimer = (float)GD.RandRange(1.0, 3.0);
  }
  ```
- Count down the timer each frame: `_pauseTimer -= (float)delta`
- Skip movement while `_pauseTimer > 0`

**Expected behavior:**
- Enemy patrols back and forth as usual
- At some turnaround points, the enemy stops for 1-3 seconds
- After pausing, it continues patrolling
- The pauses are random (not every turnaround triggers a pause)

---

## Exercise 3: Combined AI

Create a smart enemy that combines patrol, chase, and flee behaviors using a state
machine.

**Requirements:**
- **Patrol**: Enemy walks back and forth (default behavior)
- **Chase**: When player is within 250 pixels, enemy chases the player
- **Flee**: When health is below 20% and player is near, enemy runs away
- **Idle**: When enemy stops fleeing (player is far enough), it idles for 2 seconds
  before resuming patrol

**State transitions:**
```
Patrol --> Chase (player within 250px)
Chase --> Patrol (player beyond 350px)
Chase --> Flee (health < 20%)
Flee --> Idle (player beyond 400px)
Idle --> Patrol (after 2 seconds)
```

**Hints:**
- Use an enum: `Patrol, Chase, Flee, Idle`
- Have a separate `UpdateState()` method that handles transitions
- Have separate process methods: `ProcessPatrol()`, `ProcessChase()`, `ProcessFlee()`, `ProcessIdle()`
- For the Idle timer, use a `_idleTimer` countdown

**Expected behavior:**
- Enemy patrols back and forth
- Player approaches: enemy starts chasing
- Player retreats far enough: enemy returns to patrol
- Enemy health drops below 20%: enemy flees
- Player stops chasing: enemy idles, then returns to patrol
