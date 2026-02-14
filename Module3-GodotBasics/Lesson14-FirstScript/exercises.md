# Lesson 14: Exercises

## Exercise 1: Screen Wrapping

Make the player wrap around the screen edges. When the player moves off the right
side of the screen, it should appear on the left side, and vice versa. Same for
top and bottom.

**Hints:**
- The viewport size is 800x600 (set in project.godot)
- You can get the viewport size with `GetViewportRect().Size`
- Check if `Position.X` is greater than the viewport width or less than 0
- Wrap Y the same way

**Expected behavior:**
- Moving right past x=800 teleports the player to x=0
- Moving left past x=0 teleports the player to x=800
- Same logic for top/bottom with y=0 and y=600

---

## Exercise 2: Speed Boost

Add a speed boost feature. When the player holds Shift, they move at 2x speed.

**Hints:**
- Use `Input.IsActionPressed("ui_text_submit_shift")` or check `Input.IsKeyPressed(Key.Shift)`
- A simpler approach: create a `BoostMultiplier` variable that is normally 1.0
  but becomes 2.0 when Shift is held
- Apply the multiplier to your movement calculation

**Expected behavior:**
- Normal movement at 200 pixels/second
- Holding Shift increases movement to 400 pixels/second
- Releasing Shift returns to normal speed

---

## Exercise 3: Face Movement Direction

Make the player rotate to face the direction it is moving. When the player stops
moving, it should keep its last rotation.

**Hints:**
- Use `Mathf.Atan2(direction.Y, direction.X)` to get the angle from a direction
  vector
- `Rotation` is in radians in Godot
- Only update rotation when the direction vector is not zero (so the player keeps
  facing the last direction when stopped)

**Expected behavior:**
- Moving right: player faces right (0 degrees)
- Moving down: player faces down (90 degrees)
- Moving left: player faces left (180 degrees)
- Moving up: player faces up (270 degrees / -90 degrees)
- Stopping: player keeps facing the last movement direction
