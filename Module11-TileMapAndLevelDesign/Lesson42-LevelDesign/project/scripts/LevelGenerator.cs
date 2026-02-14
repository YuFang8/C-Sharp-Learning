using Godot;
using System.Collections.Generic;

/// <summary>
/// Procedurally generates a dungeon-like level using code-based tiles.
/// Creates StaticBody2D nodes with ColorRect visuals for walls
/// and uses colored rectangles for floor tiles.
///
/// Since we cannot include image assets, this demonstrates the same
/// concepts as TileMapLayer but using programmatic node creation.
/// </summary>
public partial class LevelGenerator : Node2D
{
    [Export] public int GridWidth = 40;
    [Export] public int GridHeight = 22;
    [Export] public int CellSize = 32;
    [Export] public float WallDensity = 0.45f;
    [Export] public int SmoothIterations = 4;
    [Export] public int WallThreshold = 5;

    /// <summary>
    /// Grid data: 0 = floor, 1 = wall
    /// </summary>
    private int[,] _grid;

    /// <summary>
    /// Node that holds all floor tile visuals.
    /// </summary>
    private Node2D _floorLayer;

    /// <summary>
    /// Node that holds all wall tile visuals and collision bodies.
    /// </summary>
    private Node2D _wallLayer;

    /// <summary>
    /// The spawn position for the player (center of a floor tile).
    /// </summary>
    public Vector2 PlayerSpawnPosition { get; private set; }

    public override void _Ready()
    {
        _floorLayer = new Node2D();
        _floorLayer.Name = "FloorLayer";
        AddChild(_floorLayer);

        _wallLayer = new Node2D();
        _wallLayer.Name = "WallLayer";
        AddChild(_wallLayer);

        GenerateLevel();

        // Move the player to the spawn point
        MovePlayerToSpawn();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // Press R to regenerate the level
        if (@event is InputEventKey keyEvent && keyEvent.Pressed
            && keyEvent.PhysicalKeycode == Key.R)
        {
            GenerateLevel();
            MovePlayerToSpawn();
        }
    }

    /// <summary>
    /// Moves the player to the spawn position determined by the level generator.
    /// </summary>
    private void MovePlayerToSpawn()
    {
        var player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        if (player != null)
        {
            player.GlobalPosition = PlayerSpawnPosition;
        }
    }

    /// <summary>
    /// Generates the full level: creates grid, smooths it, builds visuals.
    /// </summary>
    public void GenerateLevel()
    {
        // Clear previous level
        foreach (Node child in _floorLayer.GetChildren())
            child.QueueFree();
        foreach (Node child in _wallLayer.GetChildren())
            child.QueueFree();

        // Step 1: Initialize the grid with random walls
        InitializeGrid();

        // Step 2: Apply cellular automata smoothing
        for (int i = 0; i < SmoothIterations; i++)
        {
            SmoothGrid();
        }

        // Step 3: Ensure borders are walls
        EnsureBorders();

        // Step 4: Find a spawn point (first open floor tile near center)
        FindSpawnPoint();

        // Step 5: Build the visual and collision nodes
        BuildLevel();

        GD.Print($"Level generated: {GridWidth}x{GridHeight}, cell size: {CellSize}");
    }

    /// <summary>
    /// Fills the grid with random wall/floor values based on WallDensity.
    /// </summary>
    private void InitializeGrid()
    {
        _grid = new int[GridWidth, GridHeight];

        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                // Borders are always walls
                if (x == 0 || x == GridWidth - 1 || y == 0 || y == GridHeight - 1)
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

    /// <summary>
    /// Cellular automata smoothing pass. A cell becomes a wall if it has
    /// WallThreshold or more wall neighbors (out of 8).
    /// </summary>
    private void SmoothGrid()
    {
        int[,] newGrid = new int[GridWidth, GridHeight];

        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                int wallCount = CountWallNeighbors(x, y);

                if (wallCount >= WallThreshold)
                {
                    newGrid[x, y] = 1;
                }
                else
                {
                    newGrid[x, y] = 0;
                }
            }
        }

        _grid = newGrid;
    }

    /// <summary>
    /// Counts the number of wall cells in the 8-cell neighborhood.
    /// Out-of-bounds cells count as walls.
    /// </summary>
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

                if (nx < 0 || nx >= GridWidth || ny < 0 || ny >= GridHeight)
                {
                    wallCount++; // Out of bounds = wall
                }
                else if (_grid[nx, ny] == 1)
                {
                    wallCount++;
                }
            }
        }

        return wallCount;
    }

    /// <summary>
    /// Makes sure all border cells are walls.
    /// </summary>
    private void EnsureBorders()
    {
        for (int x = 0; x < GridWidth; x++)
        {
            _grid[x, 0] = 1;
            _grid[x, GridHeight - 1] = 1;
        }
        for (int y = 0; y < GridHeight; y++)
        {
            _grid[0, y] = 1;
            _grid[GridWidth - 1, y] = 1;
        }
    }

    /// <summary>
    /// Finds a floor tile near the center of the grid as a spawn point.
    /// </summary>
    private void FindSpawnPoint()
    {
        int centerX = GridWidth / 2;
        int centerY = GridHeight / 2;

        // Search outward from center for a floor tile
        for (int radius = 0; radius < Mathf.Max(GridWidth, GridHeight); radius++)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    int x = centerX + dx;
                    int y = centerY + dy;

                    if (x >= 0 && x < GridWidth && y >= 0 && y < GridHeight)
                    {
                        if (_grid[x, y] == 0)
                        {
                            PlayerSpawnPosition = new Vector2(
                                x * CellSize + CellSize / 2,
                                y * CellSize + CellSize / 2);
                            return;
                        }
                    }
                }
            }
        }

        // Fallback: force center to be floor
        _grid[centerX, centerY] = 0;
        PlayerSpawnPosition = new Vector2(
            centerX * CellSize + CellSize / 2,
            centerY * CellSize + CellSize / 2);
    }

    /// <summary>
    /// Creates visual and collision nodes for each cell in the grid.
    /// </summary>
    private void BuildLevel()
    {
        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                Vector2 cellPos = new Vector2(x * CellSize, y * CellSize);

                if (_grid[x, y] == 1)
                {
                    // Wall: StaticBody2D with collision + dark visual
                    CreateWallTile(cellPos, x, y);
                }
                else
                {
                    // Floor: just a visual colored rectangle
                    CreateFloorTile(cellPos, x, y);
                }
            }
        }
    }

    /// <summary>
    /// Creates a wall tile: a StaticBody2D with a CollisionShape2D and a ColorRect.
    /// The wall is solid and prevents player movement.
    /// </summary>
    private void CreateWallTile(Vector2 position, int gridX, int gridY)
    {
        var body = new StaticBody2D();
        body.Position = position + new Vector2(CellSize / 2, CellSize / 2);
        body.CollisionLayer = 2; // walls layer
        body.CollisionMask = 0;

        // Collision shape
        var shape = new CollisionShape2D();
        var rectShape = new RectangleShape2D();
        rectShape.Size = new Vector2(CellSize, CellSize);
        shape.Shape = rectShape;
        body.AddChild(shape);

        // Visual: dark gray/brown rectangle
        var visual = new ColorRect();
        visual.OffsetLeft = -CellSize / 2.0f;
        visual.OffsetTop = -CellSize / 2.0f;
        visual.OffsetRight = CellSize / 2.0f;
        visual.OffsetBottom = CellSize / 2.0f;

        // Vary wall color slightly for visual interest
        float shade = (float)GD.RandRange(0.2, 0.35);
        visual.Color = new Color(shade, shade * 0.8f, shade * 0.6f, 1.0f);
        body.AddChild(visual);

        _wallLayer.AddChild(body);
    }

    /// <summary>
    /// Creates a floor tile: just a ColorRect visual, no collision.
    /// </summary>
    private void CreateFloorTile(Vector2 position, int gridX, int gridY)
    {
        var visual = new ColorRect();
        visual.Position = position;
        visual.Size = new Vector2(CellSize, CellSize);

        // Vary floor color slightly for a checker/natural effect
        float shade = (float)GD.RandRange(0.55, 0.65);
        visual.Color = new Color(shade * 0.7f, shade * 0.75f, shade * 0.6f, 1.0f);

        _floorLayer.AddChild(visual);
    }

    /// <summary>
    /// Returns true if the given grid coordinate is a wall.
    /// </summary>
    public bool IsWall(int gridX, int gridY)
    {
        if (gridX < 0 || gridX >= GridWidth || gridY < 0 || gridY >= GridHeight)
            return true;
        return _grid[gridX, gridY] == 1;
    }

    /// <summary>
    /// Converts world coordinates to grid coordinates.
    /// </summary>
    public Vector2I WorldToGrid(Vector2 worldPos)
    {
        return new Vector2I(
            (int)(worldPos.X / CellSize),
            (int)(worldPos.Y / CellSize));
    }

    /// <summary>
    /// Converts grid coordinates to world coordinates (center of cell).
    /// </summary>
    public Vector2 GridToWorld(int gridX, int gridY)
    {
        return new Vector2(
            gridX * CellSize + CellSize / 2.0f,
            gridY * CellSize + CellSize / 2.0f);
    }
}
