# Lesson 58 Exercises

## Exercise 1: Complete Polish Pass

**Difficulty:** Hard

**Description:** Perform a full polish pass on the roguelike, addressing visual quality, game feel, and usability.

**Requirements:**
1. **Smooth camera**: Add camera limits so it does not show areas outside the dungeon.
2. **Tooltip system**: Hovering over items shows their description.
3. **Minimap improvements**: Show enemy dots (red) and item dots (yellow) on the minimap.
4. **Transition effects**: Fade to black when descending stairs or dying.
5. **Floor notification**: Show "Floor X" text that fades in and out when entering a new floor.
6. **Health bars on enemies**: Small health bars above enemies that only appear when damaged.
7. **Particle effects**: Add dust particles when the player moves.
8. **Input feedback**: Show button prompts near interactable objects (e.g., "Press E to pick up").

**Hints:**
- For camera limits, set `LimitLeft`, `LimitRight`, `LimitTop`, `LimitBottom` on the Camera2D.
- For fade transitions, use a `ColorRect` covering the full screen with a Tween on its alpha.
- For enemy health bars, add a `ProgressBar` child to the enemy that updates on `TakeDamage`.
- For dust particles, use a `GpuParticles2D` or spawn small ColorRects that shrink and fade.

**Deliverable:**
A polished build of the roguelike with all 8 improvements implemented. This is your portfolio piece -- make it feel as complete and professional as possible.

## Solutions

No pre-built solution files for this exercise. This is an open-ended polish pass where you apply all the techniques learned throughout the course.
