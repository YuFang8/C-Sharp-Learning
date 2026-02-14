using Godot;
using System;

/// <summary>
/// Command that records a shoot action.
/// Shoot actions are recorded for replay but cannot be meaningfully undone.
/// </summary>
public class ShootCommand : ICommand
{
    private readonly Action<Vector2, Vector2> _shootAction;
    private readonly Vector2 _position;
    private readonly Vector2 _direction;

    public string Description => "Shoot";

    public ShootCommand(Action<Vector2, Vector2> shootAction, Vector2 position, Vector2 direction)
    {
        _shootAction = shootAction;
        _position = position;
        _direction = direction;
    }

    public void Execute()
    {
        _shootAction(_position, _direction);
    }

    public void Undo()
    {
        // Shooting cannot be reversed in real-time.
        GD.Print("(Shoot action -- cannot undo projectile)");
    }
}
