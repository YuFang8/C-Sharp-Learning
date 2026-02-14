using Godot;

public partial class Pickup : Area2D
{
    [Signal]
    public delegate void CollectedEventHandler();

    public override void _Ready()
    {
        // When a CharacterBody2D enters this Area2D, fire the signal
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            GD.Print($"Pickup collected: {Name}");
            EmitSignal(SignalName.Collected);
            QueueFree();  // Remove pickup from scene
        }
    }
}
