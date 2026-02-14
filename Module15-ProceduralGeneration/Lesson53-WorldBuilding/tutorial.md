# Lesson 53: World Building

## Learning Objectives
- Place enemies procedurally in dungeon rooms while avoiding the player spawn area
- Place collectible items in random rooms using spawn chance
- Build a minimap using a SubViewport and Camera2D
- Make dungeon generation configurable with exported parameters
- Understand the complete generation pipeline from BSP split to playable level
- Implement difficulty scaling based on dungeon floor level

## Content

### Placing Enemies and Items

Once rooms are generated, you can populate them with content:

```csharp
public class DungeonPopulator
{
    private RandomNumberGenerator _rng = new RandomNumberGenerator();

    /// <summary>
    /// Places enemies in rooms (skipping the first room where the player spawns).
    /// </summary>
    public List<Vector2I> PlaceEnemies(List<Rect2I> rooms,
                                        int maxEnemiesPerRoom = 3)
    {
        var enemyPositions = new List<Vector2I>();

        // Skip room 0 (player spawn)
        for (int i = 1; i < rooms.Count; i++)
        {
            int enemyCount = _rng.RandiRange(1, maxEnemiesPerRoom);

            for (int e = 0; e < enemyCount; e++)
            {
                int ex = _rng.RandiRange(
                    rooms[i].Position.X + 1,
                    rooms[i].Position.X + rooms[i].Size.X - 2
                );
                int ey = _rng.RandiRange(
                    rooms[i].Position.Y + 1,
                    rooms[i].Position.Y + rooms[i].Size.Y - 2
                );
                enemyPositions.Add(new Vector2I(ex, ey));
            }
        }

        return enemyPositions;
    }

    /// <summary>
    /// Places collectible items in random rooms.
    /// </summary>
    public List<Vector2I> PlaceItems(List<Rect2I> rooms,
                                      float itemChance = 0.5f)
    {
        var itemPositions = new List<Vector2I>();

        for (int i = 1; i < rooms.Count; i++)
        {
            if (_rng.Randf() < itemChance)
            {
                int ix = rooms[i].Position.X + rooms[i].Size.X / 2;
                int iy = rooms[i].Position.Y + rooms[i].Size.Y / 2;
                itemPositions.Add(new Vector2I(ix, iy));
            }
        }

        return itemPositions;
    }
}
```

Key placement rules:
- **Skip room 0**: The first room is the player spawn, so it should be safe.
- **Margin from walls**: Enemies spawn at least 1 tile inside the room edges.
- **Items at center**: Items are placed at the center of rooms for easy visibility.
- **Spawn chance**: Not every room gets an item; the `itemChance` parameter controls this.

---

### The Minimap

A minimap shows the entire dungeon layout in a small viewport in the corner:

```csharp
public partial class Minimap : SubViewportContainer
{
    private SubViewport _viewport;
    private Camera2D _camera;

    public override void _Ready()
    {
        _viewport = GetNode<SubViewport>("SubViewport");
        _camera = GetNode<Camera2D>("SubViewport/Camera2D");
    }

    /// <summary>
    /// Updates the minimap camera to show the entire dungeon.
    /// </summary>
    public void SetDungeonBounds(int width, int height, int tileSize)
    {
        float dungeonPixelWidth = width * tileSize;
        float dungeonPixelHeight = height * tileSize;

        // Center the camera on the dungeon
        _camera.Position = new Vector2(
            dungeonPixelWidth / 2,
            dungeonPixelHeight / 2
        );

        // Zoom out to fit the entire dungeon
        float zoomX = _viewport.Size.X / dungeonPixelWidth;
        float zoomY = _viewport.Size.Y / dungeonPixelHeight;
        float zoom = Mathf.Min(zoomX, zoomY);

        _camera.Zoom = new Vector2(zoom, zoom);
    }
}
```

The minimap uses a `SubViewportContainer` with a `SubViewport` that shares the same scene as the main game but with a different camera. By zooming out, the minimap camera captures the entire dungeon in a small corner of the screen.

---

### Configurable Parameters

Making dungeon generation configurable lets players and designers tune the results:

```csharp
public partial class DungeonConfig : Resource
{
    [Export] public int DungeonWidth = 60;
    [Export] public int DungeonHeight = 40;
    [Export] public int MinRoomSize = 6;
    [Export] public int MaxRoomSize = 14;
    [Export] public int MaxSplits = 5;
    [Export] public int MaxEnemiesPerRoom = 3;
    [Export] public float ItemSpawnChance = 0.5f;
    [Export] public ulong Seed = 0; // 0 = random
}
```

Using a `Resource` class lets you save configuration presets as `.tres` files in the Godot editor. Different difficulty levels can have different dungeon configs.

---

### Putting It All Together

The complete dungeon generation pipeline:

1. **BSP Split**: Divide the space into leaf nodes.
2. **Room Placement**: Create a room in each leaf.
3. **Corridor Carving**: Connect sibling rooms with L-shaped corridors.
4. **Map Rendering**: Convert the boolean grid to tiles.
5. **Player Spawn**: Place the player in the center of the first room.
6. **Enemy Spawn**: Place enemies in other rooms.
7. **Item Spawn**: Place collectibles in random rooms.
8. **Minimap**: Set up a small viewport showing the full map.

```csharp
public void GenerateNewDungeon()
{
    // 1. Generate rooms and corridors
    var generator = new BspDungeonGenerator(
        _config.MinRoomSize, _config.MaxRoomSize);
    generator.SetSeed(_config.Seed == 0 ? GD.Randi() : _config.Seed);

    var (rooms, corridors) = generator.Generate(
        _config.DungeonWidth, _config.DungeonHeight, _config.MaxSplits);

    // 2. Build the map grid
    bool[,] map = new bool[_config.DungeonWidth, _config.DungeonHeight];
    CarveRooms(map, rooms);
    CarveCorridors(map, corridors);

    // 3. Render tiles
    RenderMap(map);

    // 4. Spawn player in first room
    SpawnPlayer(rooms[0]);

    // 5. Spawn enemies and items
    SpawnEnemies(rooms);
    SpawnItems(rooms);

    // 6. Update minimap
    UpdateMinimap();
}
```

---

### Project Structure

```
Module15-ProceduralGeneration/
  project/
    project.godot
    ProceduralDungeon.csproj
    scenes/
      Main.tscn
      Player.tscn
      Enemy.tscn
      Collectible.tscn
      Minimap.tscn
    scripts/
      DungeonGenerator.cs
      BspDungeonGenerator.cs
      Player.cs
      Enemy.cs
      Collectible.cs
      Minimap.cs
      GameManager.cs
```

### Controls

- **WASD**: Move the player
- **R**: Generate a new dungeon

## Summary
- **Enemy placement** skips the player spawn room and positions enemies within room bounds with a margin from walls.
- **Item placement** uses a probability check per room, placing items at room centers.
- **The minimap** uses a `SubViewportContainer` with a zoomed-out camera to show the full dungeon layout.
- **Configurable parameters** stored in a `Resource` class make it easy to tune dungeon properties without code changes.
- The **complete pipeline** flows from BSP splitting through room creation, corridor carving, tile rendering, entity spawning, and minimap setup.
- **Difficulty scaling** increases enemy counts and decreases item spawn chances on deeper floors.

## Next Steps
In Module 16, you will begin the capstone project: a complete 2D roguelike game that combines procedural generation, combat, inventory, and UI polish into a finished game.
