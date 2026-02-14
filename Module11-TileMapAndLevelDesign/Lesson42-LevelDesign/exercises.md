# Lesson 42 Exercises

## Exercise 1: Procedural Platformer Level

**Difficulty:** Hard

**Description:** Create an alternative level generation mode that produces a side-scrolling platformer layout with platforms, gaps, and collectible coins.

**Requirements:**
1. Add a new method `GeneratePlatformer()` that creates a platformer layout.
2. Press **P** to switch to platformer mode (press **R** for cave mode).
3. The platformer level should have:
   - A solid ground floor (bottom 2 rows of the grid are walls).
   - Solid walls on the left and right edges.
   - 5-8 floating platforms at various heights and positions.
   - Each platform is 3-8 tiles wide.
   - Gaps between platforms (2-4 tiles wide).
   - Collectible coins (small yellow squares) placed above some platforms.
4. Coins are `Area2D` nodes that disappear when the player touches them.
5. Display a coin counter in the UI.

**Hints:**
- Platform generation loop:
  ```csharp
  int platformY = GridHeight - 5; // Start above the ground
  int platformX = 3;

  while (platformY > 3)
  {
      int platformLength = (int)GD.RandRange(3, 8);

      for (int i = 0; i < platformLength; i++)
      {
          _grid[platformX + i, platformY] = 1; // Wall tile for platform
      }

      // Place coins above platform
      for (int i = 1; i < platformLength - 1; i++)
      {
          if (GD.Randf() < 0.5f)
              _grid[platformX + i, platformY - 1] = 3; // Coin
      }

      // Move to next platform position
      int gapWidth = (int)GD.RandRange(2, 4);
      platformX += platformLength + gapWidth;

      if (platformX >= GridWidth - 5)
      {
          platformX = (int)GD.RandRange(2, 6);
          platformY -= (int)GD.RandRange(3, 5);
      }
  }
  ```
- Create coins as Area2D nodes:
  ```csharp
  private void CreateCoinTile(Vector2 position)
  {
      var coin = new Area2D();
      coin.Position = position + new Vector2(CellSize / 2, CellSize / 2);
      coin.CollisionLayer = 0;
      coin.CollisionMask = 1; // Detect player

      var shape = new CollisionShape2D();
      var rectShape = new RectangleShape2D();
      rectShape.Size = new Vector2(12, 12);
      shape.Shape = rectShape;
      coin.AddChild(shape);

      var visual = new ColorRect();
      visual.OffsetLeft = -6;
      visual.OffsetTop = -6;
      visual.OffsetRight = 6;
      visual.OffsetBottom = 6;
      visual.Color = new Color(1.0f, 0.9f, 0.0f, 1.0f); // Gold
      coin.AddChild(visual);

      coin.BodyEntered += (body) =>
      {
          if (body.IsInGroup("Player"))
          {
              _coinsCollected++;
              GD.Print($"Coin! Total: {_coinsCollected}");
              coin.QueueFree();
          }
      };

      _coinLayer.AddChild(coin);
  }
  ```
- You will need a third layer node for coins:
  ```csharp
  _coinLayer = new Node2D();
  _coinLayer.Name = "CoinLayer";
  AddChild(_coinLayer);
  ```

**What You Will Learn:**
- Multiple level generation algorithms in one system
- Area2D for trigger zones (coin collection)
- Lambda-based signal connections for dynamic nodes
- Switching between generation modes at runtime
- Grid-based game object placement
