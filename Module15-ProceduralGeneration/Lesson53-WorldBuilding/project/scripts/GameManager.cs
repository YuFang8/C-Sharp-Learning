using Godot;

/// <summary>
/// Main game manager for the procedural dungeon demo.
/// Handles dungeon generation, player spawning, and regeneration.
/// </summary>
public partial class GameManager : Node2D
{
    private DungeonGenerator _dungeonGen;
    private Player _player;
    private Minimap _minimap;
    private Label _infoLabel;
    private Label _seedLabel;

    public override void _Ready()
    {
        _dungeonGen = GetNode<DungeonGenerator>("DungeonGenerator");
        _player = GetNode<Player>("Player");
        _minimap = GetNode<Minimap>("UI/Minimap");
        _infoLabel = GetNode<Label>("UI/InfoLabel");
        _seedLabel = GetNode<Label>("UI/SeedLabel");

        _dungeonGen.DungeonGenerated += OnDungeonGenerated;

        GenerateDungeon();
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("regenerate"))
        {
            GenerateDungeon();
        }

        // Update minimap player position
        if (_minimap != null && _player != null)
        {
            _minimap.UpdatePlayerPosition(_player.GlobalPosition);
        }
    }

    private void GenerateDungeon()
    {
        Vector2 spawnPos = _dungeonGen.GenerateNewDungeon();

        // Move player to spawn position
        _player.Position = spawnPos;

        // Set camera limits
        _player.SetCameraLimits(
            _dungeonGen.GetPixelWidth(),
            _dungeonGen.GetPixelHeight()
        );

        // Update minimap
        if (_minimap != null)
        {
            _minimap.SetDungeonBounds(
                _dungeonGen.GetPixelWidth(),
                _dungeonGen.GetPixelHeight()
            );
        }
    }

    private void OnDungeonGenerated(int roomCount, int enemyCount,
                                     int itemCount, ulong seed)
    {
        if (_infoLabel != null)
        {
            _infoLabel.Text = $"Rooms: {roomCount} | Enemies: {enemyCount} " +
                              $"| Items: {itemCount}";
        }

        if (_seedLabel != null)
        {
            _seedLabel.Text = $"Seed: {seed}";
        }

        GD.Print($"Dungeon generated - Seed: {seed}, Rooms: {roomCount}, " +
                 $"Enemies: {enemyCount}, Items: {itemCount}");
    }
}
