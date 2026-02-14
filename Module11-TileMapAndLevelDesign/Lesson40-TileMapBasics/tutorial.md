# Lesson 40: TileMapLayer Basics

## Learning Objectives
- Understand what TileMapLayer is and why Godot 4.4+ replaced the old TileMap node
- Learn how TileSet resources work (atlas sources, tile properties, physics layers)
- Set up a TileMapLayer node in both the editor and code
- Create tile-like visuals programmatically using ColorRect and StaticBody2D
- Work with multiple layers (background, foreground, collision)

## Content

### What is TileMapLayer?

In Godot 4.4 and later, the old `TileMap` node was replaced by `TileMapLayer`. Instead of a single `TileMap` node with built-in layers, you now use **multiple `TileMapLayer` nodes** -- one per layer. This is more flexible and modular.

### Why Tiles?

Tile-based games divide the world into a **grid of cells**, where each cell contains a specific tile (grass, stone, water, etc.). Benefits:

- **Memory efficient**: A single tileset image can represent hundreds of unique tiles.
- **Fast rendering**: Godot batches tile rendering for excellent performance.
- **Easy collision**: Each tile can have its own collision shape, defined once in the TileSet.
- **Level editing**: Paint levels directly in the editor or generate them with code.

### TileMapLayer vs. TileMap

| Feature | Old TileMap | New TileMapLayer |
|---------|------------|-----------------|
| Layers | Built into one node | Separate nodes per layer |
| Flexibility | All layers share settings | Each layer has independent settings |
| Organization | Single monolithic node | Composable node tree |
| API | `TileMap.SetCell(layer, ...)` | `TileMapLayer.SetCell(...)` |

---

### Creating a TileSet Resource (Conceptual)

> **Note**: Since this project uses no image assets, this section explains how TileSets work conceptually. The programmatic approach below demonstrates the same concepts using code.

A `TileSet` is a Godot resource that defines:
- **Atlas Sources**: Images that contain multiple tiles arranged in a grid.
- **Tile properties**: Each tile can have custom data, collision shapes, animations.
- **Physics layers**: Which tiles are solid, which are passable.

#### Creating a TileSet (if you had art assets)

1. Create a new `TileSet` resource in the Inspector.
2. Add a **TileSet Atlas Source** and assign your tileset image.
3. Set the **Tile Size** (e.g., 32x32 pixels).
4. Godot automatically splits the image into individual tiles.
5. For each tile that should be solid, add a **Physics Layer** with a collision rectangle.

#### Atlas Layout Example

```
+----+----+----+----+
| 00 | 01 | 02 | 03 |   Row 0: grass, dirt, stone, water
+----+----+----+----+
| 10 | 11 | 12 | 13 |   Row 1: wall_top, wall_mid, wall_bot, door
+----+----+----+----+
```

Each tile is referenced by its atlas coordinates: `(column, row)`.

---

### Setting Up a TileMapLayer Node

#### In the Editor

1. Add a `TileMapLayer` node to your scene.
2. Assign a `TileSet` resource to it.
3. The **TileMap** panel appears at the bottom of the editor.
4. Select a tile from the palette and paint it onto the viewport.

#### In Code

```csharp
// Set a tile at grid position (5, 3) using atlas source 0, tile (1, 0)
tileMapLayer.SetCell(new Vector2I(5, 3), sourceId: 0, atlasCoords: new Vector2I(1, 0));

// Remove a tile (set to empty)
tileMapLayer.SetCell(new Vector2I(5, 3), sourceId: -1);

// Check what tile is at a position
int sourceId = tileMapLayer.GetCellSourceId(new Vector2I(5, 3));
Vector2I atlasCoords = tileMapLayer.GetCellAtlasCoords(new Vector2I(5, 3));
```

#### Multiple Layers

In a typical 2D game, you might have:
- **Background layer**: Ground textures, decorations (no collision)
- **Foreground layer**: Walls, obstacles (with collision)
- **Overlay layer**: Things that render on top of the player

Each is a separate `TileMapLayer` node in the scene tree:

```
Main
  +-- BackgroundLayer (TileMapLayer)
  +-- ForegroundLayer (TileMapLayer)
  +-- Player
  +-- OverlayLayer (TileMapLayer)
```

---

### Programmatic Tile Creation (Our Approach)

Since we cannot include image assets, we create tiles programmatically. This demonstrates the same concepts -- grid-based levels, collision tiles, multiple layers -- but uses code-generated ColorRect nodes instead of atlas tiles.

- **Floor tiles**: `ColorRect` nodes with slightly varying earth tones. No collision.
- **Wall tiles**: `StaticBody2D` with a `CollisionShape2D` and a `ColorRect`. These are solid.
- **Grid data**: A 2D array (`int[,]`) where `0 = floor` and `1 = wall`.

```csharp
// Grid representation
int[,] _grid = new int[GridWidth, GridHeight];

// 0 = floor (passable)
// 1 = wall (solid)

// Building a wall tile
private void CreateWallTile(Vector2 position)
{
    var body = new StaticBody2D();
    body.Position = position;
    body.CollisionLayer = 2; // walls physics layer

    var shape = new CollisionShape2D();
    var rectShape = new RectangleShape2D();
    rectShape.Size = new Vector2(CellSize, CellSize);
    shape.Shape = rectShape;
    body.AddChild(shape);

    var visual = new ColorRect();
    // Position relative to body center
    visual.OffsetLeft = -CellSize / 2.0f;
    visual.OffsetTop = -CellSize / 2.0f;
    visual.OffsetRight = CellSize / 2.0f;
    visual.OffsetBottom = CellSize / 2.0f;
    visual.Color = new Color(0.3f, 0.24f, 0.18f, 1.0f); // Brown
    body.AddChild(visual);

    _wallLayer.AddChild(body);
}
```

#### Why This Still Teaches TileMap Concepts

| TileMap Concept | Our Code Equivalent |
|----------------|---------------------|
| TileSet atlas | Color variations per tile type |
| SetCell() | CreateWallTile() / CreateFloorTile() |
| Physics layers on tiles | StaticBody2D with CollisionShape2D |
| Multiple TileMapLayers | Separate Node2D containers (_floorLayer, _wallLayer) |
| Atlas coordinates | Grid array indices (x, y) |

---

### Painting Tiles in the Editor

When working with real TileSets in the Godot editor:

1. Select the `TileMapLayer` node.
2. The **TileMap** panel opens at the bottom of the editor.
3. Select a tile from the palette on the left.
4. Paint modes:
   - **Paint**: Click or drag to place tiles.
   - **Line**: Draw a straight line of tiles.
   - **Rect**: Fill a rectangle with tiles.
   - **Bucket Fill**: Fill an area with tiles.
   - **Eraser**: Remove tiles.
5. Use Ctrl+Z to undo.

> In our project, we generate the level with code instead of painting manually. But the concept is the same: each grid cell gets assigned a tile type.

---

### Collision Tiles (Physics Layers on Tiles)

#### How Collision Works with Tiles

In a real TileSet:
1. Open the TileSet resource in the Inspector.
2. Go to the **Physics** tab.
3. Add a **Physics Layer**.
4. Select each wall tile and draw a collision polygon (usually a full rectangle).
5. Tiles with collision shapes will block CharacterBody2D movement.

#### In Our Code

We achieve the same effect by creating a `StaticBody2D` for each wall tile:

```csharp
var body = new StaticBody2D();
body.CollisionLayer = 2; // walls layer
body.CollisionMask = 0;  // walls do not detect anything

// The player's CollisionMask includes layer 2 (walls),
// so MoveAndSlide() will stop the player at wall tiles.
```

The player has:
- `CollisionLayer = 1` (player)
- `CollisionMask = 2` (walls) -- detects wall tiles

This means the player's `MoveAndSlide()` will automatically stop at wall tiles.

---

### Multiple Layers (Background, Foreground, Collision)

Our level generator uses two layer nodes:

```csharp
// In _Ready():
_floorLayer = new Node2D();
_floorLayer.Name = "FloorLayer";
AddChild(_floorLayer);

_wallLayer = new Node2D();
_wallLayer.Name = "WallLayer";
AddChild(_wallLayer);
```

- **FloorLayer** (`_floorLayer`): Contains only `ColorRect` nodes. No collision. These are the passable ground tiles.
- **WallLayer** (`_wallLayer`): Contains `StaticBody2D` nodes with collision shapes and visuals. These block the player.

The floor layer is added first, so walls render on top of floors. This layering creates visual depth.

In a real TileMap project, you would have separate `TileMapLayer` nodes:

```
LevelGenerator (Node2D)
  +-- BackgroundTileMapLayer   -- grass, dirt, decorations
  +-- CollisionTileMapLayer    -- walls, obstacles (with physics)
  +-- Player
```

## Summary
- TileMapLayer (Godot 4.4+) replaces the old TileMap node with separate, composable layer nodes.
- TileSet resources define atlas sources, tile properties, and physics layers.
- Tiles can be placed in the editor via painting or in code via `SetCell()`.
- Multiple TileMapLayer nodes create layered worlds (background, foreground, collision).
- Programmatic tile creation with ColorRect and StaticBody2D demonstrates the same grid-based concepts.

## Next Steps
In Lesson 41, you will learn about auto-tiling and terrain rules -- how Godot can automatically select the right tile variant based on neighboring tiles, plus how to use tile alternatives for visual variety.
