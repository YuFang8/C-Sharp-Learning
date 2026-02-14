using Godot;

/// <summary>
/// Camera that smoothly follows the player and clamps to level boundaries.
/// Attach this to a Camera2D node in the scene tree.
/// </summary>
public partial class Camera : Camera2D
{
    [Export] public float SmoothSpeed = 5.0f;

    /// <summary>
    /// The node this camera follows. Typically the player.
    /// </summary>
    private Node2D _target;

    /// <summary>
    /// Level boundaries for clamping.
    /// </summary>
    private float _levelWidth;
    private float _levelHeight;

    public override void _Ready()
    {
        // Enable smooth following
        PositionSmoothingEnabled = true;
        PositionSmoothingSpeed = SmoothSpeed;

        // Find the player in the Player group
        _target = GetTree().GetFirstNodeInGroup("Player") as Node2D;

        // Try to find the LevelGenerator to get level dimensions
        var levelGen = GetTree().Root.FindChild("LevelGenerator", true, false) as LevelGenerator;
        if (levelGen != null)
        {
            _levelWidth = levelGen.GridWidth * levelGen.CellSize;
            _levelHeight = levelGen.GridHeight * levelGen.CellSize;

            // Set camera limits
            LimitLeft = 0;
            LimitTop = 0;
            LimitRight = (int)_levelWidth;
            LimitBottom = (int)_levelHeight;
        }

        if (_target != null)
        {
            GlobalPosition = _target.GlobalPosition;
        }
    }

    public override void _Process(double delta)
    {
        if (_target == null || !IsInstanceValid(_target))
        {
            // Try to re-find the player
            _target = GetTree().GetFirstNodeInGroup("Player") as Node2D;
            return;
        }

        // The PositionSmoothing handles the actual smooth movement.
        // We just need to set our position to the target.
        GlobalPosition = _target.GlobalPosition;
    }
}
