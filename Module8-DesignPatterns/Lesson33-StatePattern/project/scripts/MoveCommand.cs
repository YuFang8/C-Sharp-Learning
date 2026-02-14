using Godot;

/// <summary>
/// Command that records a player movement.
/// Undo teleports the player back to the previous position.
/// </summary>
public class MoveCommand : ICommand
{
    private readonly CharacterBody2D _body;
    private readonly Vector2 _previousPosition;
    private readonly Vector2 _newPosition;

    public string Description => $"Move to ({_newPosition.X:F0}, {_newPosition.Y:F0})";

    public MoveCommand(CharacterBody2D body, Vector2 previousPosition, Vector2 newPosition)
    {
        _body = body;
        _previousPosition = previousPosition;
        _newPosition = newPosition;
    }

    public void Execute()
    {
        _body.GlobalPosition = _newPosition;
    }

    public void Undo()
    {
        _body.GlobalPosition = _previousPosition;
    }
}
