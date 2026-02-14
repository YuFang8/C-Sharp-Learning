/// <summary>
/// Command pattern interface.
/// Each command knows how to execute itself and how to undo itself.
/// </summary>
public interface ICommand
{
    void Execute();
    void Undo();
    string Description { get; }
}
