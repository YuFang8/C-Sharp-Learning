# Lesson 41 Exercises

## Exercise 1: Destructible Tiles

**Difficulty:** Medium

**Description:** Allow the player to destroy certain wall tiles by left-clicking on them. Only specially marked "destructible" tiles can be broken.

**Requirements:**
1. Add a new tile type: `2 = destructible wall`.
2. After generating the cave, mark ~30% of interior walls as destructible.
3. Destructible walls should have a visually different color (lighter, slightly greenish).
4. When the player left-clicks, convert the clicked tile from wall to floor:
   - Calculate the grid position from the mouse's world position.
   - Remove the `StaticBody2D` and replace with a floor `ColorRect`.
5. Add a particle burst effect when a tile is destroyed (use `CpuParticles2D`).
6. Border walls (edges of the map) should NOT be destructible.

**Hints:**
- Track wall bodies with a dictionary:
  ```csharp
  private Dictionary<Vector2I, StaticBody2D> _wallBodies = new();
  ```
- When creating destructible walls, store them:
  ```csharp
  if (destructible)
  {
      _wallBodies[new Vector2I(gridX, gridY)] = body;
  }
  ```
- Handle mouse click in `_UnhandledInput`:
  ```csharp
  if (@event is InputEventMouseButton mouseEvent
      && mouseEvent.Pressed
      && mouseEvent.ButtonIndex == MouseButton.Left)
  {
      Vector2 mousePos = GetGlobalMousePosition();
      Vector2I gridPos = WorldToGrid(mousePos);
      DestroyTile(gridPos);
  }
  ```
- Destruction effect with CpuParticles2D:
  ```csharp
  var particles = new CpuParticles2D();
  particles.Position = worldPosition;
  particles.Emitting = true;
  particles.OneShot = true;
  particles.Amount = 8;
  particles.Lifetime = 0.4f;
  particles.Direction = new Vector2(0, -1);
  particles.Spread = 180.0f;
  particles.InitialVelocityMin = 50.0f;
  particles.InitialVelocityMax = 120.0f;
  particles.Gravity = new Vector2(0, 300);
  particles.Color = new Color(0.6f, 0.4f, 0.2f, 1.0f); // Brown dust
  ```

**What You Will Learn:**
- `Dictionary<Vector2I, Node>` for tracking specific grid cells
- `GetGlobalMousePosition()` for world-space mouse coordinates
- Runtime node removal and replacement
- `CpuParticles2D` for simple visual effects
- `InputEventMouseButton` handling with button index checks
