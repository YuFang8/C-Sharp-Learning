using Godot;
using System;

public partial class ArenaPlayer : CharacterBody2D
{
    [Export] public float Speed = 250.0f;
    [Export] public float FireRate = 0.15f;
    [Export] public int MaxHealth = 100;

    public int Health { get; private set; }

    // Observer pattern: events for health and death
    public event Action<int, int> HealthChanged;
    public event Action Died;

    // Command pattern: history of player actions
    private CommandHistory _commandHistory = new();

    // Shooting
    private bool _canShoot = true;
    private Timer _shootTimer;

    // Callback set by ArenaMain for spawning bullets from the pool
    public Action<Vector2, Vector2> ShootCallback { get; set; }

    // Movement recording (records position snapshots for undo)
    private Vector2 _lastRecordedPosition;
    private float _moveRecordTimer = 0.0f;
    private const float MoveRecordInterval = 0.5f;

    public override void _Ready()
    {
        Health = MaxHealth;

        _shootTimer = new Timer();
        _shootTimer.WaitTime = FireRate;
        _shootTimer.OneShot = true;
        _shootTimer.Timeout += () => _canShoot = true;
        AddChild(_shootTimer);

        _lastRecordedPosition = GlobalPosition;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (GameManager.Instance.IsGameOver) return;

        // Movement (WASD)
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = direction * Speed;
        MoveAndSlide();

        // Clamp to screen bounds
        var viewport = GetViewportRect().Size;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 16, viewport.X - 16),
            Mathf.Clamp(Position.Y, 16, viewport.Y - 16)
        );

        // Record movement commands periodically (Command pattern)
        _moveRecordTimer += (float)delta;
        if (_moveRecordTimer >= MoveRecordInterval && direction != Vector2.Zero)
        {
            var moveCmd = new MoveCommand(this, _lastRecordedPosition, GlobalPosition);
            _commandHistory.RecordCommand(moveCmd);
            _lastRecordedPosition = GlobalPosition;
            _moveRecordTimer = 0.0f;
        }

        // Shooting (Mouse1)
        if (Input.IsActionPressed("shoot") && _canShoot)
        {
            Shoot();
        }

        // Undo (Z key)
        if (Input.IsActionJustPressed("undo"))
        {
            UndoLastAction();
        }
    }

    private void Shoot()
    {
        if (ShootCallback == null) return;

        _canShoot = false;
        _shootTimer.Start();

        Vector2 muzzlePos = GlobalPosition;
        Vector2 dir = (GetGlobalMousePosition() - GlobalPosition).Normalized();

        ShootCallback(muzzlePos, dir);
        AudioManager.Instance.PlaySound("Shoot");
    }

    private void UndoLastAction()
    {
        ICommand cmd = _commandHistory.UndoLastCommand();
        if (cmd != null)
        {
            _lastRecordedPosition = GlobalPosition;

            // Notify HUD via the scene tree
            var hud = GetTree().GetFirstNodeInGroup("HUD") as HUD;
            hud?.ShowUndoMessage($"Undo: {cmd.Description} ({_commandHistory.Count} left)");
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0) Health = 0;

        HealthChanged?.Invoke(Health, MaxHealth);

        // Flash white on damage
        var sprite = GetNode<ColorRect>("Sprite");
        sprite.Color = new Color(1, 1, 1, 1);
        GetTree().CreateTimer(0.1).Timeout += () =>
        {
            if (IsInstanceValid(this))
                sprite.Color = new Color(0.2f, 0.6f, 1.0f, 1.0f);
        };

        if (Health <= 0)
        {
            Died?.Invoke();
            GameManager.Instance.TriggerGameOver();
        }
    }

    public void Heal(int amount)
    {
        Health = Mathf.Min(Health + amount, MaxHealth);
        HealthChanged?.Invoke(Health, MaxHealth);
    }
}
