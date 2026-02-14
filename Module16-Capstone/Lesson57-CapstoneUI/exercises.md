# Lesson 57 Exercises

## Exercise 1: Minimap Fog of War

**Difficulty:** Hard

**Description:** Add fog of war to the minimap. Only areas the player has visited are visible.

**Requirements:**
1. Start with the entire minimap blacked out (fog of war).
2. As the player moves, reveal a 5-tile radius around their position.
3. Revealed areas stay visible permanently (even after the player leaves).
4. Enemies and items in unrevealed areas are not shown on the minimap.
5. The fog of war state persists for the current floor (but resets on new floors).

**Hints:**
- Use a boolean 2D array to track revealed tiles:
  ```csharp
  private bool[,] _revealed;

  public void RevealArea(int centerX, int centerY, int radius)
  {
      for (int x = centerX - radius; x <= centerX + radius; x++)
      {
          for (int y = centerY - radius; y <= centerY + radius; y++)
          {
              if (x >= 0 && x < _width && y >= 0 && y < _height)
              {
                  float distance = new Vector2(x - centerX, y - centerY).Length();
                  if (distance <= radius)
                      _revealed[x, y] = true;
              }
          }
      }
  }
  ```
- When rendering the minimap, use a dark color for unrevealed tiles.

---

## Exercise 2: Procedural Room Templates

**Difficulty:** Hard

**Description:** Replace the simple rectangular rooms with predefined room templates that are randomly selected and placed.

**Requirements:**
1. Create at least 6 room templates of varying sizes and shapes.
2. Templates can include:
   - L-shaped rooms
   - Rooms with pillars (wall tiles inside the room)
   - Cross-shaped rooms
   - Rooms with alcoves
3. Templates are stored as 2D arrays and randomly selected during generation.
4. Corridors still connect rooms as before.
5. The start room and stairs room should always be simple rectangular rooms.

**Hints:**
- Define templates as string arrays for readability:
  ```csharp
  private static readonly string[] LShapedRoom = {
      "######",
      "#....#",
      "#....#",
      "#..###",
      "#..#",
      "####",
  };
  // '#' = wall, '.' = floor
  ```

## Solutions

No pre-built solution files for these exercises. Use the techniques from the tutorial to implement them.
