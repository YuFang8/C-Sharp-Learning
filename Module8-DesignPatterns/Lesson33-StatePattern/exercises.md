# Lesson 33 Exercises

## Exercise 1: Strategy Pattern for Enemy AI
**Difficulty:** Medium
**Description:** Replace the fixed enemy behaviors with interchangeable strategy objects that can be swapped at runtime.
**Requirements:**
1. Create an `IMovementStrategy` interface with `Vector2 CalculateMovement(BaseEnemy enemy, Node2D target, double delta)`.
2. Implement four strategies:
   - `DirectChaseStrategy` -- moves straight toward the target
   - `StrafeStrategy` -- circles around the target
   - `FleeStrategy` -- moves away from the target
   - `PatrolStrategy` -- moves between waypoints
3. Enemies can switch strategies mid-game. For example:
   - Chasers switch to `FleeStrategy` when below 25% health.
   - Strafers switch to `DirectChaseStrategy` for 2 seconds when they take damage.
4. Display the current strategy name above each enemy using a Label.
**Hints:**
- Inject the strategy into the enemy: `public IMovementStrategy MovementStrategy { get; set; }`
- In `_PhysicsProcess`, delegate movement to the strategy: `Velocity = MovementStrategy.CalculateMovement(this, target, delta);`

## Exercise 2: Pattern Identification Challenge
**Difficulty:** Easy
**Description:** Analyze real game code scenarios and identify which design patterns are being used. No coding required -- this is a conceptual exercise.
**Requirements:**
For each scenario, identify the primary design pattern, explain why it is appropriate, and describe one alternative approach.

**Scenario A:** A game has a `SoundManager` class. Only one instance exists. Every script calls `SoundManager.Play("explosion")`.

**Scenario B:** When the player's health changes, three different UI elements update independently. None know about each other.

**Scenario C:** A top-down shooter pre-creates 50 particles at startup, showing/hiding them as needed.

**Scenario D:** A strategy game lets the player issue commands with Ctrl+Z undo. Each command stores enough info to reverse itself.

**Scenario E:** An RPG has enemies with wandering/pursuing/fleeing/sleeping behaviors as separate classes.

**Scenario F:** A tower defense game creates towers via `TowerFactory.Create("ArcherTower")`.

**Scenario G:** A character has base attack + Fire Sword + Poison Enchantment stacking as wrappers.

**Expected Format:**
```
Scenario X:
Pattern: [Name]
Why: [1-2 sentences]
Alternative: [1-2 sentences]
```
