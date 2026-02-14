# Lesson 25 Exercises

## Exercise 1: Moving Platform

**Difficulty:** Medium

**Description:** Add a platform that moves horizontally back and forth. The player should ride on top of it.

**Requirements:**
1. Create a new scene with an **AnimatableBody2D** root node (not StaticBody2D).
2. The platform moves between two X positions at a constant speed.
3. The player standing on the platform moves with it.
4. Make the platform a different color (e.g., cyan) to distinguish it.

**Hints:**
- Use **AnimatableBody2D** instead of StaticBody2D. AnimatableBody2D can be moved in code and will carry physics bodies standing on top of it.
- Add exports for `MoveSpeed` and `MoveDistance`.
- In `_PhysicsProcess`, move the platform using `Position`:
  ```csharp
  using Godot;

  public partial class MovingPlatform : AnimatableBody2D
  {
      [Export] public float MoveSpeed = 50.0f;
      [Export] public float MoveDistance = 150.0f;

      private Vector2 _startPosition;
      private float _direction = 1.0f;

      public override void _Ready()
      {
          _startPosition = GlobalPosition;
      }

      public override void _PhysicsProcess(double delta)
      {
          Vector2 newPos = GlobalPosition;
          newPos.X += _direction * MoveSpeed * (float)delta;

          if (newPos.X > _startPosition.X + MoveDistance)
          {
              _direction = -1.0f;
          }
          else if (newPos.X < _startPosition.X - MoveDistance)
          {
              _direction = 1.0f;
          }

          GlobalPosition = newPos;
      }
  }
  ```
- Instance the moving platform in Main.tscn and place it between two normal platforms.
- Use `sync_to_physics = true` on the AnimatableBody2D for smooth behavior.

**What You Will Learn:**
- The difference between StaticBody2D (never moves), AnimatableBody2D (moved by code), and CharacterBody2D (moved by `MoveAndSlide`)
- How physics bodies interact with moving surfaces
- Export-driven configuration for reusable components
