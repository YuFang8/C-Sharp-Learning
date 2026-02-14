using Godot;

public partial class PlayerController : CharacterBody2D
{
    [Signal]
    public delegate void HealthChangedEventHandler(int current, int max);

    [Signal]
    public delegate void PlayerDiedEventHandler();

    [Signal]
    public delegate void StatsChangedEventHandler();

    [Signal]
    public delegate void GoldChangedEventHandler(int gold);

    public PlayerStats Stats { get; private set; } = new();
    public InventorySystem Inventory { get; private set; } = new(5);

    private float _attackCooldown = 0.4f;
    private float _attackTimer = 0.0f;
    private float _attackRange = 48.0f;
    private bool _isDead = false;
    private float _invincibilityTimer = 0.0f;
    private const float InvincibilityDuration = 0.5f;
    private ColorRect _sprite;
    private Color _normalColor = new Color(0.2f, 0.7f, 1.0f, 1.0f);

    private float _shakeIntensity = 0.0f;
    private float _shakeDuration = 0.0f;

    public override void _Ready()
    {
        _sprite = GetNode<ColorRect>("Sprite");
        _sprite.Color = _normalColor;
        AddToGroup("Player");
        EmitSignal(SignalName.HealthChanged, Stats.CurrentHP, Stats.MaxHP);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead) return;

        HandleMovement(delta);
        HandleAttack(delta);
        HandleInteraction();
        HandleInventoryToggle();
        UpdateInvincibility(delta);
        UpdateScreenShake(delta);
    }

    private void HandleMovement(double delta)
    {
        Vector2 inputDir = Vector2.Zero;

        if (Input.IsActionPressed("move_left")) inputDir.X -= 1;
        if (Input.IsActionPressed("move_right")) inputDir.X += 1;
        if (Input.IsActionPressed("move_up")) inputDir.Y -= 1;
        if (Input.IsActionPressed("move_down")) inputDir.Y += 1;

        inputDir = inputDir.Normalized();
        Velocity = inputDir * Stats.Speed;
        MoveAndSlide();
    }

    private void HandleAttack(double delta)
    {
        _attackTimer -= (float)delta;

        if (Input.IsActionJustPressed("attack") && _attackTimer <= 0)
        {
            _attackTimer = _attackCooldown;
            PerformAttack();
        }
    }

    private void PerformAttack()
    {
        Vector2 mousePos = GetGlobalMousePosition();
        Vector2 attackDir = (mousePos - GlobalPosition).Normalized();

        CreateAttackVisual(attackDir);

        // Check for enemies near the attack point
        Vector2 attackPoint = GlobalPosition + attackDir * _attackRange;
        var spaceState = GetWorld2D().DirectSpaceState;
        var query = new PhysicsPointQueryParameters2D();
        query.Position = attackPoint;
        query.CollideWithAreas = true;
        query.CollideWithBodies = true;

        var results = spaceState.IntersectPoint(query);

        foreach (var result in results)
        {
            if (result["collider"].Obj is BaseEnemy enemy)
            {
                var combatManager = GetNode<CombatManager>("/root/CombatManager");
                combatManager.ProcessAttack(Stats.Attack, enemy);
                ApplyScreenShake(3.0f, 0.1f);
            }
        }
    }

    private void CreateAttackVisual(Vector2 direction)
    {
        var slash = new ColorRect();
        slash.Size = new Vector2(32, 8);
        slash.Color = new Color(1, 1, 1, 0.8f);
        slash.Position = direction * 24 - new Vector2(16, 4);
        slash.Rotation = direction.Angle();
        AddChild(slash);

        GetTree().CreateTimer(0.15).Timeout += () =>
        {
            if (IsInstanceValid(slash))
                slash.QueueFree();
        };
    }

    private void HandleInteraction()
    {
        if (Input.IsActionJustPressed("interact"))
        {
            // Check for nearby items
            var interactables = GetTree().GetNodesInGroup("Interactable");
            foreach (Node node in interactables)
            {
                if (node is Item item && IsInstanceValid(item))
                {
                    float distance = GlobalPosition.DistanceTo(item.GlobalPosition);
                    if (distance < 48)
                    {
                        PickUpItem(item);
                        break;
                    }
                }
            }

            // Check for stairs
            int tileX = (int)(GlobalPosition.X / DungeonGenerator.TileSize);
            int tileY = (int)(GlobalPosition.Y / DungeonGenerator.TileSize);

            var game = GetParent<Game>();
            if (game != null && game.IsOnStairs(tileX, tileY))
            {
                game.OnStairsReached();
            }
        }
    }

    private void PickUpItem(Item item)
    {
        if (item.Data.Type == ItemType.Gold)
        {
            Stats.Gold += item.Data.Value;
            EmitSignal(SignalName.GoldChanged, Stats.Gold);
            item.QueueFree();
            return;
        }

        if (item.Data.Type == ItemType.Key)
        {
            Stats.Keys++;
            item.QueueFree();
            return;
        }

        bool added = Inventory.AddItem(item.Data);
        if (added)
        {
            item.QueueFree();
        }
    }

    private void HandleInventoryToggle()
    {
        if (Input.IsActionJustPressed("inventory"))
        {
            var inventoryUI = GetTree().Root.GetNodeOrNull<InventoryUI>(
                "Game/UILayer/Inventory");
            if (inventoryUI != null)
            {
                inventoryUI.Toggle();
            }
        }
    }

    public void TakeDamage(int rawDamage)
    {
        if (_isDead || _invincibilityTimer > 0) return;

        Stats.TakeDamage(rawDamage);
        _invincibilityTimer = InvincibilityDuration;
        EmitSignal(SignalName.HealthChanged, Stats.CurrentHP, Stats.MaxHP);

        _sprite.Color = new Color(1, 0.3f, 0.3f, 1);
        ApplyScreenShake(5.0f, 0.2f);

        if (!Stats.IsAlive)
        {
            Die();
        }
    }

    private void UpdateInvincibility(double delta)
    {
        if (_invincibilityTimer > 0)
        {
            _invincibilityTimer -= (float)delta;

            bool flash = ((int)(_invincibilityTimer * 10)) % 2 == 0;
            _sprite.Color = flash ? _normalColor : new Color(1, 1, 1, 0.5f);

            if (_invincibilityTimer <= 0)
            {
                _sprite.Color = _normalColor;
            }
        }
    }

    private void Die()
    {
        _isDead = true;
        _sprite.Color = new Color(0.5f, 0, 0, 1);
        EmitSignal(SignalName.PlayerDied);

        GetTree().CreateTimer(1.0).Timeout += () =>
        {
            var gameManager = GetNode<GameManager>("/root/GameManager");
            gameManager.OnPlayerDeath();
        };
    }

    public void UseItem(int slotIndex)
    {
        ItemData item = Inventory.GetItem(slotIndex);
        if (item == null) return;

        switch (item.Type)
        {
            case ItemType.HealthPotion:
                Stats.Heal(item.Value);
                EmitSignal(SignalName.HealthChanged, Stats.CurrentHP, Stats.MaxHP);
                break;
            case ItemType.SpeedBoost:
                Stats.Speed += item.Value;
                EmitSignal(SignalName.StatsChanged);
                break;
            case ItemType.AttackUp:
                Stats.Attack += item.Value;
                EmitSignal(SignalName.StatsChanged);
                break;
            case ItemType.Shield:
                Stats.Defense += item.Value;
                EmitSignal(SignalName.StatsChanged);
                break;
        }

        Inventory.RemoveItem(slotIndex);
    }

    private void ApplyScreenShake(float intensity, float duration)
    {
        _shakeIntensity = intensity;
        _shakeDuration = duration;
    }

    private void UpdateScreenShake(double delta)
    {
        if (_shakeDuration > 0)
        {
            _shakeDuration -= (float)delta;
            var camera = GetNodeOrNull<Camera2D>("Camera2D");
            if (camera != null)
            {
                camera.Offset = new Vector2(
                    (float)GD.RandRange(-_shakeIntensity, _shakeIntensity),
                    (float)GD.RandRange(-_shakeIntensity, _shakeIntensity)
                );
            }

            if (_shakeDuration <= 0)
            {
                var cam = GetNodeOrNull<Camera2D>("Camera2D");
                if (cam != null) cam.Offset = Vector2.Zero;
            }
        }
    }

    public void LoadStats(PlayerStats stats)
    {
        Stats = stats;
        EmitSignal(SignalName.HealthChanged, Stats.CurrentHP, Stats.MaxHP);
        EmitSignal(SignalName.StatsChanged);
        EmitSignal(SignalName.GoldChanged, Stats.Gold);
    }
}
