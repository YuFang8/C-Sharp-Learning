# Lesson 27 Exercises

## Exercise 1: Weapon Upgrades

**Difficulty:** Hard

**Description:** Add collectible power-ups that enhance the player's weapon. Two types: fire rate boost and spread shot.

**Requirements:**
1. **Fire Rate Boost** (green square, 16x16):
   - Halves the fire rate cooldown for 10 seconds.
   - Spawns at a random position every 15 seconds.
2. **Spread Shot** (orange square, 16x16):
   - Fires 3 bullets in a fan pattern (center + 15 degrees up + 15 degrees down).
   - Lasts 10 seconds.
   - Spawns at a random position every 20 seconds.
3. Only one power-up of each type active at a time.
4. Power-ups disappear after 8 seconds if not collected.
5. Visual feedback: player changes color while powered up.

**Hints:**
- Add state variables to ShootingPlayer:
  ```csharp
  private float _currentFireRate;
  private int _spreadLevel = 0;
  private Timer _powerUpTimer;
  ```
- Modify the `Shoot()` method to check spread level:
  ```csharp
  if (_spreadLevel >= 1)
  {
      float spreadAngle = Mathf.DegToRad(15.0f);
      for (int i = -1; i <= 1; i++)
      {
          var bullet = BulletScene.Instantiate<Bullet>();
          bullet.Position = muzzlePos;
          bullet.Direction = mouseDir.Rotated(i * spreadAngle);
          bullet.Rotation = bullet.Direction.Angle();
          GetTree().Root.AddChild(bullet);
      }
  }
  ```
- Add public methods to ShootingPlayer: `ApplyFireRateBoost()` and `ApplySpreadShot()`.

**What You Will Learn:**
- Power-up systems and temporary buffs
- Modifying gameplay parameters at runtime
- Timer-based expiration mechanics
- Creating nodes programmatically
