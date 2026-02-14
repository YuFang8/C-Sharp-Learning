# Lesson 51 Exercises

## Exercise 1: Noise-Based Terrain Generator

**Difficulty:** Easy

**Description:** Create a simple terrain generator using FastNoiseLite that produces a top-down map with three terrain types based on noise thresholds.

**Requirements:**
- Generate a 60x40 grid using FastNoiseLite with Simplex noise
- Three terrain types based on noise value:
  - value < -0.2: Water (blue)
  - -0.2 <= value < 0.3: Grass (green)
  - value >= 0.3: Mountain (gray)
- Display the terrain using a TileMapLayer or a grid of ColorRects
- Allow the player to press R to regenerate with a new random seed
- Display the current seed on screen so the player can write it down
- Add a method to accept a custom seed (entered as a string) and reproduce the same map

**Hints:**
- Convert a string seed to an integer using `GetHashCode()`.
- Store the current seed in a field so you can display it in a Label.

---

## Exercise 2: Random Walk Dungeon

**Difficulty:** Medium

**Description:** Implement a dungeon generator using the random walk algorithm instead of BSP.

**Requirements:**
- Start at the center of a 50x50 grid
- Perform 5 random walks of 200 steps each from the center
- Each walk goes in a random cardinal direction (up, down, left, right) each step
- All visited cells become floor; unvisited cells remain walls
- After generation, find the cell farthest from the start as the "exit" position
- Place the player at the center and a goal marker at the exit
- Display step count and percentage of floor tiles created

**Hints:**
- Use a `HashSet<Vector2I>` to track all visited floor positions.
- Use BFS (breadth-first search) from the start to find the farthest reachable cell.

---

## Exercise 3: Cellular Automata Cave with Flood Fill

**Difficulty:** Hard

**Description:** Extend the cellular automata cave generator to ensure the cave is fully connected.

**Requirements:**
- Generate a cave using cellular automata (as shown in the tutorial)
- After generation, use **flood fill** to find all connected regions of floor tiles
- Identify the largest connected region
- Fill all smaller disconnected regions with walls (making them inaccessible)
- Alternatively, connect disconnected regions by carving corridors between them
- Display the number of regions found and tiles in the largest region

**Flood fill algorithm:**
```csharp
// Start from a floor cell
// Use BFS/DFS to find all connected floor cells
// Each group of connected cells is one region
```

**Hints:**
- Use a `HashSet<Vector2I>` for the global visited set.
- Use a `Queue<Vector2I>` for BFS.
- To connect regions, find the closest pair of cells between two regions and carve a corridor between them.

## Solutions

Solution files are provided in the `solutions/` directory:
- `Exercise2_RandomWalkDungeon.cs` -- Random walk dungeon generator
- `Exercise3_FloodFill.cs` -- Flood fill for cave connectivity
