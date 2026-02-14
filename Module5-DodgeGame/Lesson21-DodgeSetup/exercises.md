# Lesson 21 Exercises

## Exercise 1: Shield Power-Up

**Difficulty:** Medium

**Description:** Add a green shield power-up that spawns randomly on screen. When the player collects it, they become invincible for 3 seconds.

**Requirements:**
1. A green square (20x20) appears at a random screen position every 8 seconds.
2. If the player touches the shield, they gain 3 seconds of invincibility.
3. While shielded, the player's color changes to green and pulses (alpha oscillates).
4. While shielded, enemy collisions are ignored.
5. The shield pick-up disappears after 5 seconds if not collected.

**Hints:**
- Add a `_shielded` boolean and a `Timer` to the Player script.
- In `OnBodyEntered`, check `if (_shielded) return;` before processing the hit.
- Use `Mathf.Sin()` with time to create the pulsing alpha effect.
- In Main.cs, create a new `Timer` for shield spawning. Build the shield Area2D in code using `new Area2D()`, `new ColorRect()`, and `new CollisionShape2D()`.
- Add shields to a group called `"shields"` so you can clean them up on game restart.

**What You Will Learn:**
- Creating nodes dynamically in code (procedural scene building)
- Timer-based power-up mechanics
- Boolean state flags for gameplay effects
- Using `Mathf.Sin()` for visual effects
