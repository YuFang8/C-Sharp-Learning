using Godot;

/// <summary>
/// Interface that all states must implement.
/// Each state handles its own logic for entering, exiting,
/// frame updates, and physics updates.
/// </summary>
public interface IState
{
    /// <summary>
    /// Called when the state machine transitions INTO this state.
    /// Use this to initialize animations, reset timers, etc.
    /// </summary>
    void Enter();

    /// <summary>
    /// Called when the state machine transitions OUT of this state.
    /// Use this to clean up anything started in Enter().
    /// </summary>
    void Exit();

    /// <summary>
    /// Called every frame (like _Process). Handle input and non-physics logic here.
    /// </summary>
    void Update(double delta);

    /// <summary>
    /// Called every physics frame (like _PhysicsProcess). Handle movement here.
    /// </summary>
    void PhysicsUpdate(double delta);
}
