using Godot;

public partial class Player : Area2D
{
    [Signal]
    public delegate void HitEventHandler();

    [Export]
    public float Speed = 400.0f;

    private Vector2 _screenSize;
    private ColorRect _sprite;

    public override void _Ready()
    {
        _screenSize = GetViewportRect().Size;
        _sprite = GetNode<ColorRect>("Sprite");
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        Vector2 velocity = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        if (velocity.Length() > 0)
        {
            velocity = velocity.Normalized() * Speed;
        }

        Position += velocity * (float)delta;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 0, _screenSize.X),
            Mathf.Clamp(Position.Y, 0, _screenSize.Y)
        );
    }

    private void OnBodyEntered(Node2D body)
    {
        Hide();
        EmitSignal(SignalName.Hit);
        GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("disabled", true);
    }

    public void Start(Vector2 position)
    {
        Position = position;
        Show();
        GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
    }
}
