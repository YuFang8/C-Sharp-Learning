# Lesson 51: Random Generation Basics

## Learning Objectives
- Understand pseudorandom number generation and why seeds matter for reproducibility
- Use Godot's `RandomNumberGenerator` to produce integers and floats within ranges
- Use C#'s `System.Random` as an alternative RNG
- Work with Godot's `FastNoiseLite` for smooth, natural-looking noise patterns
- Configure noise parameters: type, frequency, seed, and fractal octaves
- Generate a noise-based terrain map using threshold values

## Content

### Why Seeds Matter

Random number generators (RNGs) in computers are not truly random -- they are **pseudorandom**. Given the same starting value (called a **seed**), they produce the exact same sequence of numbers. This is incredibly useful for games:

- **Reproducibility**: Players can share seeds to play the same level.
- **Debugging**: You can reproduce bugs by using the same seed.
- **Saved games**: Store just the seed instead of the entire map.

### Using RandomNumberGenerator in Godot

```csharp
using Godot;

public partial class RngDemo : Node2D
{
    public override void _Ready()
    {
        var rng = new RandomNumberGenerator();

        // Set a specific seed for reproducible results
        rng.Seed = 12345;

        // Generate random integers in a range (inclusive)
        int roomWidth = rng.RandiRange(5, 15);
        int roomHeight = rng.RandiRange(5, 15);

        // Generate random floats in a range
        float chance = rng.Randf();        // 0.0 to 1.0
        float value = rng.RandfRange(0.0f, 100.0f);

        // With the same seed, you always get the same results
        rng.Seed = 12345;
        int sameWidth = rng.RandiRange(5, 15);
        GD.Print($"Same? {roomWidth == sameWidth}"); // true
    }
}
```

### C# System.Random

You can also use C#'s built-in `Random` class:

```csharp
// Seeded random
var random = new System.Random(42);
int value = random.Next(1, 100); // 1 to 99 (exclusive upper bound)

// Unseeded (uses system time)
var unseeded = new System.Random();
```

---

### Noise Functions

#### What Is Noise?

Noise functions generate smooth, natural-looking random values. Unlike pure random numbers (which are jagged), noise creates gradual transitions. This is perfect for terrain, clouds, and organic-looking patterns.

#### FastNoiseLite in Godot

Godot includes `FastNoiseLite`, a versatile noise generator:

```csharp
public partial class NoiseDemo : Node2D
{
    public override void _Ready()
    {
        var noise = new FastNoiseLite();
        noise.NoiseType = FastNoiseLite.NoiseTypeEnum.Perlin;
        noise.Seed = 42;
        noise.Frequency = 0.05f; // Lower = larger features

        // Sample noise at a position (returns -1.0 to 1.0)
        for (int x = 0; x < 50; x++)
        {
            for (int y = 0; y < 50; y++)
            {
                float value = noise.GetNoise2D(x, y);
                // value < 0 = water/wall
                // value >= 0 = land/floor
            }
        }
    }
}
```

#### Noise Parameters

- **NoiseType**: Perlin, Simplex, Value, Cellular
- **Frequency**: How quickly the noise changes. Lower values create larger features.
- **Seed**: Starting value for reproducibility.
- **FractalOctaves**: Layers of noise stacked together. More octaves = more detail.

```csharp
noise.NoiseType = FastNoiseLite.NoiseTypeEnum.Simplex;
noise.Frequency = 0.03f;
noise.FractalOctaves = 4;
noise.FractalLacunarity = 2.0f;  // Frequency multiplier per octave
noise.FractalGain = 0.5f;        // Amplitude multiplier per octave
```

#### Using Noise for Terrain

```csharp
public bool[,] GenerateNoiseMap(int width, int height, float threshold)
{
    var noise = new FastNoiseLite();
    noise.NoiseType = FastNoiseLite.NoiseTypeEnum.Simplex;
    noise.Seed = (int)GD.Randi();
    noise.Frequency = 0.08f;

    bool[,] map = new bool[width, height];

    for (int x = 0; x < width; x++)
    {
        for (int y = 0; y < height; y++)
        {
            float value = noise.GetNoise2D(x, y);
            map[x, y] = value > threshold; // true = floor, false = wall
        }
    }

    return map;
}
```

---

### Cellular Automata for Caves

Cellular automata can generate natural-looking cave systems. The process:

1. Fill the grid randomly (each cell has a chance to be a wall or floor).
2. Apply rules repeatedly: if a cell has many wall neighbors, it becomes a wall. If it has few wall neighbors, it becomes a floor.

```csharp
public class CellularAutomataGenerator
{
    private RandomNumberGenerator _rng = new RandomNumberGenerator();

    /// <summary>
    /// Generates a cave-like map using cellular automata.
    /// </summary>
    /// <param name="width">Map width in cells.</param>
    /// <param name="height">Map height in cells.</param>
    /// <param name="fillPercent">Initial chance each cell is a wall (0.0 - 1.0).</param>
    /// <param name="iterations">Number of smoothing passes.</param>
    /// <returns>2D bool array where true = floor, false = wall.</returns>
    public bool[,] Generate(int width, int height, float fillPercent = 0.45f,
                             int iterations = 5)
    {
        bool[,] map = new bool[width, height];

        // Step 1: Random fill
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Borders are always walls
                if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                {
                    map[x, y] = false; // wall
                }
                else
                {
                    map[x, y] = _rng.Randf() > fillPercent; // random floor/wall
                }
            }
        }

        // Step 2: Smoothing iterations
        for (int i = 0; i < iterations; i++)
        {
            map = SmoothMap(map, width, height);
        }

        return map;
    }

    private bool[,] SmoothMap(bool[,] map, int width, int height)
    {
        bool[,] newMap = new bool[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int wallCount = CountWallNeighbors(map, x, y, width, height);

                if (wallCount > 4)
                    newMap[x, y] = false; // Becomes wall
                else if (wallCount < 4)
                    newMap[x, y] = true;  // Becomes floor
                else
                    newMap[x, y] = map[x, y]; // Stays the same
            }
        }

        return newMap;
    }

    private int CountWallNeighbors(bool[,] map, int x, int y,
                                    int width, int height)
    {
        int count = 0;

        for (int nx = x - 1; nx <= x + 1; nx++)
        {
            for (int ny = y - 1; ny <= y + 1; ny++)
            {
                if (nx == x && ny == y)
                    continue; // Skip self

                if (nx < 0 || nx >= width || ny < 0 || ny >= height)
                {
                    count++; // Out of bounds counts as wall
                }
                else if (!map[nx, ny])
                {
                    count++; // Wall neighbor
                }
            }
        }

        return count;
    }
}
```

---

### Random Walk Algorithm

Random walk creates organic, winding paths. Start at a point and randomly choose a direction each step:

```csharp
public class RandomWalkGenerator
{
    private RandomNumberGenerator _rng = new RandomNumberGenerator();

    private static readonly Vector2I[] Directions = new Vector2I[]
    {
        new Vector2I(0, -1),  // Up
        new Vector2I(0, 1),   // Down
        new Vector2I(-1, 0),  // Left
        new Vector2I(1, 0),   // Right
    };

    /// <summary>
    /// Generates a set of floor positions using random walk.
    /// </summary>
    public HashSet<Vector2I> Walk(Vector2I start, int steps)
    {
        var floors = new HashSet<Vector2I>();
        Vector2I current = start;
        floors.Add(current);

        for (int i = 0; i < steps; i++)
        {
            Vector2I dir = Directions[_rng.RandiRange(0, Directions.Length - 1)];
            current += dir;
            floors.Add(current);
        }

        return floors;
    }

    /// <summary>
    /// Multiple random walks from the same start point create
    /// a more connected, room-like shape.
    /// </summary>
    public HashSet<Vector2I> MultiWalk(Vector2I start, int walks,
                                        int stepsPerWalk)
    {
        var floors = new HashSet<Vector2I>();

        for (int w = 0; w < walks; w++)
        {
            var walkResult = Walk(start, stepsPerWalk);
            foreach (var pos in walkResult)
            {
                floors.Add(pos);
            }
        }

        return floors;
    }
}
```

## Summary
- **Random seeds** make procedural generation reproducible -- the same seed always produces the same output.
- **Godot's RandomNumberGenerator** provides `RandiRange` and `RandfRange` for controlled random values.
- **FastNoiseLite** generates smooth noise patterns using Perlin, Simplex, or other noise types.
- **Noise frequency** controls feature size: lower frequency produces larger, smoother features.
- **Cellular automata** creates natural cave systems by repeatedly applying neighbor-based smoothing rules.
- **Random walk** produces organic, winding paths by stepping in random cardinal directions.

## Next Steps
In the next lesson, you will learn the BSP (Binary Space Partition) algorithm for generating structured dungeon rooms and connecting them with corridors.
