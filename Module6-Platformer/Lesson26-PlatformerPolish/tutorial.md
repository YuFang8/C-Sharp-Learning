# Lesson 26: Platformer -- Camera, UI, and Final Integration

## Learning Objectives
- Add a Camera2D to follow the player through the level
- Place coins and enemies throughout the level using scene instancing
- Create a UI layer with CanvasLayer for score display
- Test and troubleshoot a complete platformer game
- Understand how Camera2D follows a parent node automatically

## Content

In this final Platformer lesson, you will add a camera that follows the player, place all the coins and enemies in the level, set up the UI overlay, and test the complete game.

---

### Step 11: Add Camera Following the Player

We need the camera to follow the player as they move through the level.

1. In the Main scene, add a **Camera2D** node as a child of the **Player** node (or as a separate node that you move in code).

**Simplest approach -- child of Player:**
- Remove the existing Camera2D from Main (if present).
- Select the Player instance in Main.tscn.
- Add a **Camera2D** child to it.
- The camera will automatically follow the Player.

**Alternative -- separate camera with code:**
If you want the camera as a child of Main instead:
```csharp
// In GameManager._Process:
var camera = GetNode<Camera2D>("Camera2D");
camera.Position = _player.GlobalPosition;
```

For this project, the simplest approach is to make Camera2D a child of the Player instance.

---

### Step 12: Place Coins and Enemies, Then Test

#### Place Coins

1. Instance `Coin.tscn` as children of Main.
2. Place coins on top of platforms. Suggested positions:

| Coin | Position | Platform |
|------|----------|----------|
| Coin1 | (300, 540) | Platform1 |
| Coin2 | (600, 430) | Platform2 |
| Coin3 | (950, 330) | Platform3 |
| Coin4 | (200, 330) | Platform4 |
| Coin5 | (580, 210) | Platform5 |
| Coin6 | (1200, 540) | Platform6 |
| Coin7 | (450, 660) | Ground level |

#### Place Enemies

3. Instance `Enemy.tscn` as children of Main.
4. Place enemies on platforms:

| Enemy | Position | Patrol Distance |
|-------|----------|-----------------|
| Enemy1 | (600, 430) | 80 |
| Enemy2 | (950, 330) | 80 |

#### Add UI

5. Add a **CanvasLayer** child to Main. Rename to `UI`.
6. Add a **Label** child to UI. Rename to `ScoreLabel`.
   - Position: top-left area.
   - Font size: 24.
   - Text: `Coins: 0/0`.

#### Set Main Scene

7. Set `res://scenes/Main.tscn` as the main scene in Project Settings.

#### Test the Game

Press **F5** and verify:
- Player spawns on the ground and falls with gravity.
- WASD/arrows move left/right, Space/W/Up to jump.
- Player can land on platforms.
- Coins disappear when touched, score updates.
- Enemies patrol back and forth on platforms.
- Touching an enemy respawns the player.
- Falling off the bottom respawns the player.
- Camera follows the player.

#### Troubleshooting

| Problem | Solution |
|---------|----------|
| Player falls through ground | Ensure Ground has a CollisionShape2D and is a StaticBody2D |
| Cannot jump | Check that "jump" input action is mapped to Space/W/Up |
| Coins not collected | Verify Coin is Area2D, Player is in "Player" group, Coin is in "coins" group |
| Enemy does not patrol | Make sure PatrolEnemy has the script attached and Gravity is set |
| Death zone does not work | Check position is below Y=720 and shape is wide enough |

---

### Summary of C# Concepts Used

| Concept | Where Used | Description |
|---------|-----------|-------------|
| `CharacterBody2D` | Player, Enemy | Physics body with `MoveAndSlide()` and `IsOnFloor()` |
| `StaticBody2D` | Platforms | Immovable collision body for level geometry |
| `Area2D` | Coin, DeathZone, HitZone | Detects overlaps without physics response |
| Groups | Player, coins, enemies | Tag nodes for easy identification and bulk operations |
| `GetTree().GetNodesInGroup()` | GameManager | Find all nodes of a certain type dynamically |
| Pattern matching `is` | GameManager | Type check + cast in one expression |
| `foreach` loops | GameManager | Iterate through collections |
| `[Export]` properties | Player, Enemy | Configure per-instance values in the editor |
| `Input.GetAxis()` | Player | Returns -1 to 1 from two opposing actions |
| Custom signals | Coin | Decouple event source from event handler |

---

### Complete File List

```
project/
  project.godot          -- Project configuration (1280x720, input mappings)
  Platformer.csproj      -- C# project file
  scenes/
    Main.tscn            -- Level layout with platforms, coins, enemies
    Player.tscn          -- Player character (CharacterBody2D, blue square)
    Coin.tscn            -- Collectible coin (Area2D, yellow square)
    Enemy.tscn           -- Patrol enemy (CharacterBody2D, red square)
  scripts/
    Player.cs            -- Movement, gravity, jumping, respawn
    PatrolEnemy.cs       -- Back-and-forth patrol AI
    Coin.cs              -- Collection detection and signal
    GameManager.cs       -- Score tracking, death zone, enemy collision
```

---

### Parallax Scrolling

Parallax scrolling creates the illusion of depth by moving background layers at
different speeds relative to the camera. Layers that represent objects farther away
(sky, distant mountains) move slower than layers that represent objects closer to
the player (trees, foreground details). This is a classic technique used in side-scrolling
platformers to make the world feel larger and more immersive.

#### Scene Tree Setup

```
# Scene tree for parallax backgrounds:
Main (Node2D)
  ParallaxBackground
    ParallaxLayer (sky -- slowest)
      ColorRect (or Sprite2D)
    ParallaxLayer (mountains -- medium)
      ColorRect (or Sprite2D)
    ParallaxLayer (trees -- fastest)
      ColorRect (or Sprite2D)
  Camera2D
  Player
  TileMapLayer
```

#### Setting Up in the Editor

1. Add a **ParallaxBackground** node to your Main scene
2. Add **ParallaxLayer** children (one per depth layer)
3. Set **Motion > Scale** on each ParallaxLayer:
   - Sky: `Scale = (0.1, 0.1)` -- barely moves
   - Mountains: `Scale = (0.3, 0.3)` -- moves slowly
   - Trees: `Scale = (0.7, 0.7)` -- moves faster
4. Add a visual node (ColorRect or Sprite2D) as a child of each ParallaxLayer
5. Set **Motion > Mirroring** to tile the background seamlessly (e.g., `(1920, 0)` for horizontal tiling)

#### Programmatic Setup Example

```csharp
// Parallax creates depth by moving background layers at different speeds
// Layers farther away move slower than the camera

// Setup in editor:
// 1. Add ParallaxBackground node
// 2. Add ParallaxLayer children (one per depth layer)
// 3. Set Motion > Scale on each layer:
//    - Sky:       Scale = (0.1, 0.1)  -- barely moves
//    - Mountains: Scale = (0.3, 0.3)  -- moves slowly
//    - Trees:     Scale = (0.7, 0.7)  -- moves faster
// 4. Add visual (ColorRect or Sprite2D) as child of each ParallaxLayer
// 5. Set Motion > Mirroring to tile the background seamlessly

// Programmatic setup example:
public partial class ParallaxSetup : Node2D
{
    public override void _Ready()
    {
        var bg = GetNode<ParallaxBackground>("ParallaxBackground");

        // Sky layer -- very slow
        var skyLayer = new ParallaxLayer();
        skyLayer.MotionScale = new Vector2(0.1f, 0.1f);
        skyLayer.MotionMirroring = new Vector2(1920, 0); // tile horizontally
        bg.AddChild(skyLayer);

        var sky = new ColorRect();
        sky.Size = new Vector2(1920, 1080);
        sky.Color = new Color(0.4f, 0.6f, 0.9f);
        skyLayer.AddChild(sky);

        // Mountain layer -- medium speed
        var mtLayer = new ParallaxLayer();
        mtLayer.MotionScale = new Vector2(0.3f, 0.3f);
        mtLayer.MotionMirroring = new Vector2(1920, 0);
        bg.AddChild(mtLayer);

        // Tree layer -- faster
        var treeLayer = new ParallaxLayer();
        treeLayer.MotionScale = new Vector2(0.7f, 0.7f);
        treeLayer.MotionMirroring = new Vector2(1920, 0);
        bg.AddChild(treeLayer);
    }
}
```

#### Key Concepts

- **MotionScale < 1.0** makes the layer move slower than the camera (appears farther away).
  A scale of `0.1` means the layer moves at 10% of the camera speed, simulating a very
  distant background like a sky.
- **MotionScale = 1.0** moves the layer at the same speed as the camera (same depth as
  gameplay elements). You typically do not need a parallax layer at this scale.
- **MotionMirroring** repeats the layer seamlessly so it tiles infinitely. Set this to
  the width of your background image (e.g., `Vector2(1920, 0)`) for horizontal scrolling.
- **ParallaxBackground** automatically tracks the active **Camera2D** -- no extra code
  is needed to sync the background with camera movement.
- For quick prototyping, use **ColorRect** nodes with solid colors or gradients for each
  layer. Replace them with **Sprite2D** nodes using actual background art for the final game.

---

## Summary
- Camera2D as a child of the Player node automatically follows the player through the level.
- Scene instancing lets you place multiple copies of Coin and Enemy throughout the level with unique positions and configurations.
- CanvasLayer keeps UI elements fixed on screen regardless of camera position.
- **Parallax scrolling** creates depth by moving background layers at different speeds -- use MotionScale values less than 1.0 for distant layers and MotionMirroring to tile them seamlessly.
- The complete Platformer features gravity, jumping, collectibles, patrol enemies, death zones, and a win condition.

## Next Steps
You have completed the Platformer. In Module 7, you will build a top-down wave-based shooter with mouse aiming, bullet physics, chase AI enemies, and a wave spawning system -- introducing more advanced game systems and physics layer management.
