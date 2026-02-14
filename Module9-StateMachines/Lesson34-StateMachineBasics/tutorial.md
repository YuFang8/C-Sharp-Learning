# Lesson 34: State Machine Basics

## Learning Objectives
- Understand why state machines solve the "spaghetti code" problem in game character logic
- Design an IState interface with Enter, Exit, Update, and PhysicsUpdate methods
- Build a generic StateMachine class that manages state transitions
- Learn key C# concepts: interfaces, Dictionary, null-conditional operator, TryGetValue
- Wire a StateMachine into a Godot Node for automatic process calls

## Content

### The Problem: Spaghetti Code

As game characters become more complex, naive implementations using `if/else` chains quickly become unmanageable. Consider a player that can idle, run, jump, attack, and dash:

```csharp
// BAD: This gets worse with every new action
public override void _PhysicsProcess(double delta)
{
    if (_isAttacking)
    {
        // attack logic...
        if (_attackTimer <= 0)
        {
            _isAttacking = false;
        }
    }
    else if (_isJumping)
    {
        // jump logic...
        if (_jumpTimer <= 0)
        {
            _isJumping = false;
        }
    }
    else if (_isDashing)
    {
        // dash logic...
    }
    else
    {
        // movement logic...
        if (Input.IsActionJustPressed("attack"))
        {
            _isAttacking = true;
            // but wait, can we attack while jumping?
            // what about attacking while dashing?
        }
    }
}
```

Problems with this approach:
1. **Adding new behaviors** requires touching every existing `if/else` block.
2. **Invalid combinations** are hard to prevent (attacking while dead?).
3. **Transition rules** are scattered across the entire method.
4. **Testing individual behaviors** is nearly impossible.

### The Solution: State Machines

A state machine organizes behavior into **discrete states**. At any given moment, the character is in exactly one state. Each state defines:
- **Enter()** -- what happens when you enter this state
- **Exit()** -- what happens when you leave this state
- **Update()** -- frame-by-frame logic (input checks, timers)
- **PhysicsUpdate()** -- physics-frame logic (movement)

Each state also determines **which states it can transition to** and under what conditions.

```
[Idle] --movement input--> [Run]
[Idle] --jump pressed--> [Jump]
[Idle] --attack pressed--> [Attack]
[Run] --no input--> [Idle]
[Run] --jump pressed--> [Jump]
[Jump] --timer expires--> [Idle] or [Run]
[Attack] --timer expires--> [Idle] or [Run]
```

Benefits:
- **Each state is a self-contained class** -- easy to read, test, and modify.
- **Adding a new state** does not require changing existing states.
- **Invalid transitions** are impossible by design.
- **Debugging** is easy -- just print the current state name.

### IState Interface

The `IState` interface defines the contract that every state must follow.

Create `res://scripts/IState.cs`:

```csharp
using Godot;

/// <summary>
/// Interface that all states must implement.
/// </summary>
public interface IState
{
    /// <summary>
    /// Called when the state machine transitions INTO this state.
    /// </summary>
    void Enter();

    /// <summary>
    /// Called when the state machine transitions OUT of this state.
    /// </summary>
    void Exit();

    /// <summary>
    /// Called every frame (like _Process). Handle input and non-physics logic.
    /// </summary>
    void Update(double delta);

    /// <summary>
    /// Called every physics frame (like _PhysicsProcess). Handle movement.
    /// </summary>
    void PhysicsUpdate(double delta);
}
```

#### Key Concepts

**Why an interface instead of an abstract class?**
An interface defines a pure contract. Any class can implement `IState` without inheriting from a specific base class. This is important because our state classes are plain C# classes, not Godot nodes. They do not need to extend `Node` or any Godot type.

**Why separate Update and PhysicsUpdate?**
In Godot, `_Process()` runs every frame and is used for input handling, timers, and UI. `_PhysicsProcess()` runs at a fixed rate and is used for movement and physics. Separating them in the interface ensures each state can handle both properly.

### StateMachine Class

The `StateMachine` is a Godot `Node` that manages the current state and handles transitions.

Create `res://scripts/StateMachine.cs`:

```csharp
using Godot;
using System.Collections.Generic;

/// <summary>
/// Generic state machine that manages state transitions.
/// Add as a child node of any entity that needs state-based behavior.
/// </summary>
public partial class StateMachine : Node
{
    private readonly Dictionary<string, IState> _states = new();
    private IState _currentState;

    /// <summary>
    /// Name of the currently active state (for debugging).
    /// </summary>
    public string CurrentStateName { get; private set; } = "None";

    /// <summary>
    /// Register a state with a name.
    /// </summary>
    public void AddState(string name, IState state)
    {
        _states[name] = state;
    }

    /// <summary>
    /// Set the initial state. Call once after adding all states.
    /// </summary>
    public void SetInitialState(string name)
    {
        if (_states.TryGetValue(name, out IState state))
        {
            _currentState = state;
            CurrentStateName = name;
            _currentState.Enter();
            GD.Print($"[StateMachine] Initial state: {name}");
        }
        else
        {
            GD.PrintErr($"[StateMachine] State '{name}' not found!");
        }
    }

    /// <summary>
    /// Transition to a new state. Calls Exit() on old, Enter() on new.
    /// </summary>
    public void TransitionTo(string name)
    {
        if (!_states.TryGetValue(name, out IState newState))
        {
            GD.PrintErr($"[StateMachine] State '{name}' not found!");
            return;
        }

        if (_currentState == newState)
            return;

        _currentState?.Exit();
        _currentState = newState;
        CurrentStateName = name;
        _currentState.Enter();
        GD.Print($"[StateMachine] Transitioned to: {name}");
    }

    public override void _Process(double delta)
    {
        _currentState?.Update(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        _currentState?.PhysicsUpdate(delta);
    }
}
```

#### Key Concepts

**`Dictionary<string, IState>`**
States are stored by name. This allows transitions using simple string identifiers like `"Idle"`, `"Run"`, `"Attack"`. The dictionary provides O(1) lookup by name.

**`TryGetValue` instead of direct indexing**
Using `_states[name]` would throw a `KeyNotFoundException` if the state name is wrong. `TryGetValue` returns `false` instead, allowing us to print a helpful error message.

**Why is StateMachine a Node?**
It extends `Node` so it can be added to the scene tree as a child of the character. This gives it access to `_Process()` and `_PhysicsProcess()` automatically. Godot calls these methods on all nodes in the tree every frame.

**`_currentState?.Update(delta)`**
The `?.` (null-conditional operator) prevents a crash if `_currentState` is null (before `SetInitialState` is called).

**Preventing self-transitions**
```csharp
if (_currentState == newState)
    return;
```
If a state tries to transition to itself, we skip it. This prevents Enter/Exit from being called unnecessarily.

## Summary
- State machines solve the spaghetti code problem by organizing behavior into discrete, self-contained state classes.
- The IState interface defines four methods: Enter, Exit, Update, and PhysicsUpdate.
- The StateMachine class stores states in a Dictionary and manages transitions.
- TryGetValue provides safe dictionary access with error reporting.
- The null-conditional operator (`?.`) safely delegates calls to the current state.
- Adding the StateMachine as a child Node lets Godot automatically call _Process and _PhysicsProcess.

## Next Steps
In the next lesson, you will implement four concrete player states (Idle, Run, Jump, Attack), wire them into a CharacterBody2D, and see the state machine in action with visual debugging.
