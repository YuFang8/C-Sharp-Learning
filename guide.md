# Godot 4.6 + C# 2D Game Development Complete Teaching Guide

Zero to Indie 2D Game Developer - Full Roadmap

**Last updated:** February 2026
**Godot version:** 4.6 (released January 26, 2026)
**Target framework:** .NET 8 (officially supported by Godot)
**.NET SDK installed:** 10.0 (backward compatible, builds net8.0 targets)

---

## Environment Requirements

| Tool | Version | Install (macOS) |
|------|---------|----------------|
| .NET SDK | 10.0+ (targets net8.0) | `brew install dotnet` |
| Godot | 4.6 .NET version | `brew install --cask godot-mono` |
| VS Code | Latest | https://code.visualstudio.com/ |
| VS Code Extension | C# Dev Kit | Install from VS Code marketplace |

> **Important:** Godot 4.6 officially targets .NET 8. Your `.csproj` should use
> `<TargetFramework>net8.0</TargetFramework>` for maximum stability.
> Having .NET 10 SDK installed is fine -- it can build net8.0 projects.

> **Limitation:** C# web export is NOT supported in Godot 4.6.
> Desktop (Windows/macOS/Linux) and mobile (Android/iOS) exports work.

---

## Table of Contents

- [Phase 1: C# Foundation](#phase-1-c-foundation)
  - [Module 1: C# Basics (Lessons 1-8)](#module-1-c-basics-2-3-weeks)
  - [Module 2: OOP (Lessons 9-11)](#module-2-object-oriented-programming-1-2-weeks)
- [Phase 2: Godot Introduction](#phase-2-godot-introduction)
  - [Module 3: Godot Basics (Lessons 12-15)](#module-3-godot-basics-1-week)
  - [Module 4: 2D Core Techniques (Lessons 16-20)](#module-4-2d-core-techniques-2-weeks)
- [Phase 3: Practice Projects](#phase-3-practice-projects)
  - [Module 5: Dodge Game (Lessons 21-23)](#module-5-project-1---dodge-game-1-week)
  - [Module 6: Platformer (Lessons 24-26)](#module-6-project-2---platformer-2-weeks)
  - [Module 7: Shooter Game (Lessons 27-29)](#module-7-project-3---shooter-game-2-weeks)
- [Phase 4: Patterns and Polish](#phase-4-patterns-and-polish)
  - [Module 8: Design Patterns (Lessons 30-33)](#module-8-design-patterns-1-2-weeks)
  - [Module 9: State Machines (Lessons 34-36)](#module-9-state-machines-1-week)
  - [Module 10: Game Juice (Lessons 37-39)](#module-10-game-juice-1-week)
- [Phase 5: Game Infrastructure](#phase-5-game-infrastructure)
  - [Module 11: TileMap and Level Design (Lessons 40-42)](#module-11-tilemap-and-level-design-1-2-weeks)
  - [Module 12: Save/Load System (Lessons 43-44)](#module-12-saveload-system-1-week)
- [Phase 6: Complex Systems](#phase-6-complex-systems)
  - [Module 13: Pathfinding (Lessons 45-47)](#module-13-pathfinding-1-2-weeks)
  - [Module 14: Dialogue and Inventory (Lessons 48-50)](#module-14-dialogue-and-inventory-2-weeks)
  - [Module 15: Procedural Generation (Lessons 51-53)](#module-15-procedural-generation-1-2-weeks)
- [Phase 7: Ship It](#phase-7-ship-it)
  - [Module 16: Capstone - 2D Roguelike (Lessons 54-58)](#module-16-capstone---2d-roguelike-3-4-weeks)
  - [Module 17: Publishing (Lessons 59-60)](#module-17-publishing-1-week)
  - [Module 18: Multiplayer (Lessons 61-63)](#module-18-multiplayer-bonusoptional-2-3-weeks)

---

## Course Overview

### Phase 1: C# Foundation

| Module | Content | Duration | Goal |
|--------|---------|----------|------|
| Module 1 | C# Basics | 2-3 weeks | Variables, types, control flow, arrays, methods, strings, error handling, enums |
| Module 2 | OOP | 1-2 weeks | Classes, inheritance, polymorphism, abstract classes, interfaces, console RPG |

### Phase 2: Godot Introduction

| Module | Content | Duration | Goal |
|--------|---------|----------|------|
| Module 3 | Godot Basics | 1 week | Editor, scenes/nodes, first project |
| Module 4 | 2D Core Techniques | 2 weeks | Movement, animation, collision, UI, audio, Camera2D, AnimationTree, RayCast2D |

### Phase 3: Practice Projects

| Module | Content | Duration | Goal |
|--------|---------|----------|------|
| Module 5 | Dodge Game | 1 week | First complete game |
| Module 6 | Platformer | 2 weeks | Second game |
| Module 7 | Shooter Game | 2 weeks | Third game (wave-based) |

### Phase 4: Patterns and Polish

| Module | Content | Duration | Goal |
|--------|---------|----------|------|
| Module 8 | Design Patterns | 1-2 weeks | Singleton, Observer, Object Pool, Command, Factory, Component |
| Module 9 | State Machines | 1 week | FSM pattern, IState interface, player/enemy states |
| Module 10 | Game Juice | 1 week | Screen shake, tweens, hit stop, damage numbers, particles |

### Phase 5: Game Infrastructure

| Module | Content | Duration | Goal |
|--------|---------|----------|------|
| Module 11 | TileMap and Level Design | 1-2 weeks | TileMapLayer, procedural caves, Camera2D limits |
| Module 12 | Save/Load System | 1 week | JSON serialization, file I/O, multiple save slots |

### Phase 6: Complex Systems

| Module | Content | Duration | Goal |
|--------|---------|----------|------|
| Module 13 | Pathfinding | 1-2 weeks | A*, NavigationAgent2D, steering behaviors |
| Module 14 | Dialogue and Inventory | 2 weeks | Dialogue trees, inventory grid, equipment |
| Module 15 | Procedural Generation | 1-2 weeks | BSP dungeons, cellular automata, noise |

### Phase 7: Ship It

| Module | Content | Duration | Goal |
|--------|---------|----------|------|
| Module 16 | Capstone - 2D Roguelike | 3-4 weeks | Combines all skills into one project |
| Module 17 | Publishing | 1 week | Export, itch.io, distribution |
| Module 18 | Multiplayer (Bonus/Optional) | 2-3 weeks | Networking, RPCs, sync |

**Core Duration (Modules 1-17): ~26-34 weeks (~6-8 months)**
**With Bonus Module 18: ~28-37 weeks (~7-9 months)**

> **Note:** Module 18 (Multiplayer) is independent of the main curriculum and can be
> skipped or completed at any time after Module 7. It is not required for the capstone.

---

## Phase 1: C# Foundation

---

## Module 1: C# Basics (2-3 weeks)

### Lesson 1: Environment Setup & Hello World

**Code:** `Module1-CSharp-Basics/Lesson01-HelloWorld/`

#### 1.1 Software Installation

Components needed: .NET SDK (8.0+), Godot 4.6 .NET version, Visual Studio Code with C# Dev Kit.

Step 1: Install .NET SDK (macOS)
```bash
brew install dotnet
# Verify:
dotnet --version
# Add to ~/.zshrc if needed:
# export DOTNET_ROOT="/opt/homebrew/opt/dotnet/libexec"
```

Step 2: Install Godot 4.6 .NET (macOS)
```bash
brew install --cask godot-mono
```
Or download from https://godotengine.org/ -- choose the **.NET** version.

Step 3: Install Visual Studio Code
1. Visit https://code.visualstudio.com/
2. Download and install
3. Install **C# Dev Kit** extension (it auto-installs the base C# extension)

#### 1.2 First Program

Create a folder, open VS Code, create `Program.cs`.

Run method:
```bash
dotnet new console -n MyFirstApp
cd MyFirstApp
dotnet run
```

---

### Lesson 2: Variables & Data Types

**Code:** `Module1-CSharp-Basics/Lesson02-Variables/`

Four most common data types:
- `int` - integers (health, coins, score)
- `float` - decimals (speed, coordinates, percentages) - note the `f` suffix
- `string` - text (names, dialogue) - use double quotes
- `bool` - true/false (is alive, has key)

Key concepts: variable naming rules, string interpolation with `$""`, modifying variables. Also covers constants (`const`), string methods (`.ToUpper()`, `.Contains()`, `.Substring()`, etc.), and verbatim strings (`@""`).

---

### Lesson 3: Operators

**Code:** `Module1-CSharp-Basics/Lesson03-Operators/`

Arithmetic: `+`, `-`, `*`, `/`, `%`
Shorthand: `+=`, `-=`, `*=`, `/=`, `++`, `--`
Game applications: damage calculation, critical hits, experience/leveling.
Math class: `Math.Max`, `Math.Min`, `Math.Abs`, `Math.Clamp`, `Math.Pow`, `Math.Sqrt` for common game math operations.

---

### Lesson 4: User Input

**Code:** `Module1-CSharp-Basics/Lesson04-UserInput/`

- `Console.ReadLine()` for text input
- `int.Parse()` or `Convert.ToInt32()` for numeric input
- `TryParse` pattern for safe input validation (avoids crashes on bad input)
- Practical example: character creation system

---

### Lesson 5: Conditional Statements (if/else)

**Code:** `Module1-CSharp-Basics/Lesson05-Conditions/`

- Basic if, if-else, if-else if-else
- Comparison operators: `==`, `!=`, `>`, `<`, `>=`, `<=`
- Logical operators: `&&` (and), `||` (or), `!` (not)
- `enum` for named constants (e.g., weapon types, game states)
- Ternary operator (`condition ? valueIfTrue : valueIfFalse`)
- Game example: battle judgment with critical hits

---

### Lesson 6: Loops

**Code:** `Module1-CSharp-Basics/Lesson06-Loops/`

- `for` loop: enemy generation, countdown, gacha pulls
- `while` loop: run until condition fails
- `break` and `continue`
- Game example: number guessing game

---

### Lesson 7: Arrays & Lists

**Code:** `Module1-CSharp-Basics/Lesson07-ArraysAndLists/`

- Array basics: fixed-size collections
- `for` and `foreach` traversal
- `List<T>`: dynamic lists (essential for game dev)
- `Dictionary<TKey, TValue>`: key-value pairs (e.g., item lookups, stat mappings)
- Game example: inventory management system

---

### Lesson 8: Methods (Functions)

**Code:** `Module1-CSharp-Basics/Lesson08-Methods/`

- Basic methods, parameters, return values
- Optional parameters with default values
- `try-catch` error handling for robust code
- Game utility methods: health bar display, random damage, drop judgment

---

## Module 2: Object-Oriented Programming (1-2 weeks)

### Lesson 9: Classes & Objects

**Code:** `Module2-OOP/Lesson09-ClassesAndObjects/`

- Class = blueprint, Object = instance built from blueprint
- Fields, properties, methods
- Constructors
- Property getters/setters with validation
- `static` keyword: static fields and static methods (e.g., shared counters, utility functions)

---

### Lesson 10: Inheritance

**Code:** `Module2-OOP/Lesson10-Inheritance/`

- Base class (parent) and derived classes (children)
- `virtual` and `override` methods
- `abstract` classes and `abstract` methods
- Interfaces for defining shared contracts across unrelated types
- Character -> Warrior, Mage class hierarchy
- Special abilities per class

---

### Lesson 11: Comprehensive Exercise - Console RPG

**Code:** `Module2-OOP/Lesson11-ConsoleRPG/`

Complete console RPG integrating all learned concepts:
- Character, Player, Enemy classes with inheritance
- Exploration, battle, shop, rest systems
- Experience, leveling, inventory
- Health bar visualization

---

## Phase 2: Godot Introduction

---

## Module 3: Godot Basics (1 week)

### Lesson 12: Installation & Configuration

**Code:** `Module3-GodotBasics/Lesson12-Setup/`

1. Download Godot 4.6 .NET version (`brew install --cask godot-mono`)
2. Configure external editor (VS Code)
3. Create first project with Compatibility renderer (recommended for 2D)
4. Verify `.csproj` targets `net8.0`

---

### Lesson 13: Godot Interface & Concepts

**Code:** `Module3-GodotBasics/Lesson13-Interface/`

Core concepts: Node, Scene, Script, Signal
Common 2D nodes: Node2D, Sprite2D, AnimatedSprite2D, CharacterBody2D, RigidBody2D, Area2D, CollisionShape2D, Camera2D, TileMapLayer (replaces old TileMap in 4.4+), Label, Button

---

### Lesson 14: First Godot C# Script

**Code:** `Module3-GodotBasics/Lesson14-FirstScript/`

- Script structure: `_Ready()`, `_Process()`, `_PhysicsProcess()`
- `[Export]` variables
- Basic movement with arrow keys

---

### Lesson 15: Signals & Collision

**Code:** `Module3-GodotBasics/Lesson15-SignalsAndCollision/`

- Custom signals with `[Signal]` attribute
- Connecting signals via editor and code
- Collision detection with Area2D

---

## Module 4: 2D Core Techniques (2 weeks)

### Lesson 16: CharacterBody2D Movement

**Code:** `Module4-2DCoreTechniques/Lesson16-Movement/`

- Platform movement with gravity and jumping
- Eight-direction top-down movement

---

### Lesson 17: Animation System

**Code:** `Module4-2DCoreTechniques/Lesson17-Animation/`

- AnimatedSprite2D setup
- Code-controlled animation switching (idle, run, jump)
- Sprite flipping based on direction
- AnimationTree and state machine-based animation for complex blend trees and transitions

---

### Lesson 18: Enemy AI

**Code:** `Module4-2DCoreTechniques/Lesson18-EnemyAI/`

- Patrol AI: back-and-forth movement
- Chase AI: detect and follow player
- RayCast2D for line-of-sight detection (enemies only chase what they can see)

---

### Lesson 19: UI System

**Code:** `Module4-2DCoreTechniques/Lesson19-UI/`

- Health bar, score display
- Pause menu with resume/quit

---

### Lesson 20: Sound Effects & Music

**Code:** `Module4-2DCoreTechniques/Lesson20-Audio/`

- AudioStreamPlayer2D for sound effects
- Background music manager (autoload singleton)

---

## Phase 3: Practice Projects

---

## Module 5: Project 1 - Dodge Game (1 week)

### Lesson 21: Project Setup & Player Movement

**Code:** `Module5-DodgeGame/Lesson21-DodgeSetup/`

Set up the Dodge Game project from scratch. Create the main scene, configure the game window, and implement four-directional player movement with screen wrapping or clamping.

---

### Lesson 22: Enemy Spawning & Collision

**Code:** `Module5-DodgeGame/Lesson22-DodgeEnemies/`

Implement random enemy spawning from screen edges using timers and Path2D/PathFollow2D. Add collision detection between the player and enemies to trigger game over.

---

### Lesson 23: Score, UI & Polish

**Code:** `Module5-DodgeGame/Lesson23-DodgePolish/`

Add a survival-time score system, HUD display, start screen, and game over screen. Polish with background music, sound effects, and difficulty scaling over time.

---

## Module 6: Project 2 - Platformer (2 weeks)

### Lesson 24: Player & Level Setup

**Code:** `Module6-Platformer/Lesson24-PlatformerSetup/`

Create the platformer project with CharacterBody2D-based player movement, gravity, jumping, and coyote time. Build the first level using TileMapLayer with collision shapes.

---

### Lesson 25: Enemies, Coins & Mechanics

**Code:** `Module6-Platformer/Lesson25-PlatformerMechanics/`

Add patrol enemies that can be defeated by jumping on them. Implement coin collectibles, a kill zone for falling off the map, and checkpoint/respawn functionality.

---

### Lesson 26: Multiple Levels & Polish

**Code:** `Module6-Platformer/Lesson26-PlatformerPolish/`

Build additional levels with increasing difficulty. Add level transitions, a level select screen, animations, sound effects, parallax scrolling backgrounds, and a complete UI flow (main menu, pause, game over).

---

## Module 7: Project 3 - Shooter Game (2 weeks)

### Lesson 27: Player & Shooting Setup

**Code:** `Module7-ShooterGame/Lesson27-ShooterSetup/`

Create the shooter project with top-down or side-scrolling player movement. Implement bullet spawning, projectile pooling, and basic shooting mechanics with cooldown timers.

---

### Lesson 28: Enemies & Combat

**Code:** `Module7-ShooterGame/Lesson28-ShooterCombat/`

Add multiple enemy types with different movement patterns and health pools. Implement hit detection, damage dealing, death animations, and item drops (health, power-ups).

---

### Lesson 29: Waves, Boss & Polish

**Code:** `Module7-ShooterGame/Lesson29-ShooterWaves/`

Build a wave-based spawning system with escalating difficulty. Create a boss enemy with multiple attack phases. Add scoring, a high score leaderboard, screen shake, and particle effects.

---

## Phase 4: Patterns and Polish

---

## Module 8: Design Patterns (1-2 weeks)

### Lesson 30: Singleton Pattern

**Code:** `Module8-DesignPatterns/Lesson30-SingletonPattern/`

Implement the Singleton pattern using Godot's autoload system. Build global managers for audio, game state, and scene transitions that persist across scene changes.

---

### Lesson 31: Observer Pattern

**Code:** `Module8-DesignPatterns/Lesson31-ObserverPattern/`

Use Godot signals and C# events/delegates for event-driven communication. Decouple systems so that UI, audio, and gameplay respond to events without direct references to each other.

---

### Lesson 32: Command Pattern

**Code:** `Module8-DesignPatterns/Lesson32-CommandPattern/`

Abstract player input into command objects. Implement undo/redo functionality, input rebinding, and replay systems by recording and playing back command sequences.

---

### Lesson 33: State Pattern

**Code:** `Module8-DesignPatterns/Lesson33-StatePattern/`

Apply the State pattern to manage complex object behavior. Use an `IState` interface and state manager to cleanly organize entity logic, setting the foundation for Module 9. Also covers Custom Resources for data-driven design using `.tres` files.

---

## Module 9: State Machines (1 week)

### Lesson 34: State Machine Basics

**Code:** `Module9-StateMachines/Lesson34-StateMachineBasics/`

Build a reusable finite state machine (FSM) framework. Define the `IState` interface with `Enter()`, `Exit()`, `Update()`, and `PhysicsUpdate()` methods, plus a state manager that handles transitions.

---

### Lesson 35: Player States

**Code:** `Module9-StateMachines/Lesson35-PlayerStates/`

Apply the FSM framework to a player character. Implement Idle, Run, Jump, Fall, Attack, and Dash states with clean transitions driven by input and physics conditions.

---

### Lesson 36: Enemy AI States

**Code:** `Module9-StateMachines/Lesson36-EnemyAI/`

Build enemy AI using the same FSM framework. Implement Patrol, Chase, Attack, Stunned, and Dead states with transitions driven by detection ranges, health thresholds, and timers.

---

## Module 10: Game Juice (1 week)

### Lesson 37: Screen Shake

**Code:** `Module10-GameJuice/Lesson37-ScreenShake/`

Implement a reusable screen shake system using Camera2D offset manipulation. Configure intensity, duration, and decay curves. Trigger shakes on impacts, explosions, and damage events. Also covers scene transitions (fade in/out between scenes) using CanvasLayer and AnimationPlayer.

---

### Lesson 38: Particles & Visual Effects

**Code:** `Module10-GameJuice/Lesson38-ParticlesAndEffects/`

Use GPUParticles2D to create explosions, dust clouds, trails, and sparks. Add hit stop (freeze frames) on impacts and floating damage numbers that pop up and fade out using Tweens.

---

### Lesson 39: Sound & Polish

**Code:** `Module10-GameJuice/Lesson39-SoundAndPolish/`

Layer sound effects for hits, pickups, and UI interactions. Add tween-based animations for UI elements (scale pops, color flashes). Combine all juice techniques into a cohesive, satisfying game feel. Also covers 2D lighting with CanvasModulate, PointLight2D, and shadow casting for atmosphere.

---

## Phase 5: Game Infrastructure

---

## Module 11: TileMap and Level Design (1-2 weeks)

### Lesson 40: TileMap Basics

**Code:** `Module11-TileMapAndLevelDesign/Lesson40-TileMapBasics/`

Set up TileMapLayer nodes with tile sets, physics layers, and navigation layers. Learn the tile painting workflow in the Godot editor for building game levels by hand.

---

### Lesson 41: Auto-Tiling

**Code:** `Module11-TileMapAndLevelDesign/Lesson41-AutoTiling/`

Configure auto-tile terrain sets so that tiles automatically connect and blend based on their neighbors. Create terrain brushes for ground, walls, and platform edges.

---

### Lesson 42: Level Design

**Code:** `Module11-TileMapAndLevelDesign/Lesson42-LevelDesign/`

Design complete levels using TileMapLayer. Set Camera2D limits to constrain the viewport to level boundaries. Implement scene-based level loading and transitions between areas.

---

## Module 12: Save/Load System (1 week)

### Lesson 43: File I/O & JSON

**Code:** `Module12-SaveLoadSystem/Lesson43-FileSaveLoad/`

Learn file I/O using `Godot.FileAccess` and JSON serialization with `System.Text.Json`. Read and write save data to the user data directory. Handle serialization of common game types.

---

### Lesson 44: Complete Save System

**Code:** `Module12-SaveLoadSystem/Lesson44-SaveSystem/`

Build a full save/load system with multiple save slots, auto-save, and a save slot selection UI. Persist player stats, inventory, world state, and quest progress across sessions.

---

## Phase 6: Complex Systems

---

## Module 13: Pathfinding (1-2 weeks)

### Lesson 45: Navigation Basics

**Code:** `Module13-Pathfinding/Lesson45-NavigationBasics/`

Set up Godot's built-in NavigationAgent2D and navigation regions. Configure navigation meshes for 2D levels and implement basic point-to-point pathfinding for enemies.

---

### Lesson 46: A* Algorithm

**Code:** `Module13-Pathfinding/Lesson46-AStarAlgorithm/`

Understand and implement the A* pathfinding algorithm on a grid. Build a custom `AStarGrid2D`-based system for tile-based games with walkable and blocked cells.

---

### Lesson 47: Advanced Navigation

**Code:** `Module13-Pathfinding/Lesson47-AdvancedNavigation/`

Implement steering behaviors (seek, flee, wander, arrive, obstacle avoidance) for smooth, natural-looking movement. Combine navigation with state machines for intelligent enemy AI.

---

## Module 14: Dialogue and Inventory (2 weeks)

### Lesson 48: Dialogue System

**Code:** `Module14-DialogueInventory/Lesson48-DialogueSystem/`

Build a dialogue system with branching conversations, player choices, and conditional responses. Store dialogue data in JSON or Resource files for a data-driven design.

---

### Lesson 49: Inventory System

**Code:** `Module14-DialogueInventory/Lesson49-InventorySystem/`

Implement an inventory backend with item definitions, stacking, and slot management. Create item resources with properties like name, description, icon, and stat modifiers.

---

### Lesson 50: Inventory UI

**Code:** `Module14-DialogueInventory/Lesson50-InventoryUI/`

Build a grid-based inventory UI with drag-and-drop functionality. Add an equipment panel where equipping/unequipping items modifies player stats in real time.

---

## Module 15: Procedural Generation (1-2 weeks)

### Lesson 51: Random Generation Basics

**Code:** `Module15-ProceduralGeneration/Lesson51-RandomGenBasics/`

Understand seeded randomness for reproducible worlds. Use `RandomNumberGenerator` in Godot and `System.Random` in C# to create controlled, repeatable procedural content.

---

### Lesson 52: Dungeon Generation

**Code:** `Module15-ProceduralGeneration/Lesson52-DungeonGeneration/`

Implement Binary Space Partitioning (BSP) to generate room-and-corridor dungeon layouts. Connect rooms with hallways and place doors, enemies, and loot procedurally.

---

### Lesson 53: World Building

**Code:** `Module15-ProceduralGeneration/Lesson53-WorldBuilding/`

Use cellular automata for organic cave generation and FastNoiseLite for terrain, biomes, and environmental variation. Combine techniques to build rich, varied procedural worlds.

---

## Phase 7: Ship It

---

## Module 16: Capstone - 2D Roguelike (3-4 weeks)

### Lesson 54: Game Design & Architecture

**Code:** `Module16-Capstone/Lesson54-CapstoneDesign/`

Plan the roguelike game design: define core mechanics, progression systems, and technical architecture. Set up the project structure with autoload singletons, scene organization, and class hierarchies.

---

### Lesson 55: Core Game Loop

**Code:** `Module16-Capstone/Lesson55-CapstoneCoreLoop/`

Implement the core game loop: procedurally generated dungeon levels, player movement and combat (turn-based or real-time), enemy AI using state machines and pathfinding, and permadeath.

---

### Lesson 56: Progression Systems

**Code:** `Module16-Capstone/Lesson56-CapstoneProgression/`

Build inventory, equipment, and loot systems. Add item drops, stat modifiers, and meta-progression that persists between runs using the save/load system from Module 12.

---

### Lesson 57: UI Systems

**Code:** `Module16-Capstone/Lesson57-CapstoneUI/`

Create the complete UI flow: HUD with health/mana/minimap, inventory screen, pause menu, main menu, and game over screen with run statistics and meta-progression display.

---

### Lesson 58: Polish & Completion

**Code:** `Module16-Capstone/Lesson58-CapstonePolish/`

Apply game juice throughout the project: screen shake, particles, tweens, hit stop, and sound design. Balance difficulty, fix bugs, and bring the game to a shippable state.

---

## Module 17: Publishing (1 week)

### Lesson 59: Export Setup

**Code:** `Module17-Publishing/Lesson59-ExportSetup/`

Configure export presets for Windows, macOS, and Linux. Set up custom icons, splash screens, and build settings. Handle platform-specific considerations and test exported builds.

> **Reminder:** C# web export is NOT supported in Godot 4.6.
> Target desktop (Windows/macOS/Linux) and mobile (Android/iOS) only.

---

### Lesson 60: Distribution

**Code:** `Module17-Publishing/Lesson60-Distribution/`

Create an itch.io store page with screenshots, GIFs, and descriptions. Upload builds, configure pricing, and set up butler for automated uploads. Cover versioning and basic marketing.

---

## Module 18: Multiplayer (Bonus/Optional) (2-3 weeks)

> **This module is independent of the main curriculum.** It can be skipped entirely
> or completed at any time after Module 7 (Shooter Game). It is not required for the
> capstone project (Module 16).

### Lesson 61: Networking Basics

**Code:** `Module18-Multiplayer/Lesson61-NetworkingBasics/`

Understand client-server architecture, peer-to-peer vs. dedicated servers, and Godot's high-level multiplayer API. Set up ENet connections, handle join/disconnect events, and build a basic lobby system.

---

### Lesson 62: Multiplayer API

**Code:** `Module18-Multiplayer/Lesson62-MultiplayerAPI/`

Use Godot's `[Rpc]` attribute to call functions across peers. Implement `MultiplayerSynchronizer` for state sync, and learn interpolation and prediction techniques to handle network latency.

---

### Lesson 63: Multiplayer Game

**Code:** `Module18-Multiplayer/Lesson63-MultiplayerGame/`

Build a complete multiplayer game combining all networking concepts. Implement player spawning, synchronized gameplay, a lobby with ready-up, and graceful handling of disconnections and reconnections.

---

## Quick Reference

See `CheatSheet.md` for commonly used Godot C# code patterns.

---

## Learning Checklist

### Phase 1: C# Foundation

#### C# Basics (Module 1)
- [ ] Variables and data types
- [ ] Constants, string methods, Math class
- [ ] Operators
- [ ] User input
- [ ] Conditional statements (if/else/switch)
- [ ] Loops (for/while/foreach)
- [ ] Arrays and Lists
- [ ] Enums and Dictionary
- [ ] Methods
- [ ] Error handling (try-catch)

#### OOP (Module 2)
- [ ] Classes and objects
- [ ] Static keyword
- [ ] Inheritance and polymorphism
- [ ] Abstract classes and interfaces
- [ ] Console RPG project

### Phase 2: Godot Introduction

#### Godot Basics (Module 3)
- [ ] Installation and configuration
- [ ] Understanding nodes and scenes
- [ ] Writing C# scripts
- [ ] Handling input
- [ ] Using signals
- [ ] Collision detection

#### 2D Core Techniques (Module 4)
- [ ] CharacterBody2D movement
- [ ] Animation system
- [ ] AnimationTree
- [ ] Enemy AI
- [ ] RayCast2D line of sight
- [ ] UI system
- [ ] Sound effects and music

### Phase 3: Practice Projects

#### Projects Completed (Modules 5-7)
- [ ] Dodge obstacle game
- [ ] Platformer game
- [ ] Parallax scrolling
- [ ] Shooter game (wave-based)

### Phase 4: Patterns and Polish

#### Design Patterns (Module 8)
- [ ] Singleton (autoload managers)
- [ ] Observer (signals and events)
- [ ] Object Pool (bullet/enemy reuse)
- [ ] Command (input abstraction)
- [ ] Factory (enemy spawning)
- [ ] Component (composable behaviors)
- [ ] Custom Resources (data-driven design)

#### State Machines (Module 9)
- [ ] IState interface
- [ ] State manager with transitions
- [ ] Player states (idle, run, jump, attack)
- [ ] Enemy states (patrol, chase, attack)

#### Game Juice (Module 10)
- [ ] Screen shake
- [ ] Scene transitions (fade in/out)
- [ ] Tweens
- [ ] Hit stop (freeze frames)
- [ ] Damage numbers
- [ ] Particle effects
- [ ] 2D Lighting

### Phase 5: Game Infrastructure

#### TileMap and Level Design (Module 11)
- [ ] TileMapLayer setup and auto-tiling
- [ ] Procedural cave generation
- [ ] Camera2D limits
- [ ] Scene-based level transitions

#### Save/Load System (Module 12)
- [ ] JSON serialization
- [ ] File I/O with Godot.FileAccess
- [ ] Multiple save slots
- [ ] Saving/loading game state

### Phase 6: Complex Systems

#### Pathfinding (Module 13)
- [ ] A* algorithm
- [ ] NavigationAgent2D
- [ ] Steering behaviors

#### Dialogue and Inventory (Module 14)
- [ ] Dialogue trees with branching
- [ ] Inventory grid with drag-and-drop
- [ ] Equipment system

#### Procedural Generation (Module 15)
- [ ] BSP dungeon generation
- [ ] Cellular automata
- [ ] Noise-based generation (FastNoiseLite)

### Phase 7: Ship It

#### Capstone (Module 16)
- [ ] Procedural dungeon levels
- [ ] Combat system
- [ ] Inventory and loot
- [ ] Enemy AI with state machines
- [ ] Game juice and polish
- [ ] Save/load meta-progression
- [ ] Complete UI flow

#### Publishing (Module 17)
- [ ] Export presets configured
- [ ] itch.io page created
- [ ] Build uploaded and tested

#### Multiplayer - Bonus/Optional (Module 18)
- [ ] Client-server networking
- [ ] RPCs
- [ ] State synchronization
- [ ] Lobby and player management
