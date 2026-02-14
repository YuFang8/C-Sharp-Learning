using Godot;

/// <summary>
/// A simple collectible item that the player can pick up by touching.
/// Bobs up and down slightly for visual feedback.
/// </summary>
public partial class Collectible : Area2D
{
    private float _bobTimer = 0.0f;
    private float _bobSpeed = 3.0f;
    private float _bobAmount = 3.0f;
    private Vector2 _startPosition;

    public override void _Ready()
    {
        _startPosition = Position;
        BodyEntered += OnBodyEntered;

        // Randomize the starting bob phase so they do not all move in sync
        var rng = new RandomNumberGenerator();
        rng.Randomize();
        _bobTimer = rng.RandfRange(0, Mathf.Tau);
    }

    public override void _Process(double delta)
    {
        _bobTimer += (float)delta * _bobSpeed;
        Position = _startPosition + new Vector2(
            0, Mathf.Sin(_bobTimer) * _bobAmount
        );
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("Player"))
        {
            GD.Print("Item collected!");
            QueueFree();
        }
    }
}
