# Lesson 55 Exercises

## Exercise 1: Ranged Enemies

**Difficulty:** Hard

**Description:** Add a new enemy type, the Archer, that attacks from a distance by shooting projectiles.

**Requirements:**
1. Create an `ArcherAI` that extends `BaseEnemy`.
2. The Archer is a purple square (24x24) with moderate HP (35) and low attack (7).
3. The Archer keeps distance from the player (prefers to stay 150-200 pixels away).
4. Every 2 seconds, the Archer shoots a projectile toward the player.
5. Projectiles are small Area2D nodes that travel in a straight line and deal damage on contact.
6. If the player gets too close (within 60 pixels), the Archer runs away.

**Hints:**
- Override `UpdateAI` to implement flee/shoot behavior:
  ```csharp
  protected override void UpdateAI(double delta)
  {
      float distance = GlobalPosition.DistanceTo(Target.GlobalPosition);

      if (distance < _fleeDistance)
          FleeFromPlayer(delta);
      else if (distance > _preferredDistance)
          ChasePlayer(delta);
      else
          ShootAtPlayer(delta);
  }
  ```

---

## Exercise 2: Status Effects

**Difficulty:** Hard

**Description:** Add a status effect system with Poison, Slow, and Burn effects.

**Requirements:**
1. **Poison**: Deals 2 damage per second for 5 seconds. Green visual indicator.
2. **Slow**: Reduces speed by 50% for 3 seconds. Blue visual indicator.
3. **Burn**: Deals 4 damage per second for 3 seconds. Orange visual indicator.
4. Enemies can inflict status effects with their attacks (e.g., Slimes apply Poison).
5. Display active status effects on the HUD with remaining duration.
6. Same-type effects refresh duration instead of stacking.

**Hints:**
- Create a `StatusEffect` class with Duration, TickInterval, DamagePerTick, SpeedMultiplier.
- Add a `StatusEffectManager` component to the player that processes active effects each frame.

## Solutions

Solution files are provided in the `solutions/` directory:
- `StatusEffectSystem.cs` -- Status effect system
