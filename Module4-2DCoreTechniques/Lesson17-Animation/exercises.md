# Lesson 17: Exercises

## Exercise 1: Hurt Animation

Add a "hurt" animation that flashes the player red briefly when the H key is pressed.
This simulates taking damage.

**Requirements:**
- When the player presses H, the ColorRect briefly turns red, then returns to blue
- The flash should last approximately 0.2 seconds
- During the flash, normal animation should be paused (the hurt animation has priority)
- After the flash completes, normal animation resumes

**Hints:**
- Use a Tween for simplicity:
  ```csharp
  var tween = CreateTween();
  tween.TweenProperty(colorRect, "color", new Color(1, 0, 0), 0.05);
  tween.TweenProperty(colorRect, "color", originalColor, 0.15);
  ```
- Alternatively, create a "hurt" animation in the AnimationPlayer with two keyframes
- Use the `AnimationFinished` signal or a flag (`_isHurt`) to block normal animations
  during the flash
- Check for the H key: `Input.IsKeyPressed(Key.H)` or set up a custom input action

**Expected behavior:**
- Player moves normally with color-changing animation
- Press H: player flashes red for ~0.2 seconds
- After the flash, normal color animation resumes
- Can press H while moving or while idle

---

## Exercise 2: Charge Animation

Add a "charge" animation that gradually changes the player's color over time while
a key is held. This simulates charging up an attack or ability.

**Requirements:**
- While the player holds the C key, the ColorRect gradually changes from blue to
  bright white over 2 seconds
- Releasing C before fully charged resets the color back to blue
- When fully charged (held for 2 seconds), print "Fully charged!" and flash green
- After the flash, return to blue and reset the charge

**Hints:**
- Track charge progress with a float: `_chargeProgress` (0.0 to 1.0)
- Each frame while C is held, increment: `_chargeProgress += (float)delta / ChargeDuration`
- Use `Color.Lerp()` or manually interpolate between blue and white:
  ```csharp
  Color chargeColor = startColor.Lerp(new Color(1, 1, 1), _chargeProgress);
  ```
- When C is released, reset `_chargeProgress = 0` and restore the original color
- When `_chargeProgress >= 1.0`, trigger the fully-charged effect

**Expected behavior:**
- Hold C: player gradually turns from blue to white over 2 seconds
- Release C early: player immediately returns to blue
- Hold C for 2 full seconds: "Fully charged!" prints, player flashes green, then
  returns to blue
