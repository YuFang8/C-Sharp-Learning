using Godot;

public partial class Enemy : RigidBody2D
{
    public override void _Ready()
    {
        // Connect the screen exit signal to auto-delete
        var notifier = GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D");
        notifier.ScreenExited += OnScreenExited;
    }

    private void OnScreenExited()
    {
        QueueFree();
    }
}
