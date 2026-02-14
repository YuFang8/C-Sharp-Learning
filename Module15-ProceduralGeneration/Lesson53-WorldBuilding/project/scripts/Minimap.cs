using Godot;

/// <summary>
/// Minimap that shows the entire dungeon layout in a small viewport
/// in the corner of the screen.
/// </summary>
public partial class Minimap : SubViewportContainer
{
    private SubViewport _viewport;
    private Camera2D _camera;
    private ColorRect _playerMarker;

    public override void _Ready()
    {
        _viewport = GetNode<SubViewport>("SubViewport");
        _camera = GetNode<Camera2D>("SubViewport/MinimapCamera");
        _playerMarker = GetNode<ColorRect>("SubViewport/PlayerMarker");
    }

    /// <summary>
    /// Sets the minimap camera to show the entire dungeon.
    /// </summary>
    public void SetDungeonBounds(int pixelWidth, int pixelHeight)
    {
        if (_camera == null)
            return;

        // Center camera on dungeon
        _camera.Position = new Vector2(pixelWidth / 2.0f, pixelHeight / 2.0f);

        // Calculate zoom to fit dungeon in viewport
        float zoomX = (float)_viewport.Size.X / pixelWidth;
        float zoomY = (float)_viewport.Size.Y / pixelHeight;
        float zoom = Mathf.Min(zoomX, zoomY) * 0.95f; // Slight margin

        _camera.Zoom = new Vector2(zoom, zoom);
    }

    /// <summary>
    /// Updates the player marker position on the minimap.
    /// </summary>
    public void UpdatePlayerPosition(Vector2 worldPosition)
    {
        if (_playerMarker != null)
        {
            _playerMarker.Position = worldPosition - new Vector2(3, 3);
        }
    }
}
