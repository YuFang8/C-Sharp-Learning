using Godot;

public partial class Player : Node2D
{
    // Export variable -- editable in Godot's Inspector panel
    [Export]
    public float Speed = 200.0f;

    // Called once when the node enters the scene tree
    public override void _Ready()
    {
        GD.Print("Player Ready!");
    }

    // Called every frame. delta = time since last frame in seconds.
    public override void _Process(double delta)
    {
        // Build a direction vector from input
        Vector2 direction = Vector2.Zero;

        if (Input.IsActionPressed("ui_right"))
            direction.X += 1;
        if (Input.IsActionPressed("ui_left"))
            direction.X -= 1;
        if (Input.IsActionPressed("ui_down"))
            direction.Y += 1;
        if (Input.IsActionPressed("ui_up"))
            direction.Y -= 1;

        // Normalize so diagonal movement is not faster
        if (direction != Vector2.Zero)
            direction = direction.Normalized();

        // Move the player (multiply by delta for frame-rate independence)
        Position += direction * Speed * (float)delta;
    }

    // Called at fixed intervals (for physics). Not used in this lesson.
    public override void _PhysicsProcess(double delta)
    {
    }
}
