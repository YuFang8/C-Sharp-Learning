using Godot;

/// <summary>
/// Main game manager for the pathfinding demo.
/// Sets up the navigation region and manages the debug label.
/// </summary>
public partial class GameManager : Node2D
{
    public override void _Ready()
    {
        // Connect the debug label to the debug draw node
        var debugDraw = GetNode<DebugDraw>("DebugDraw");
        var debugLabel = GetNode<Label>("UI/DebugLabel");

        if (debugDraw != null && debugLabel != null)
        {
            debugDraw.SetDebugLabel(debugLabel);
        }

        GD.Print("Pathfinding Demo loaded. Use WASD to move. Press F1 to toggle debug view.");
    }
}
