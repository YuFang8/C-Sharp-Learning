# Lesson 40 Exercises

## Exercise 1: Random Cave with Cellular Automata Refinement

**Difficulty:** Medium

**Description:** Improve the cave generator to produce more interesting and connected caves. Ensure all open areas are reachable from the player's spawn point.

**Requirements:**
1. After smoothing, perform a **flood fill** from the player's spawn point to find all reachable floor tiles.
2. Any floor tile NOT reached by the flood fill is isolated -- convert it to a wall.
3. This ensures the player can reach every part of the visible cave.
4. Add a counter that displays how many floor tiles are accessible.
5. If the accessible area is too small (less than 30% of total cells), regenerate automatically.

**Hints:**
- Implement flood fill using a `Queue<Vector2I>`:
  ```csharp
  private HashSet<Vector2I> FloodFill(int startX, int startY)
  {
      var visited = new HashSet<Vector2I>();
      var queue = new Queue<Vector2I>();
      queue.Enqueue(new Vector2I(startX, startY));

      while (queue.Count > 0)
      {
          Vector2I current = queue.Dequeue();
          if (visited.Contains(current)) continue;
          if (current.X < 0 || current.X >= GridWidth
              || current.Y < 0 || current.Y >= GridHeight) continue;
          if (_grid[current.X, current.Y] != 0) continue;

          visited.Add(current);

          // Enqueue 4 neighbors (up, down, left, right)
          queue.Enqueue(new Vector2I(current.X + 1, current.Y));
          queue.Enqueue(new Vector2I(current.X - 1, current.Y));
          queue.Enqueue(new Vector2I(current.X, current.Y + 1));
          queue.Enqueue(new Vector2I(current.X, current.Y - 1));
      }

      return visited;
  }
  ```
- After finding reachable tiles, convert unreachable floors:
  ```csharp
  Vector2I spawnGrid = WorldToGrid(PlayerSpawnPosition);
  var reachable = FloodFill(spawnGrid.X, spawnGrid.Y);

  for (int x = 0; x < GridWidth; x++)
  {
      for (int y = 0; y < GridHeight; y++)
      {
          if (_grid[x, y] == 0 && !reachable.Contains(new Vector2I(x, y)))
          {
              _grid[x, y] = 1; // Seal off unreachable areas
          }
      }
  }
  ```
- Check minimum size:
  ```csharp
  int totalCells = GridWidth * GridHeight;
  if (reachable.Count < totalCells * 0.3f)
  {
      GD.Print("Cave too small, regenerating...");
      GenerateLevel(); // Recursive retry
      return;
  }
  ```

**What You Will Learn:**
- Flood fill algorithm (breadth-first search)
- `HashSet<Vector2I>` for O(1) membership checks
- `Queue<T>` for BFS traversal
- Ensuring procedural content meets quality constraints
