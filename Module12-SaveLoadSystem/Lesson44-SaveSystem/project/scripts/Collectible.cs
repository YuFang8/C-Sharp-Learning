using Godot;

public partial class Collectible : Area2D
{
    [Export] public string ItemId = "";
    [Export] public int PointValue = 50;

    [Signal]
    public delegate void CollectedEventHandler(string itemId, int points);

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("Player"))
        {
            EmitSignal(SignalName.Collected, ItemId, PointValue);
            QueueFree();
        }
    }
}
