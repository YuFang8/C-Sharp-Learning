# Lesson 16: Exercises

## Exercise 1: Double Jump

Add a double jump to the platform player. The player can jump once from the ground,
and then jump one additional time while in the air.

**Requirements:**
- The player can jump normally when on the floor
- While in the air, the player can jump one more time
- After the second jump, no more jumps until landing on the floor again
- Landing on the floor resets the jump counter

**Hints:**
- Add a `_jumpCount` variable initialized to 0
- When on the floor, reset `_jumpCount = 0`
- When jump is pressed and `_jumpCount < 2`, allow the jump and increment the counter
- The double jump velocity can be the same as the first jump, or slightly weaker

**Expected behavior:**
- On the ground, press Space to jump (jump count goes to 1)
- In the air, press Space again to double jump (jump count goes to 2)
- No more jumps until you land
- Landing resets jump count to 0

---

## Exercise 2: Wall Slide

Add wall sliding to the platform player. When the player is in the air and pressing
against a wall, they should slide down slowly instead of falling at full speed.

**Requirements:**
- Detect when the player is touching a wall using `IsOnWall()`
- When airborne and pressing into a wall, reduce the fall speed
- The wall slide speed should be much slower than normal gravity (e.g., 50 pixels/sec)
- Visual feedback: you can print "Wall sliding!" to the console

**Hints:**
- `IsOnWall()` returns true when the character is pushing against a wall
- Check that the player is not on the floor (wall slide only happens in the air)
- Check that the player is pressing in the direction of the wall
- Cap `velocity.Y` during wall slide: `velocity.Y = Mathf.Min(velocity.Y, WallSlideSpeed)`
- `GetWallNormal()` returns the direction away from the wall

**Expected behavior:**
- Jump and move into a wall
- While pressing against the wall in the air, the player slides down slowly
- Releasing the direction key resumes normal gravity
- Landing on the floor stops the wall slide

---

## Exercise 3: Dash

Add a dash ability. When the player presses Shift, they burst forward in their
current facing direction. The dash has a cooldown to prevent spamming.

**Requirements:**
- Press Shift to dash in the current horizontal direction
- Dash speed: 600 pixels/second (or some high burst)
- Dash duration: 0.15 seconds
- Cooldown: 0.5 seconds (cannot dash again until cooldown expires)
- During the dash, gravity should be temporarily disabled (optional but feels better)

**Hints:**
- Track state with `_isDashing` (bool), `_dashTimer` (float), `_dashCooldown` (float)
- When Shift is pressed and cooldown is 0, start the dash
- During the dash, override velocity.X with dash speed and ignore normal input
- Count down the dash timer; when it reaches 0, stop dashing
- Count down the cooldown timer separately
- Track facing direction: update a `_facingDirection` variable based on input

**Expected behavior:**
- Press Shift while moving right: burst to the right at high speed for 0.15 seconds
- After the dash, normal movement resumes
- Cannot dash again for 0.5 seconds
- If standing still, dash in the last-faced direction
