# Lesson 52 Exercises

## Exercise 1: Weighted Room Placement

**Difficulty:** Medium

**Description:** Modify the BSP dungeon generator to support different room types with different spawn weights and properties.

**Requirements:**
- Define at least 4 room types:
  - Normal Room (weight 50%): standard floor
  - Treasure Room (weight 15%): contains extra items, colored gold floor
  - Trap Room (weight 20%): contains extra enemies, colored red floor
  - Boss Room (weight 15%): larger minimum size, contains one strong enemy
- When creating a room in a BSP leaf, randomly select a room type based on weights
- Ensure at least one Boss Room exists per dungeon
- Ensure the first room (player spawn) is always a Normal Room
- Visual distinction: floor tiles in each room type should have a different color

**Hints:**
- Use a cumulative weight check: generate a random number 1-100, then check ranges.
- After generation, if no Boss Room was placed, convert the last room to a Boss Room.

---

## Exercise 2: Corridor Variety

**Difficulty:** Medium

**Description:** Implement three different corridor generation styles and randomly select between them.

**Requirements:**
- **Straight corridor**: Direct horizontal or vertical path (only works for aligned rooms)
- **L-shaped corridor**: Go horizontal then vertical (already shown in tutorial)
- **S-shaped corridor**: Horizontal, then vertical, then horizontal again (three segments)
- **Winding corridor**: Use random walk to connect two rooms (organic feeling)
- For each pair of rooms, randomly choose a corridor style
- Make corridors 2 tiles wide for better gameplay
- Ensure all corridors actually connect the rooms (test that both endpoints are reachable)

**Hints:**
- The S-shaped corridor splits the horizontal distance in half, goes vertical in the middle, then finishes horizontally.
- For the winding corridor, use a biased random walk that tends toward the target.

---

## Exercise 3: Room Prefabs

**Difficulty:** Hard

**Description:** Create a system that uses predefined room layouts mixed with procedurally generated ones.

**Requirements:**
- Define at least 3 "prefab" room layouts as 2D bool arrays:
  - An L-shaped room
  - A room with pillars (walls inside the room)
  - A room with a central pool (different tile type)
- When the BSP algorithm creates a room, there is a 30% chance it uses a prefab instead of a plain rectangle
- Prefab rooms must fit within the BSP leaf size
- If the prefab is too large for the leaf, fall back to a standard room
- Prefab rooms should be rotatable (0, 90, 180, or 270 degrees randomly)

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
- Parse templates into the dungeon data during generation.

## Solutions

No pre-built solution files for these exercises. Use the techniques from the tutorial to implement them.
