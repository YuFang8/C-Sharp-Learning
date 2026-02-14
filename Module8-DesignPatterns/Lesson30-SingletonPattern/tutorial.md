# Lesson 30: The Singleton Pattern

## Learning Objectives
- Understand what the Singleton pattern is and when to use it
- Implement Singletons using Godot autoloads
- Build a GameManager and AudioManager as global singletons
- Access singletons via static properties and node paths
- Recognize the trade-offs of global state in game development

## Content

### Why Design Patterns Matter

Design patterns are reusable solutions to common programming problems. In game development, they help you write code that is modular, efficient, and maintainable. This lesson begins a series on the most essential patterns used in professional game development.

| Problem | Pattern | Benefit |
|---------|---------|---------|
| Global access to managers | Singleton | One instance, accessible everywhere |
| Responding to game events | Observer | Loose coupling between systems |
| Frequent create/destroy of objects | Object Pool | Better performance, less garbage collection |
| Undo/replay of actions | Command | Actions as objects that can be stored and reversed |
| Complex behavior switching | State | Clean transitions, no spaghetti if/else |
| Creating varied enemy types | Factory | Centralized creation logic |
| Reusable behaviors across entities | Component | Modular, composable functionality |

### Project Setup

1. Open Godot 4.6, create a new project called **ArenaPatterns** with C# support.
2. Go to **Project > Project Settings > Display > Window**:
   - **Viewport Width**: `1280`
   - **Viewport Height**: `720`
3. Go to **Project > Project Settings > Input Map** and add:
   - `move_left` -- **A** key
   - `move_right` -- **D** key
   - `move_up` -- **W** key
   - `move_down` -- **S** key
   - `shoot` -- **Left Mouse Button** (Mouse1)
   - `undo` -- **Z** key
4. Go to **Project > Project Settings > Layer Names > 2D Physics**:
   - Layer 1: `player`
   - Layer 2: `enemies`
   - Layer 3: `bullets`

### What Is a Singleton?

A Singleton ensures a class has exactly one instance and provides a global access point to it. In Godot, **autoloads** are the natural way to implement singletons.

### When to Use It

- Game managers (score, waves, game state)
- Audio managers
- Save/load systems
- Input managers

### GameManager Singleton

The `GameManager` tracks score, health, wave number, and coordinates the overall game flow.

Create `res://scripts/GameManager.cs`:

```csharp
using Godot;
using System;

public partial class GameManager : Node
{
    // Singleton access (set in _Ready)
    public static GameManager Instance { get; private set; }

    // Game state
    public int Score { get; private set; } = 0;
    public int Wave { get; private set; } = 1;
    public bool IsGameOver { get; private set; } = false;

    // --- Observer Pattern: Events ---
    public event Action<int> ScoreChanged;
    public event Action<int> WaveChanged;
    public event Action GameOverTriggered;

    public override void _Ready()
    {
        Instance = this;
    }

    public void AddScore(int points)
    {
        if (IsGameOver) return;

        Score += points;
        ScoreChanged?.Invoke(Score);
        GD.Print($"Score: {Score} (+{points})");
    }

    public void AdvanceWave()
    {
        Wave++;
        WaveChanged?.Invoke(Wave);
        GD.Print($"Wave {Wave} started!");
    }

    public void TriggerGameOver()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        GameOverTriggered?.Invoke();
        GD.Print($"Game Over! Final Score: {Score}");
    }

    public void ResetGame()
    {
        Score = 0;
        Wave = 1;
        IsGameOver = false;
        ScoreChanged?.Invoke(Score);
        WaveChanged?.Invoke(Wave);
    }
}
```

Register as autoload: **Project > Project Settings > Autoload**, add `res://scripts/GameManager.cs` as `GameManager`.

### AudioManager Singleton

A minimal audio manager that provides centralized sound playback.

Create `res://scripts/AudioManager.cs`:

```csharp
using Godot;

public partial class AudioManager : Node
{
    public static AudioManager Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    public void PlaySound(string description)
    {
        // In a full game, this would play actual audio files.
        // For this demo, we just log the sound.
        GD.Print($"[Audio] {description}");
    }
}
```

Register as autoload: add `res://scripts/AudioManager.cs` as `AudioManager`.

### Accessing Singletons

From anywhere in your code:

```csharp
// Via static property (fast, direct)
GameManager.Instance.AddScore(100);

// Via node path (Godot standard)
var gm = GetNode<GameManager>("/root/GameManager");
gm.AddScore(100);
```

Both approaches work. The static `Instance` property is more convenient but creates a tighter coupling. For this project, we will use both.

### Pattern Summary: Singleton

- **GameManager**: Tracks score, wave, game over state. Accessed via `GameManager.Instance`.
- **AudioManager**: Centralized sound playback.

| Aspect | Detail |
|--------|--------|
| Problem it solves | Global access to managers |
| Implementation | GameManager, AudioManager autoloads |
| Key C# feature | `static` property for Instance |
| Godot integration | Autoload nodes |

## Summary
- The Singleton pattern ensures exactly one instance of a class exists with a global access point.
- In Godot, autoloads are the natural Singleton mechanism.
- Use `public static Instance` properties for convenient access from any script.
- Singletons are ideal for game managers, audio managers, and save systems.
- Overuse of Singletons can lead to tight coupling -- use them judiciously.

## Next Steps
In the next lesson, you will learn the Observer pattern, using C# events and Godot signals to decouple game systems like score tracking, health updates, and UI notifications.
