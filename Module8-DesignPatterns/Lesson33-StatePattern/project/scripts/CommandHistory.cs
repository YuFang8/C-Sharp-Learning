using Godot;
using System.Collections.Generic;

/// <summary>
/// Stores a history of executed commands and supports undo.
/// </summary>
public class CommandHistory
{
    private readonly Stack<ICommand> _undoStack = new();
    private readonly int _maxHistory;

    public int Count => _undoStack.Count;

    public CommandHistory(int maxHistory = 50)
    {
        _maxHistory = maxHistory;
    }

    /// <summary>
    /// Executes a command and pushes it onto the undo stack.
    /// </summary>
    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        _undoStack.Push(command);
    }

    /// <summary>
    /// Records a command without executing it (for commands already performed).
    /// </summary>
    public void RecordCommand(ICommand command)
    {
        _undoStack.Push(command);
    }

    /// <summary>
    /// Undoes the most recent command and returns it.
    /// Returns null if there is nothing to undo.
    /// </summary>
    public ICommand UndoLastCommand()
    {
        if (_undoStack.Count == 0)
        {
            GD.Print("Nothing to undo.");
            return null;
        }

        ICommand command = _undoStack.Pop();
        command.Undo();
        GD.Print($"Undone: {command.Description} ({_undoStack.Count} remaining)");
        return command;
    }

    public void Clear()
    {
        _undoStack.Clear();
    }
}
