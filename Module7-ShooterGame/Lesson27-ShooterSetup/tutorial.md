# Lesson 27: Shooter Game -- Project Setup, Bullets, and Player

## Learning Objectives
- Set up a Godot 4.6 C# top-down shooter project with physics layers
- Understand physics layer/mask system for controlling which objects collide
- Create a bullet scene with Area2D, direction-based movement, and lifetime management
- Implement duck typing with `HasMethod()` and `Call()` for flexible damage dealing
- Build a player with mouse aiming, fire rate cooldown, and shooting mechanics
- Use `GetGlobalMousePosition()` for aim direction calculation
- Add a Marker2D for defining a bullet spawn point (muzzle)

## Content

In this lesson, you will begin building a **top-down wave-based shooter** using Godot 4.6 and C#. The player moves with WASD, aims with the mouse, and shoots bullets at enemies. This first lesson covers project setup, the bullet system, and the player scene with shooting mechanics.

---

### Step 1: Project Setup

1. Open Godot 4.6, create a new project called **ShooterGame** with C# support.
2. Go to **Project > Project Settings > Display > Window**:
   - **Viewport Width**: `1280`
   - **Viewport Height**: `720`
3. Go to **Project > Project Settings > Input Map** and add:
   - `move_left` -- **A** key and **Left Arrow**
   - `move_right` -- **D** key and **Right Arrow**
   - `move_up` -- **W** key and **Up Arrow**
   - `move_down` -- **S** key and **Down Arrow**
   - `shoot` -- **Left Mouse Button** and **Space** key
4. Go to **Project > Project Settings > Layer Names > 2D Physics** and name the layers:
   - Layer 1: `player`
   - Layer 2: `enemies`
   - Layer 3: `bullets`

> **Physics layers** let you control which objects can collide with each other. Bullets should hit enemies but not the player. Enemies should collide with the player but not each other.

---

### Step 2: Create the Bullet Scene

The bullet is an **Area2D** that moves in a direction and damages anything it touches.

1. Create a new scene with an **Area2D** root. Rename to `Bullet`.
2. Set physics layers:
   - **Collision Layer**: 3 (bullets)
   - **Collision Mask**: 2 (enemies) -- bullets only detect enemies.
3. Add a **ColorRect** child. Rename to `Sprite`.
   - Offsets: `left=-8, top=-2, right=8, bottom=2` (16x4 rectangle).
   - Color: yellow `Color(1, 1, 0, 1)`.
4. Add a **CollisionShape2D** child.
   - Shape: **RectangleShape2D**, size `16 x 4`.
5. Add a **VisibleOnScreenNotifier2D** child (to auto-delete when off screen).
6. Save as `res://scenes/Bullet.tscn`.

Scene tree:
```
Bullet (Area2D) [Layer: 3, Mask: 2]
  +-- Sprite (ColorRect)                  -- 16x4 yellow rectangle
  +-- CollisionShape2D                    -- 16x4 shape
  +-- VisibleOnScreenNotifier2D           -- screen exit detection
```

#### Connect Signals in the Editor

- Select the Bullet (Area2D) node, go to **Node > Signals**, and connect `body_entered` to the Bullet node itself. This creates the `OnBodyEntered` method stub.
- Select the VisibleOnScreenNotifier2D, connect `screen_exited` to the Bullet node.

---

### Step 3: Bullet Script

1. Attach a script to Bullet, save as `res://scripts/Bullet.cs`.
2. Replace contents with:

```csharp
using Godot;

public partial class Bullet : Area2D
{
    [Export]
    public float Speed = 800.0f;

    [Export]
    public int Damage = 10;

    public Vector2 Direction = Vector2.Right;

    private float _lifetime = 3.0f;
    private float _timer = 0.0f;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        Position += Direction * Speed * (float)delta;

        // Auto-destroy after lifetime expires
        _timer += (float)delta;
        if (_timer >= _lifetime)
        {
            QueueFree();
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.HasMethod("TakeDamage"))
        {
            body.Call("TakeDamage", Damage);
        }
        QueueFree();
    }
}
```

### Key Concepts Explained

**`public Vector2 Direction = Vector2.Right;`**
This is a public field (not an export) that gets set by the player script before the bullet is added to the scene tree. The player calculates the direction from the muzzle to the mouse cursor.

**`body.HasMethod("TakeDamage")`**
This checks if the colliding body has a method called `TakeDamage`. This is a form of **duck typing** -- if it can take damage, we call the method regardless of the specific type. This is more flexible than checking for a specific class.

**`body.Call("TakeDamage", Damage)`**
`Call()` invokes a method by name using Godot's variant system. This allows the bullet to damage any node that has a `TakeDamage` method, whether it is a normal enemy, a boss, or any other damageable object.

**Lifetime system**
The `_timer` accumulates elapsed time. When it exceeds `_lifetime` (3 seconds), the bullet is destroyed. This prevents bullets from flying forever and consuming memory.

---

### Step 4: Create the Player Scene

The player uses **CharacterBody2D** for movement with `MoveAndSlide()`.

1. Create a new scene with a **CharacterBody2D** root. Rename to `Player`.
2. Add to group `Player`.
3. Set physics layers:
   - **Collision Layer**: 1 (player)
   - **Collision Mask**: 2 (enemies) -- detects enemy collisions.
4. Add a **CollisionShape2D** child:
   - Shape: **RectangleShape2D**, size `32 x 32`.
5. Add a **ColorRect** child. Rename to `Sprite`.
   - Offsets: `left=-16, top=-16, right=16, bottom=16`.
   - Color: blue `Color(0.2, 0.6, 1, 1)`.
6. Add a **Marker2D** child. Rename to `Muzzle`.
   - Position: `(20, 0)` -- this is where bullets spawn, slightly in front of the player.
7. Add an **AudioStreamPlayer2D** child. Rename to `ShootSound`.
   - Leave the Stream property empty (no audio file needed for now).
8. Save as `res://scenes/Player.tscn`.

Scene tree:
```
Player (CharacterBody2D) [Group: Player, Layer: 1, Mask: 2]
  +-- CollisionShape2D    -- 32x32 shape
  +-- Sprite (ColorRect)  -- 32x32 blue square
  +-- Muzzle (Marker2D)   -- position (20, 0)
  +-- ShootSound (AudioStreamPlayer2D)
```

---

### Step 5: Player Script

1. Attach a script to Player, save as `res://scripts/ShootingPlayer.cs`.
2. Replace contents with:

```csharp
using Godot;

public partial class ShootingPlayer : CharacterBody2D
{
    [Export] public PackedScene BulletScene { get; set; }
    [Export] public float Speed = 200.0f;
    [Export] public float FireRate = 0.2f;
    [Export] public int Health = 100;

    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    private bool _canShoot = true;
    private Timer _shootTimer;

    public override void _Ready()
    {
        _shootTimer = new Timer();
        _shootTimer.WaitTime = FireRate;
        _shootTimer.OneShot = true;
        _shootTimer.Timeout += () => _canShoot = true;
        AddChild(_shootTimer);
    }

    public override void _PhysicsProcess(double delta)
    {
        // Movement: WASD + Arrow keys
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = direction * Speed;
        MoveAndSlide();

        // Shooting: left click or space
        if (Input.IsActionPressed("shoot") && _canShoot)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (BulletScene == null) return;

        _canShoot = false;
        _shootTimer.Start();

        var bullet = BulletScene.Instantiate<Bullet>();
        bullet.Position = GetNode<Marker2D>("Muzzle").GlobalPosition;
        bullet.Direction = (GetGlobalMousePosition() - GlobalPosition).Normalized();
        bullet.Rotation = bullet.Direction.Angle();

        GetTree().Root.AddChild(bullet);

        // Play shoot sound (only if audio is loaded)
        var sound = GetNode<AudioStreamPlayer2D>("ShootSound");
        if (sound.Stream != null)
        {
            sound.Play();
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        GD.Print($"Player took {damage} damage! HP: {Health}");
        EmitSignal(SignalName.HealthChanged, Health);

        if (Health <= 0)
        {
            GD.Print("Player died!");
            QueueFree();
        }
    }
}
```

### Key Concepts Explained

**Fire Rate Cooldown**
```csharp
private bool _canShoot = true;
private Timer _shootTimer;
```
The `_canShoot` flag prevents the player from shooting every frame. When the player shoots, `_canShoot` is set to false and the timer starts. After `FireRate` seconds (0.2s), the timer fires and sets `_canShoot` back to true.

**Aiming Toward the Mouse**
```csharp
bullet.Direction = (GetGlobalMousePosition() - GlobalPosition).Normalized();
```
`GetGlobalMousePosition()` returns the mouse position in world coordinates. Subtracting the player position gives a vector pointing from the player to the mouse. `.Normalized()` makes it a unit vector (length 1) so the bullet speed is consistent regardless of mouse distance.

**`bullet.Rotation = bullet.Direction.Angle()`**
This rotates the bullet sprite to face the direction it is traveling. `.Angle()` returns the angle of the vector in radians.

**Adding Bullets to Root**
```csharp
GetTree().Root.AddChild(bullet);
```
We add bullets to the scene root instead of as children of the player. This way, bullets are independent -- they do not move when the player moves and persist even if the player is destroyed.

**`Input.IsActionPressed` vs `IsActionJustPressed`**
We use `IsActionPressed` (not JustPressed) so the player can hold the button for continuous fire. The fire rate timer controls the actual shooting speed.

---

## Summary
- The Shooter project uses named physics layers (player, enemies, bullets) to control collision interactions.
- Bullets are Area2D nodes that move in a set direction and use duck typing (`HasMethod`/`Call`) to deal damage.
- The player uses Marker2D for a muzzle position and `GetGlobalMousePosition()` for aim direction.
- A fire rate cooldown timer prevents unlimited shooting speed.
- Bullets are added to the scene root so they are independent of the player node.

## Next Steps
In the next lesson, you will create chase-AI enemies with health and damage systems, including damage flash effects and a `Died` signal with score value parameters.
