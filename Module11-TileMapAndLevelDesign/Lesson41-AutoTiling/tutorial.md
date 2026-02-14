# Lesson 41: Auto-Tiling and Terrain Rules

## Learning Objectives
- Understand how auto-tiling works in Godot's TileSet system
- Learn about terrain rules and how Godot selects tile variants based on neighbors
- Use tile alternatives for visual variety in procedural generation
- Apply cellular automata smoothing to generate natural cave shapes
- Use color variation to simulate tile alternatives programmatically

## Content

### What is Auto-Tiling?

Auto-tiling is a technique where the engine automatically selects the correct tile variant based on neighboring tiles. For example, a wall tile at the edge of a floor area looks different from a wall tile surrounded by other walls.

In Godot's TileSet editor, you define **terrain sets** with rules about how tiles connect. When you paint with a terrain brush, Godot picks the right tile automatically.

### Terrain Types

Godot supports three terrain matching modes:

| Mode | Description | Use Case |
|------|-------------|----------|
| Match Corners and Sides | Most complex, checks all 8 neighbors | Detailed terrain transitions |
| Match Corners | Checks diagonal neighbors only | Simpler terrain systems |
| Match Sides | Checks cardinal neighbors only | Basic wall/floor transitions |

### Setting Up Terrains (Conceptual)

In the TileSet editor:

1. Open the TileSet resource.
2. Go to the **Terrains** tab.
3. Create a **Terrain Set** (e.g., "Ground").
4. Add **Terrains** within the set (e.g., "Grass", "Dirt", "Water").
5. For each tile in the atlas, mark which edges and corners belong to which terrain.
6. Paint with the terrain brush -- Godot auto-selects the correct tile.

### Tile Alternatives

Tile alternatives provide visual variety. A single tile type (e.g., "grass") can have multiple visual variants that are randomly selected when painted or placed. This prevents repetitive-looking levels.

In our code-based approach, we simulate this with random color variation:

```csharp
private void CreateFloorTile(Vector2 position, int gridX, int gridY)
{
    var visual = new ColorRect();
    visual.Position = position;
    visual.Size = new Vector2(CellSize, CellSize);

    // Tile alternatives: slight color variation per tile
    float shade = (float)GD.RandRange(0.55, 0.65);
    visual.Color = new Color(shade * 0.7f, shade * 0.75f, shade * 0.6f, 1.0f);

    _floorLayer.AddChild(visual);
}
```

Each floor tile gets a slightly different shade, simulating the variety you would get from tile alternatives in a real TileSet.

---

### Cellular Automata: How It Works

The core algorithm behind our procedural cave generation uses **cellular automata** -- the same concept behind auto-tiling rules, applied to level generation.

#### Step 1: Initialize the Grid

```csharp
private void InitializeGrid()
{
    _grid = new int[GridWidth, GridHeight];

    for (int x = 0; x < GridWidth; x++)
    {
        for (int y = 0; y < GridHeight; y++)
        {
            // Borders are always walls
            if (x == 0 || x == GridWidth - 1
                || y == 0 || y == GridHeight - 1)
            {
                _grid[x, y] = 1;
            }
            else
            {
                _grid[x, y] = GD.Randf() < WallDensity ? 1 : 0;
            }
        }
    }
}
```

**`GD.Randf()`** returns a random float between 0.0 and 1.0. If it is less than `WallDensity` (0.45), the cell is a wall.

#### Step 2: Smooth the Grid

```csharp
private void SmoothGrid()
{
    int[,] newGrid = new int[GridWidth, GridHeight];

    for (int x = 0; x < GridWidth; x++)
    {
        for (int y = 0; y < GridHeight; y++)
        {
            int wallCount = CountWallNeighbors(x, y);
            newGrid[x, y] = wallCount >= WallThreshold ? 1 : 0;
        }
    }

    _grid = newGrid;
}

private int CountWallNeighbors(int gridX, int gridY)
{
    int wallCount = 0;

    for (int dx = -1; dx <= 1; dx++)
    {
        for (int dy = -1; dy <= 1; dy++)
        {
            if (dx == 0 && dy == 0) continue; // Skip self

            int nx = gridX + dx;
            int ny = gridY + dy;

            // Out of bounds = wall
            if (nx < 0 || nx >= GridWidth || ny < 0 || ny >= GridHeight)
                wallCount++;
            else if (_grid[nx, ny] == 1)
                wallCount++;
        }
    }

    return wallCount;
}
```

**Why a new grid?** We create `newGrid` instead of modifying `_grid` in place. If we modified in place, cells processed first would influence cells processed later in the same iteration, producing biased results.

**Out of bounds = wall**: Treating out-of-bounds cells as walls ensures that caves do not open up at the edges.

#### Step 3: Build the Level

```csharp
private void BuildLevel()
{
    for (int x = 0; x < GridWidth; x++)
    {
        for (int y = 0; y < GridHeight; y++)
        {
            Vector2 cellPos = new Vector2(x * CellSize, y * CellSize);

            if (_grid[x, y] == 1)
                CreateWallTile(cellPos, x, y);
            else
                CreateFloorTile(cellPos, x, y);
        }
    }
}
```

Each cell in the grid creates one visual node. Walls additionally get collision.

### Connection to Auto-Tiling

The cellular automata smoothing step is conceptually similar to how auto-tiling works:
- Both examine neighboring cells to decide what a cell should become.
- Auto-tiling selects a tile variant based on neighbors; cellular automata decides if a cell is a wall or floor based on neighbors.
- Both produce natural-looking transitions between tile types.

### Tuning Parameters

| Parameter | Default | Effect of Increasing |
|-----------|---------|---------------------|
| WallDensity | 0.45 | More walls, tighter caves |
| SmoothIterations | 4 | Smoother, more natural cave shapes |
| WallThreshold | 5 | More aggressive wall formation |

Try these combinations:
- **Open caves**: WallDensity=0.35, SmoothIterations=5, WallThreshold=5
- **Tight tunnels**: WallDensity=0.55, SmoothIterations=3, WallThreshold=4
- **Large rooms**: WallDensity=0.40, SmoothIterations=6, WallThreshold=5

## Summary
- Auto-tiling lets Godot automatically select tile variants based on neighboring tiles.
- Terrain rules define how tiles connect at edges and corners.
- Tile alternatives provide visual variety by offering multiple visuals for the same tile type.
- Cellular automata smoothing is conceptually related to auto-tiling -- both use neighbor analysis.
- Random color variation in code simulates tile alternatives without image assets.

## Next Steps
In Lesson 42, you will learn about level design principles, including procedural level generation, coordinate conversion, camera systems, level regeneration, and building complete playable levels.
