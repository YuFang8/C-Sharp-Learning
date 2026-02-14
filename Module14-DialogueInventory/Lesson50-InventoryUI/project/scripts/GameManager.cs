using Godot;

/// <summary>
/// Main game manager. Sets up the scene and displays instructions.
/// </summary>
public partial class GameManager : Node2D
{
    public override void _Ready()
    {
        GD.Print("Dialogue and Inventory Demo loaded.");
        GD.Print("WASD: Move | E: Interact with NPCs | I: Toggle Inventory");
    }
}
