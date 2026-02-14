# Lesson 13: Godot Interface & Core Concepts

## Overview

Before writing any code, you need to understand how the Godot editor is organized
and the fundamental concepts that make Godot work. This lesson covers the editor
layout, the Node/Scene/Script/Signal architecture, common 2D nodes, and how to
set up input actions.

---

## 13.1 Editor Layout

When you open a project in Godot, you see several panels arranged around a central
viewport:

```
+--------------------+-----------------------+------------------+
|                    |                       |                  |
|   Scene Panel      |    2D / 3D Viewport   |    Inspector     |
|                    |                       |                  |
|   Shows the node   |   Visual preview of   |   Shows all the |
|   tree for the     |   your current scene  |   properties of  |
|   current scene    |                       |   the selected   |
|                    |                       |   node           |
+--------------------+-----------------------+------------------+
|                                                               |
|   FileSystem Panel              |    Output / Debugger        |
|                                 |                             |
|   Shows all files in your       |    Console output,          |
|   project (res://)              |    errors, debugger         |
+---------------------------------------------------------------|
```

### Panel Descriptions

| Panel | Purpose | Key Actions |
|-------|---------|-------------|
| **Scene** (top-left) | Shows the node hierarchy of your current scene | Add/remove/reorder nodes, rename, drag to reparent |
| **Viewport** (center) | Visual editor for 2D or 3D scenes | Select, move, rotate, scale nodes visually |
| **Inspector** (right) | Properties of the currently selected node | Edit position, color, script variables, signals |
| **FileSystem** (bottom-left) | File browser rooted at `res://` | Drag files into scenes, rename, organize folders |
| **Output** (bottom-center) | Console log, shows `GD.Print()` output | View runtime messages and errors |

### Switching Between 2D, 3D, and Script Views

At the top center of the editor, you will see tabs:

- **2D** -- for editing 2D scenes (you will use this most)
- **3D** -- for editing 3D scenes
- **Script** -- opens the built-in script editor (we use VS Code instead)
- **AssetLib** -- browse community assets and plugins

---

## 13.2 Core Concepts

Godot is built around four fundamental concepts. Understanding these is essential
before you write any code.

### Nodes

A **Node** is the smallest building block in Godot. Everything in your game is a node:
characters, platforms, cameras, UI elements, sounds, and more.

Each node type has a specific purpose:
- `Sprite2D` displays an image
- `CollisionShape2D` defines a collision boundary
- `AudioStreamPlayer` plays sound
- `Label` displays text

Nodes have **properties** (like position, rotation, color) that you can edit in the
Inspector or modify through code.

### Scenes

A **Scene** is a reusable collection of nodes arranged in a tree hierarchy. Scenes are
saved as `.tscn` files.

Think of a scene as a **prefab** or **template**. You build a scene once, then
**instance** it as many times as you need. For example:

- `Player.tscn` -- your player character (CharacterBody2D + CollisionShape2D + visual)
- `Enemy.tscn` -- an enemy (can be instanced 50 times in a level)
- `Bullet.tscn` -- a projectile (instanced dynamically from code)
- `Main.tscn` -- your main level (instances Player, Enemy, etc.)

Scenes can be nested: a Main scene can contain instances of Player, Enemy, and
Platform scenes. This is called **composition**, and it is Godot's primary design
pattern.

### Scripts

A **Script** is code attached to a node that controls its behavior. In our case, we
use C# scripts (`.cs` files).

Each script extends a node type:

```csharp
public partial class Player : CharacterBody2D   // extends CharacterBody2D
{
    public override void _Ready() { }           // called when node enters scene
    public override void _Process(double delta) { }  // called every frame
}
```

Key lifecycle methods:
| Method | When It Runs | Use For |
|--------|-------------|---------|
| `_Ready()` | Once, when node enters the scene tree | Initialization, getting references |
| `_Process(double delta)` | Every frame (variable rate) | Visual updates, input checks |
| `_PhysicsProcess(double delta)` | At fixed intervals (default 60/sec) | Physics, movement |
| `_Input(InputEvent @event)` | When any input event occurs | One-shot input handling |
| `_EnterTree()` | When added to the scene tree | Early setup |
| `_ExitTree()` | When removed from the scene tree | Cleanup |

### Signals

A **Signal** is Godot's event system. Signals allow nodes to communicate without
directly referencing each other, promoting loose coupling.

Think of signals as "broadcasts." A node **emits** a signal, and other nodes
**connect** to it to receive the notification.

```
[Button] --("pressed" signal)--> [GameUI] --> starts the game
[Area2D] --("body_entered")--> [Player] --> collects item
[Player] --("health_changed")--> [HUD] --> updates health bar
```

Signals are covered in depth in Lesson 15.

---

## 13.3 Common 2D Nodes

Here is a reference table of the nodes you will use most frequently in 2D game
development:

### Physics & Movement Nodes

| Node | Purpose | When to Use |
|------|---------|-------------|
| **Node2D** | Base 2D node with transform (position, rotation, scale) | Generic container, simple objects |
| **CharacterBody2D** | Character with built-in collision response | Player characters, NPCs, enemies |
| **RigidBody2D** | Physics-simulated body (gravity, forces, bouncing) | Crates, balls, ragdolls |
| **StaticBody2D** | Immovable collision body | Walls, floors, platforms |
| **Area2D** | Detection zone, does not block movement | Triggers, pickups, damage zones |
| **CollisionShape2D** | Defines the shape of a collision body | Always paired with a physics body |

### Visual Nodes

| Node | Purpose | When to Use |
|------|---------|-------------|
| **Sprite2D** | Displays a single texture/image | Static visuals |
| **AnimatedSprite2D** | Plays frame-by-frame sprite animations | Characters with animation frames |
| **ColorRect** | A solid-color rectangle | Prototyping, backgrounds, simple visuals |
| **Camera2D** | 2D camera that controls what the viewport shows | Following the player, screen bounds |
| **TileMapLayer** | Grid-based tile rendering (one per layer) | Level backgrounds, terrain |

### UI Nodes (Control)

| Node | Purpose | When to Use |
|------|---------|-------------|
| **Label** | Displays text | Score, health text, messages |
| **Button** | Clickable button | Menu buttons, in-game actions |
| **ProgressBar** | Visual bar showing a value in a range | Health bars, loading bars |
| **TextureRect** | Displays an image in UI space | Icons, backgrounds |
| **CanvasLayer** | Separate rendering layer | UI overlay that stays on screen |

### Utility Nodes

| Node | Purpose | When to Use |
|------|---------|-------------|
| **Timer** | Counts down and emits a signal | Cooldowns, delays, spawning intervals |
| **AudioStreamPlayer** | Plays audio globally | Background music, UI sounds |
| **AudioStreamPlayer2D** | Plays audio with 2D positional effect | Footsteps, explosions |
| **AnimationPlayer** | Keyframe animation for any property | Complex animations, UI transitions |

---

## 13.4 Node Hierarchy and the Scene Tree

### Parent-Child Relationships

Nodes are organized in a tree. Every scene has exactly one **root node**, and all
other nodes are children (or deeper descendants) of that root.

```
Main (Node2D)               <- root node
  +-- Player (CharacterBody2D)
  |     +-- ColorRect        <- visual representation
  |     +-- CollisionShape2D <- collision boundary
  +-- Ground (StaticBody2D)
  |     +-- ColorRect
  |     +-- CollisionShape2D
  +-- UI (CanvasLayer)
        +-- ScoreLabel (Label)
```

### Transform Inheritance

When a parent moves, all its children move with it. This is called **transform
inheritance**:

- If you move the Player node, its ColorRect and CollisionShape2D move together
- If you rotate a parent, all children rotate around the parent's origin
- If you scale a parent, children scale too

This is why you group related nodes under a common parent.

### Accessing Nodes in Code

You can get references to other nodes using `GetNode<T>()`:

```csharp
// Get a direct child by name
var colorRect = GetNode<ColorRect>("ColorRect");

// Get a deeper descendant by path
var scoreLabel = GetNode<Label>("UI/ScoreLabel");

// Get the parent node
var parent = GetParent<Node2D>();
```

---

## 13.5 Resource System

### The res:// Path

All project files in Godot are accessed through the `res://` virtual path, which
maps to your project's root folder on disk.

```
res://                  <- project root
  scenes/
    Main.tscn          <- res://scenes/Main.tscn
    Player.tscn        <- res://scenes/Player.tscn
  scripts/
    Player.cs          <- res://scripts/Player.cs
  assets/
    player.png         <- res://assets/player.png
```

### File Types

| Extension | Type | Description |
|-----------|------|-------------|
| `.tscn` | Scene (text) | Human-readable scene file |
| `.scn` | Scene (binary) | Binary scene file (smaller, not human-readable) |
| `.tres` | Resource (text) | Reusable data: materials, shapes, sprite frames |
| `.cs` | Script | C# source code |
| `.godot` | Project | Project settings (one per project) |
| `.csproj` | C# Project | .NET build configuration |
| `.import` | Import Cache | Auto-generated metadata (do not edit) |

### Loading Resources in Code

```csharp
// Load a scene to instance it
var enemyScene = GD.Load<PackedScene>("res://scenes/Enemy.tscn");
var enemy = enemyScene.Instantiate<CharacterBody2D>();
AddChild(enemy);

// Load an audio stream
var sound = GD.Load<AudioStream>("res://audio/jump.wav");
```

---

## 13.6 Setting Up Input Actions

Godot uses an **Input Map** system that lets you define named actions (like "jump",
"move_left") and bind them to keyboard keys, gamepad buttons, or mouse clicks.
This is much better than hardcoding specific keys in your scripts.

### Why Use Input Actions?

Instead of writing:

```csharp
if (Input.IsKeyPressed(Key.Space))  // hardcoded to spacebar
```

You write:

```csharp
if (Input.IsActionJustPressed("jump"))  // works with any bound key
```

This way, players can rebind keys, and you can support both keyboard and gamepad
without changing your code.

### How to Add Custom Input Actions

1. Open **Project > Project Settings**
2. Click the **Input Map** tab at the top
3. In the "Add New Action" text field, type your action name (e.g., `move_left`)
4. Click **Add**
5. Click the **"+"** button next to your new action
6. Press the key you want to bind (e.g., the A key)
7. Click **OK**
8. Repeat to add additional bindings (e.g., Left Arrow for the same action)

### Recommended Input Actions for 2D Games

Set up these actions for the projects in this course:

| Action Name | Primary Key | Secondary Key | Purpose |
|-------------|-------------|---------------|---------|
| `move_left` | A | Left Arrow | Move character left |
| `move_right` | D | Right Arrow | Move character right |
| `move_up` | W | Up Arrow | Move character up |
| `move_down` | S | Down Arrow | Move character down |
| `jump` | Space | -- | Jump |
| `pause` | Escape | -- | Pause the game |

### Default Input Actions

Godot comes with some built-in actions prefixed with `ui_`:

| Action | Default Keys | Purpose |
|--------|-------------|---------|
| `ui_left` | Left Arrow | UI navigation left |
| `ui_right` | Right Arrow | UI navigation right |
| `ui_up` | Up Arrow | UI navigation up |
| `ui_down` | Down Arrow | UI navigation down |
| `ui_accept` | Enter, Space | Confirm/accept |
| `ui_cancel` | Escape | Cancel/back |

You can use these built-in actions for quick prototyping, but creating your own
custom actions (like `move_left`, `jump`) is better practice because it keeps
gameplay input separate from UI navigation input.

### Using Input Actions in Code

```csharp
// Check if an action is currently held down
if (Input.IsActionPressed("move_right"))
{
    // This is true every frame the key is held
}

// Check if an action was just pressed this frame
if (Input.IsActionJustPressed("jump"))
{
    // This is true only on the frame the key goes down
}

// Check if an action was just released this frame
if (Input.IsActionJustReleased("jump"))
{
    // This is true only on the frame the key goes up
}

// Get a value between -1 and 1 from two opposing actions
float horizontal = Input.GetAxis("move_left", "move_right");
// Returns -1 if move_left is pressed, +1 if move_right is pressed, 0 if neither

// Get a Vector2 from four directional actions
Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
// Returns a normalized Vector2 based on which keys are pressed
```

### Input Actions in project.godot

When you add input actions through the editor, they are stored in `project.godot`
like this:

```ini
[input]
move_left={
"deadzone": 0.5,
"events": [Object(InputEventKey,"resource_local_to_scene":false,"resource_name":"","device":-1,"window_id":0,"alt_pressed":false,"shift_pressed":false,"ctrl_pressed":false,"meta_pressed":false,"pressed":false,"keycode":0,"physical_keycode":65,"key_label":0,"unicode":97,"location":0,"echo":false,"script":null)
, Object(InputEventKey,"resource_local_to_scene":false,"resource_name":"","device":-1,"window_id":0,"alt_pressed":false,"shift_pressed":false,"ctrl_pressed":false,"meta_pressed":false,"pressed":false,"keycode":0,"physical_keycode":4194319,"key_label":0,"unicode":0,"location":0,"echo":false,"script":null)
]
}
```

You do not need to write this by hand -- the editor generates it. But knowing it
exists helps when you see it in `project.godot` files.

---

## 13.7 Understanding the Scene Tree at Runtime

At runtime, all your scenes and nodes form a single **Scene Tree**. The root of the
tree is always a `Viewport` node managed by Godot. Your main scene is a child of
this root viewport.

```
Root (Viewport)                 <- managed by engine
  +-- Main (Node2D)             <- your main scene
        +-- Player
        +-- Ground
        +-- UI
```

You can access the scene tree from any node:

```csharp
// Get the scene tree
GetTree();

// Quit the game
GetTree().Quit();

// Pause the game
GetTree().Paused = true;

// Change to a different scene
GetTree().ChangeSceneToFile("res://scenes/GameOver.tscn");

// Get all nodes in a group
var enemies = GetTree().GetNodesInGroup("enemies");
```

---

## Summary

Key takeaways from this lesson:

1. **Nodes** are building blocks. Each has a specific purpose.
2. **Scenes** are reusable templates made of nodes. Scenes can contain other scenes.
3. **Scripts** attach to nodes and control their behavior using lifecycle methods.
4. **Signals** let nodes communicate without tight coupling.
5. The **Input Map** system decouples input handling from specific keys.
6. All resources live under `res://` and can be loaded at runtime.
7. The **Scene Tree** is the runtime hierarchy of all active nodes.

Next up: Lesson 14, where you will write your first C# script and make a player
move on screen.
