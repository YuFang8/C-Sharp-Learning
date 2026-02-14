# Lesson 45 Exercises

## Exercise 1: Manhattan Distance Calculator

**Difficulty:** Easy

**Description:** Write a static method `ManhattanDistance` that takes two `Vector2I` positions and returns the Manhattan distance between them. Then write a `ChebyshevDistance` method. Test both with sample inputs.

**Requirements:**
- Method signature: `public static int ManhattanDistance(Vector2I a, Vector2I b)`
- Method signature: `public static int ChebyshevDistance(Vector2I a, Vector2I b)`
- Manhattan distance = |x1 - x2| + |y1 - y2|
- Chebyshev distance = max(|x1 - x2|, |y1 - y2|)

**Test cases:**
- (0,0) to (3,4): Manhattan = 7, Chebyshev = 4
- (1,1) to (1,1): Manhattan = 0, Chebyshev = 0
- (5,2) to (1,8): Manhattan = 10, Chebyshev = 6

**What You Will Learn:**
- Distance heuristics used in pathfinding algorithms
- Static method design
- Integer math with absolute values

---

## Exercise 2: Grid Neighbor Finder

**Difficulty:** Medium

**Description:** Create a class `GridHelper` with a method `GetWalkableNeighbors` that returns all walkable neighboring cells for a given position on a grid.

**Requirements:**
- Accept a 2D bool array (true = walkable), a position, and a bool for whether to include diagonals
- Return a `List<Vector2I>` of valid, walkable neighbors
- Handle edge cases: cells at grid boundaries should not produce out-of-bounds neighbors
- When using 8-directional movement, prevent cutting corners around walls (do not allow diagonal movement if both adjacent cardinal cells are blocked)

**Example:**
```
Grid (3x3, all walkable):
. . .
. X .     X = query position (1,1)
. . .

4-directional neighbors of (1,1): (0,1), (2,1), (1,0), (1,2)
8-directional neighbors of (1,1): all 8 surrounding cells
```

**What You Will Learn:**
- Grid neighbor traversal patterns
- Boundary checking for 2D arrays
- Corner-cutting prevention in diagonal movement

---

## Exercise 3: Implement Breadth-First Search (BFS)

**Difficulty:** Medium

**Description:** Before A*, implement the simpler BFS pathfinding algorithm. BFS explores cells in order of distance from the start (all cells at distance 1, then distance 2, and so on). It guarantees the shortest path on an unweighted grid.

**Requirements:**
- Method signature: `public static List<Vector2I> BFS(bool[,] grid, Vector2I start, Vector2I end)`
- Use a `Queue<Vector2I>` for the frontier
- Track visited cells and parent references to reconstruct the path
- Return an empty list if no path exists
- Use 4-directional movement

**Test with this grid:**
```
bool[,] grid = new bool[5,5];
// Set all to true, then add walls:
// Wall at (2,0), (2,1), (2,2), (2,3)
// Start: (0,0), End: (4,4)
// Path must go around the wall
```

**What You Will Learn:**
- BFS algorithm implementation
- Queue-based traversal
- Path reconstruction from parent references
