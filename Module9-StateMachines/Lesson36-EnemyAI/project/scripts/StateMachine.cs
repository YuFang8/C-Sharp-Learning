using Godot;
using System.Collections.Generic;

/// <summary>
/// Generic state machine that manages state transitions.
/// Attach this as a child node of any entity that needs state-based behavior.
/// </summary>
public partial class StateMachine : Node
{
    /// <summary>
    /// Dictionary mapping state names to state instances.
    /// </summary>
    private readonly Dictionary<string, IState> _states = new();

    /// <summary>
    /// The currently active state.
    /// </summary>
    private IState _currentState;

    /// <summary>
    /// Name of the currently active state (for debugging).
    /// </summary>
    public string CurrentStateName { get; private set; } = "None";

    /// <summary>
    /// Register a state with a name. Call this during _Ready() to add all states.
    /// </summary>
    public void AddState(string name, IState state)
    {
        _states[name] = state;
    }

    /// <summary>
    /// Set the initial state. Call this once after adding all states.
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
    /// Transition to a new state by name. Calls Exit() on the old state
    /// and Enter() on the new state.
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
