# Lesson 28 Exercises

## Exercise 1: Boss Enemy

**Difficulty:** Hard

**Description:** Add a boss enemy that appears every 5 waves. The boss is a large red square with 200 HP, moves slower, and shoots bullets back at the player.

**Requirements:**
1. Create a new scene `Boss.tscn`:
   - **CharacterBody2D** root, 56x56 red ColorRect (double size of normal enemy).
   - Dark red color `Color(0.8, 0, 0, 1)` to distinguish from normal enemies.
   - Collision layer: 2 (enemies), mask: 1 (player).
2. Boss stats: 200 HP, Speed 40 (half of normal enemy), worth 500 points.
3. The boss chases the player like normal enemies but slower.
4. The boss shoots a bullet at the player every 1.5 seconds.
5. Display the boss HP above its head using a Label.
6. In GameManager, spawn the boss at the start of every 5th wave (wave 5, 10, 15...).
7. The boss wave can also include normal enemies.

**Hints:**
- Create a `Boss.cs` script that extends CharacterBody2D.
- Add a Timer for shooting:
  ```csharp
  _shootTimer = new Timer();
  _shootTimer.WaitTime = 1.5f;
  _shootTimer.Timeout += ShootAtPlayer;
  AddChild(_shootTimer);
  _shootTimer.Start();
  ```
- For the boss bullet, you can reuse the same Bullet scene but set its collision layer to 2 (enemies) and mask to 1 (player) so it hits the player instead of enemies.
- In GameManager, check `_wave % 5 == 0` in `StartWave()`:
  ```csharp
  if (_wave % 5 == 0)
  {
      SpawnBoss();
  }
  ```
- Add a health Label as a child node:
  ```csharp
  _healthLabel = new Label();
  _healthLabel.Position = new Vector2(-30, -40);
  AddChild(_healthLabel);
  ```

**What You Will Learn:**
- Creating varied enemy types with different behaviors
- Reusing scenes with different configurations
- Boss design patterns (high HP, special attacks, visual distinction)
- Adding dynamic UI elements to game objects
