# Godot C# Quick Reference Cheat Sheet

## Lesson Reference

| Module | Lessons | Topic |
|--------|---------|-------|
| M1 | 1-8 | C# Basics |
| M2 | 9-11 | OOP |
| M3 | 12-15 | Godot Basics |
| M4 | 16-20 | 2D Core Techniques |
| M5 | 21-23 | Dodge Game |
| M6 | 24-26 | Platformer |
| M7 | 27-29 | Shooter Game |
| M8 | 30-33 | Design Patterns |
| M9 | 34-36 | State Machines |
| M10 | 37-39 | Game Juice |
| M11 | 40-42 | TileMap & Level Design |
| M12 | 43-44 | Save/Load System |
| M13 | 45-47 | Pathfinding |
| M14 | 48-50 | Dialogue & Inventory |
| M15 | 51-53 | Procedural Generation |
| M16 | 54-58 | Capstone Roguelike |
| M17 | 59-60 | Publishing |
| M18 | 61-63 | Multiplayer |

## Node Operations
```csharp
var node = GetNode<Node2D>("NodeName");        // Get child node
var parent = GetParent<Node2D>();              // Get parent node
var children = GetChildren();                   // Get all children
AddChild(newNode);                             // Add child node
RemoveChild(node);                             // Remove child node
node.QueueFree();                              // Delete node
```

## Scene Operations
```csharp
var scene = GD.Load<PackedScene>("res://Enemy.tscn");
var instance = scene.Instantiate<Enemy>();
GetTree().ChangeSceneToFile("res://Level2.tscn");
```

## Input
```csharp
Input.IsActionPressed("action_name")           // Held down
Input.IsActionJustPressed("action_name")       // Just pressed
Input.IsActionJustReleased("action_name")      // Just released
Input.GetVector("left", "right", "up", "down") // Direction vector
Input.GetAxis("negative", "positive")          // Axis value
```

## Signals
```csharp
[Signal]
public delegate void MySignalEventHandler(int value);
EmitSignal(SignalName.MySignal, 42);
otherNode.MySignal += OnMySignal;
```

## Math
```csharp
Mathf.Clamp(value, min, max)                   // Clamp to range
Mathf.Lerp(from, to, weight)                   // Linear interpolation
Mathf.Abs(value)                               // Absolute value
Mathf.Sign(value)                              // Sign (-1, 0, 1)
vector.Normalized()                            // Unit vector
vector.Length()                                // Vector length
vector.DistanceTo(other)                       // Distance between points
```

## Random Numbers
```csharp
GD.Randf()                                     // 0.0 - 1.0
GD.RandRange(min, max)                         // min - max
GD.Randi() % 100                               // 0 - 99 integer
```

## Timer
```csharp
await ToSignal(GetTree().CreateTimer(1.0), "timeout");
```

## Groups
```csharp
AddToGroup("enemies");
IsInGroup("enemies");
GetTree().GetNodesInGroup("enemies");
GetTree().GetFirstNodeInGroup("Player");
```

## Script Lifecycle
```csharp
public override void _Ready() { }              // Node enters scene tree
public override void _Process(double delta) { } // Called every frame
public override void _PhysicsProcess(double delta) { } // Fixed timestep
public override void _Input(InputEvent @event) { }     // Input events
public override void _ExitTree() { }           // Node leaves scene tree
```

## Export Variables
```csharp
[Export] public float Speed = 200.0f;
[Export] public int Health = 100;
[Export] public PackedScene EnemyScene { get; set; }
[Export] public NodePath TargetPath { get; set; }
```

## Common Patterns

### Clamping Position to Screen
```csharp
var screenSize = GetViewportRect().Size;
Position = new Vector2(
    Mathf.Clamp(Position.X, 0, screenSize.X),
    Mathf.Clamp(Position.Y, 0, screenSize.Y)
);
```

### Smooth Movement
```csharp
Position = Position.Lerp(targetPosition, 0.1f);
```

### Spawning Instances
```csharp
var enemy = EnemyScene.Instantiate<Enemy>();
enemy.Position = spawnPoint;
GetTree().Root.AddChild(enemy);
```

### Screen Shake
```csharp
var camera = GetNode<Camera2D>("Camera2D");
var tween = CreateTween();
tween.TweenProperty(camera, "offset", new Vector2(10, 0), 0.05);
tween.TweenProperty(camera, "offset", new Vector2(-10, 0), 0.05);
tween.TweenProperty(camera, "offset", Vector2.Zero, 0.05);
```

## State Machine Pattern
```csharp
public interface IState
{
    void Enter();
    void Exit();
    void Update(double delta);
    void PhysicsUpdate(double delta);
}

// Usage: StateMachine manages current state, calls Transition("StateName")
```

## Singleton (Autoload)
```csharp
public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }
}
// Register as Autoload in Project Settings
```

## Observer Pattern (C# Events)
```csharp
// Publisher
public event Action<int> OnScoreChanged;
OnScoreChanged?.Invoke(newScore);

// Subscriber
publisher.OnScoreChanged += HandleScoreChanged;
```

## Object Pool
```csharp
private Queue<Node2D> _pool = new();

public Node2D Get()
{
    if (_pool.Count > 0)
    {
        var obj = _pool.Dequeue();
        obj.Visible = true;
        return obj;
    }
    return scene.Instantiate<Node2D>();
}

public void Return(Node2D obj)
{
    obj.Visible = false;
    _pool.Enqueue(obj);
}
```

## Tween Animations
```csharp
var tween = CreateTween();
tween.TweenProperty(node, "position", targetPos, 0.3f);
tween.TweenProperty(node, "modulate:a", 0.0f, 0.2f);
tween.TweenCallback(Callable.From(() => node.QueueFree()));

// Easing
tween.SetEase(Tween.EaseType.Out);
tween.SetTrans(Tween.TransitionType.Bounce);
```

## TileMapLayer
```csharp
var tileMap = GetNode<TileMapLayer>("TileMapLayer");
Vector2I cell = tileMap.LocalToMap(position);         // World to cell
Vector2 world = tileMap.MapToLocal(cell);             // Cell to world
tileMap.SetCell(cell, sourceId, atlasCoords);         // Set tile
tileMap.EraseCell(cell);                              // Remove tile
int tileId = tileMap.GetCellSourceId(cell);           // Get tile type
```

## Save/Load with JSON
```csharp
using System.Text.Json;

// Save
string json = JsonSerializer.Serialize(data);
using var file = FileAccess.Open("user://save.json", FileAccess.ModeFlags.Write);
file.StoreString(json);

// Load
using var file = FileAccess.Open("user://save.json", FileAccess.ModeFlags.Read);
string json = file.GetAsText();
var data = JsonSerializer.Deserialize<SaveData>(json);
```

## Navigation
```csharp
var agent = GetNode<NavigationAgent2D>("NavigationAgent2D");
agent.TargetPosition = target.GlobalPosition;
Vector2 nextPos = agent.GetNextPathPosition();
Vector2 direction = (nextPos - GlobalPosition).Normalized();
Velocity = direction * Speed;
MoveAndSlide();
```

## Multiplayer RPCs
```csharp
[Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true)]
public void TakeDamage(int amount)
{
    Health -= amount;
}

// Call from any peer:
Rpc(MethodName.TakeDamage, 10);
```

## Physics Queries
```csharp
// Point query
var spaceState = GetWorld2D().DirectSpaceState;
var query = new PhysicsPointQueryParameters2D();
query.Position = point;
query.CollideWithAreas = true;
var results = spaceState.IntersectPoint(query);

// Raycast
var rayQuery = PhysicsRayQueryParameters2D.Create(from, to);
var result = spaceState.IntersectRay(rayQuery);
if (result.Count > 0)
{
    var collider = result["collider"].As<Node2D>();
}
```

## Damage Numbers (Floating Text)
```csharp
var label = new Label();
label.Text = damage.ToString();
label.GlobalPosition = position;
GetTree().Root.AddChild(label);

var tween = label.CreateTween();
tween.TweenProperty(label, "position:y", label.Position.Y - 40, 0.5f);
tween.Parallel().TweenProperty(label, "modulate:a", 0.0f, 0.5f);
tween.TweenCallback(Callable.From(() => label.QueueFree()));
```

## Enum
```csharp
enum GameState { MainMenu, Playing, Paused, GameOver }
enum Rarity { Common, Uncommon, Rare, Epic, Legendary }

GameState state = GameState.Playing;
string name = state.ToString();                // "Playing"
GameState parsed = Enum.Parse<GameState>("Paused");
```

## Dictionary
```csharp
Dictionary<string, int> inventory = new()
{
    { "Sword", 1 },
    { "Potion", 5 }
};
inventory["Arrow"] = 20;                       // Add/set
int count = inventory["Potion"];               // Access
inventory.ContainsKey("Shield");               // Check key
inventory.TryGetValue("Sword", out int val);   // Safe access
inventory.Remove("Arrow");                     // Remove
foreach (var kvp in inventory)                 // Loop
    GD.Print($"{kvp.Key}: {kvp.Value}");
```

## Try-Catch
```csharp
try
{
    int value = int.Parse(input);
}
catch (FormatException e)
{
    GD.PrintErr($"Invalid input: {e.Message}");
}
finally
{
    // Always runs
}

// Safe parse
if (int.TryParse(input, out int result))
    GD.Print(result);
```

## String Methods
```csharp
string s = "  Hello World  ";
s.Trim()                    // "Hello World"
s.ToUpper()                 // "  HELLO WORLD  "
s.ToLower()                 // "  hello world  "
s.Contains("World")         // true
s.Replace("World", "Godot") // "  Hello Godot  "
s.Substring(2, 5)           // "Hello"
s.Split(' ')                // string[] { "", "", "Hello", "World", "", "" }
s.IndexOf("World")          // 8
string.Join(", ", array)    // "a, b, c"
```

## Abstract Class and Interface
```csharp
// Abstract -- partial implementation, single inheritance
public abstract class Enemy
{
    public abstract void Attack();             // Must override
    public void TakeDamage(int d) { }          // Shared code
}

// Interface -- contract only, multiple implementation
public interface IDamageable
{
    int Health { get; set; }
    void TakeDamage(int amount);
}

public class Crate : IDamageable { ... }       // Implements interface
```

## Custom Resource
```csharp
[GlobalClass]
public partial class WeaponData : Resource
{
    [Export] public string Name { get; set; }
    [Export] public int Damage { get; set; }
    [Export] public float AttackSpeed { get; set; }
}

// Load from file
var sword = GD.Load<WeaponData>("res://data/fire_sword.tres");
```

## Parallax Background
```csharp
// ParallaxBackground > ParallaxLayer > Visual
// MotionScale < 1.0 = farther away (moves slower)
var layer = new ParallaxLayer();
layer.MotionScale = new Vector2(0.3f, 0.3f);  // 30% camera speed
layer.MotionMirroring = new Vector2(1920, 0);  // Tile horizontally
```

## Scene Transition (Fade)
```csharp
public async void TransitionTo(string scenePath)
{
    var tween = CreateTween();
    tween.TweenProperty(_fadeRect, "color:a", 1.0f, 0.3f);
    await ToSignal(tween, Tween.SignalName.Finished);
    GetTree().ChangeSceneToFile(scenePath);
    var tween2 = CreateTween();
    tween2.TweenProperty(_fadeRect, "color:a", 0.0f, 0.3f);
}
```

## 2D Lighting
```csharp
// CanvasModulate -- darken entire scene
// PointLight2D -- illuminate an area
var light = new PointLight2D();
light.Texture = GD.Load<Texture2D>("res://icon.svg");
light.TextureScale = 3.0f;
light.Color = new Color(1.0f, 0.8f, 0.4f);   // Warm orange
light.Energy = 1.0f;
light.ShadowEnabled = true;
// LightOccluder2D on walls for shadows
```

## RayCast2D
```csharp
var ray = GetNode<RayCast2D>("SightRay");
ray.TargetPosition = direction * 300;          // 300px range
ray.ForceRaycastUpdate();
if (ray.IsColliding())
{
    var collider = ray.GetCollider();
    if (collider is Node2D target)
        GD.Print($"Hit: {target.Name}");
}
```
