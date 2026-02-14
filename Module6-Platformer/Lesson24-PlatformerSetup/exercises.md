# Lesson 24 Exercises

## Exercise 1: Double Jump

**Difficulty:** Medium

**Description:** Allow the player to jump a second time while in the air.

**Requirements:**
1. The player can jump once from the ground (normal jump).
2. While in the air, the player can press jump again for a second jump.
3. No more than 2 jumps total before landing.
4. When the player lands on the floor, their jump count resets.
5. Visual feedback: the player turns purple when all jumps are used.

**Hints:**
- Add a `_jumpsRemaining` counter and a `MaxJumps` export variable (default 2).
- In `_PhysicsProcess`, when `IsOnFloor()` is true, reset `_jumpsRemaining = MaxJumps`.
- Change the jump condition from:
  ```csharp
  if (Input.IsActionJustPressed("jump") && IsOnFloor())
  ```
  to:
  ```csharp
  if (Input.IsActionJustPressed("jump") && _jumpsRemaining > 0)
  {
      velocity.Y = JumpVelocity;
      _jumpsRemaining--;
  }
  ```
- Add color feedback:
  - Blue on ground (all jumps available)
  - Light blue in air with jumps remaining
  - Purple in air with no jumps remaining

**What You Will Learn:**
- Counter-based ability systems
- State-dependent behavior (ground vs air)
- The distinction between `IsActionJustPressed` (one frame) and `IsActionPressed` (held)
