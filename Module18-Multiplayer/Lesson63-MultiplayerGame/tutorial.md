# Lesson 63: Multiplayer Game

## Learning Objectives
- Build a complete multiplayer arena game from start to finish
- Implement a lobby system with host/join UI and player listing
- Spawn and manage player characters with per-peer authority
- Implement networked shooting with server-authoritative damage
- Build a scoreboard and handle player join/leave events
- Understand how all the multiplayer components fit together in a real project

## Content

### Project Overview

In this lesson, you will build a **2D multiplayer arena** called MultiplayerArena. Players connect over the network, move around as colored squares, shoot bullets at each other, and respawn after being eliminated. This project brings together all the networking concepts from the previous two lessons.

#### Game Flow

1. Players start in a **Lobby** where the host creates a server and clients join.
2. When the host starts the game, all peers transition to the **Arena**.
3. In the Arena, each player controls a colored square, moves with WASD, and shoots toward the mouse cursor.
4. Bullets deal damage; players die and respawn after 3 seconds.
5. A scoreboard tracks kills and deaths.

---

### Project Setup

#### Create the Godot Project

1. Open Godot 4.6, create a new project called **MultiplayerArena** with C# support.
2. Go to **Project > Project Settings > Display > Window**:
   - **Viewport Width**: `1280`
   - **Viewport Height**: `720`
3. Go to **Project > Project Settings > Input Map** and add:
   - `move_left` -- **A** key
   - `move_right` -- **D** key
   - `move_up` -- **W** key
   - `move_down` -- **S** key
   - `shoot` -- **Left Mouse Button**
4. Go to **Project > Project Settings > Layer Names > 2D Physics** and name the layers:
   - Layer 1: `players`
   - Layer 2: `bullets`

#### Project Structure

```
res://
  scenes/
    Main.tscn          -- Root scene, switches between Lobby and Arena
    Lobby.tscn         -- Host/Join UI
    Arena.tscn         -- The game arena
    Player.tscn        -- Player character (spawned per peer)
    Bullet.tscn        -- Bullet projectile
  scripts/
    NetworkManager.cs  -- Autoload singleton managing connections
    Main.cs            -- Scene switcher
    Lobby.cs           -- Lobby UI logic
    Arena.cs           -- Arena game logic
    Player.cs          -- Player movement and shooting
    Bullet.cs          -- Bullet behavior
    HUD.cs             -- Score and health display
```

---

### The Lobby

The Lobby is where players choose to host or join a game.

#### scenes/Lobby.tscn Structure

```
Lobby (Control)
  +-- VBoxContainer
      +-- TitleLabel         -- "Multiplayer Arena"
      +-- HostButton         -- "Host Game"
      +-- HBoxContainer
      |   +-- IPInput        -- LineEdit for IP address
      |   +-- JoinButton     -- "Join Game"
      +-- StatusLabel        -- Connection status
      +-- PlayerList         -- VBoxContainer listing connected players
      +-- StartButton        -- "Start Game" (host only, hidden until 2+ players)
```

#### scripts/Lobby.cs

```csharp
using Godot;

public partial class Lobby : Control
{
    private LineEdit _ipInput;
    private Label _statusLabel;
    private VBoxContainer _playerList;
    private Button _startButton;
    private Button _hostButton;
    private Button _joinButton;

    private NetworkManager _networkManager;

    public override void _Ready()
    {
        _ipInput = GetNode<LineEdit>("VBoxContainer/HBoxContainer/IPInput");
        _statusLabel = GetNode<Label>("VBoxContainer/StatusLabel");
        _playerList = GetNode<VBoxContainer>("VBoxContainer/PlayerList");
        _startButton = GetNode<Button>("VBoxContainer/StartButton");
        _hostButton = GetNode<Button>("VBoxContainer/HostButton");
        _joinButton = GetNode<Button>("VBoxContainer/HBoxContainer/JoinButton");

        _networkManager = GetNode<NetworkManager>("/root/NetworkManager");

        _hostButton.Pressed += OnHostPressed;
        _joinButton.Pressed += OnJoinPressed;
        _startButton.Pressed += OnStartPressed;

        _networkManager.PlayerConnected += OnPlayerConnected;
        _networkManager.PlayerDisconnected += OnPlayerDisconnected;
        _networkManager.ConnectionSucceeded += OnConnectionSucceeded;
        _networkManager.ConnectionFailed += OnConnectionFailed;
        _networkManager.ServerCreated += OnServerCreated;

        _startButton.Visible = false;
        _ipInput.Text = "127.0.0.1";
        _statusLabel.Text = "Choose Host or Join.";
    }

    private void OnHostPressed()
    {
        Error result = _networkManager.CreateServer();
        if (result == Error.Ok)
        {
            _statusLabel.Text = "Hosting on port " + NetworkManager.Port + ". Waiting for players...";
            _hostButton.Disabled = true;
            _joinButton.Disabled = true;
            UpdatePlayerList();
        }
        else
        {
            _statusLabel.Text = "Failed to create server: " + result;
        }
    }

    private void OnJoinPressed()
    {
        string ip = _ipInput.Text.Trim();
        if (string.IsNullOrEmpty(ip))
        {
            _statusLabel.Text = "Please enter an IP address.";
            return;
        }

        Error result = _networkManager.JoinServer(ip);
        if (result == Error.Ok)
        {
            _statusLabel.Text = "Connecting to " + ip + "...";
            _hostButton.Disabled = true;
            _joinButton.Disabled = true;
        }
        else
        {
            _statusLabel.Text = "Failed to connect: " + result;
        }
    }

    private void OnStartPressed()
    {
        // Only the host can start the game
        if (_networkManager.IsServer)
        {
            Rpc("LoadArena");
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true,
         TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void LoadArena()
    {
        GetTree().ChangeSceneToFile("res://scenes/Arena.tscn");
    }

    private void OnServerCreated()
    {
        _startButton.Visible = true;
    }

    private void OnPlayerConnected(long peerId)
    {
        _statusLabel.Text = "Player " + peerId + " connected!";
        UpdatePlayerList();
        // Show start button for host if 2+ players
        if (_networkManager.IsServer && _networkManager.Players.Count >= 2)
        {
            _startButton.Visible = true;
        }
    }

    private void OnPlayerDisconnected(long peerId)
    {
        _statusLabel.Text = "Player " + peerId + " disconnected.";
        UpdatePlayerList();
    }

    private void OnConnectionSucceeded()
    {
        _statusLabel.Text = "Connected! Waiting for host to start...";
        UpdatePlayerList();
    }

    private void OnConnectionFailed()
    {
        _statusLabel.Text = "Connection failed. Check the IP and try again.";
        _hostButton.Disabled = false;
        _joinButton.Disabled = false;
    }

    private void UpdatePlayerList()
    {
        // Clear existing labels
        foreach (Node child in _playerList.GetChildren())
        {
            child.QueueFree();
        }

        foreach (var kvp in _networkManager.Players)
        {
            var label = new Label();
            label.Text = kvp.Value + " (ID: " + kvp.Key + ")";
            _playerList.AddChild(label);
        }
    }

    public override void _ExitTree()
    {
        _networkManager.PlayerConnected -= OnPlayerConnected;
        _networkManager.PlayerDisconnected -= OnPlayerDisconnected;
        _networkManager.ConnectionSucceeded -= OnConnectionSucceeded;
        _networkManager.ConnectionFailed -= OnConnectionFailed;
        _networkManager.ServerCreated -= OnServerCreated;
    }
}
```

**Important detail:** The `LoadArena` RPC is called by the host but executes on all peers thanks to `CallLocal = true`. This ensures every peer transitions to the arena scene at the same time.

---

### The Player

Each player is a `CharacterBody2D` with a colored square. The key challenge is making sure each peer only controls their own player while seeing everyone else's movement.

#### scenes/Player.tscn Structure

```
Player (CharacterBody2D)
  +-- CollisionShape2D          -- RectangleShape2D 32x32
  +-- Sprite (ColorRect)        -- 32x32 colored square
  +-- NameLabel (Label)          -- Player name above head
  +-- MultiplayerSynchronizer   -- Syncs position
```

The `MultiplayerSynchronizer` is configured to sync the `position` property. This ensures that when the authority peer moves, all other peers see the movement.

#### scripts/Player.cs

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed = 300.0f;

    [Export]
    public int MaxHealth = 100;

    [Export]
    public PackedScene BulletScene;

    public int Health { get; private set; }
    public int Score { get; set; }
    public int Deaths { get; set; }
    public long PeerId { get; set; }

    private float _shootCooldown = 0.3f;
    private float _shootTimer = 0.0f;
    private bool _isDead = false;
    private float _respawnTimer = 0.0f;
    private const float RespawnDelay = 3.0f;
    private ColorRect _sprite;
    private Label _nameLabel;

    // Player colors for up to 4 players
    private static readonly Color[] PlayerColors = new Color[]
    {
        new Color(0.2f, 0.6f, 1.0f, 1.0f),  // Blue
        new Color(1.0f, 0.3f, 0.3f, 1.0f),   // Red
        new Color(0.3f, 1.0f, 0.3f, 1.0f),   // Green
        new Color(1.0f, 1.0f, 0.3f, 1.0f),   // Yellow
    };

    public override void _Ready()
    {
        Health = MaxHealth;
        _sprite = GetNode<ColorRect>("Sprite");
        _nameLabel = GetNode<Label>("NameLabel");

        // Set color based on peer ID
        int colorIndex = (int)(PeerId % PlayerColors.Length);
        _sprite.Color = PlayerColors[colorIndex];
        _nameLabel.Text = "P" + PeerId;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead)
        {
            HandleRespawnTimer(delta);
            return;
        }

        // Only the authority peer processes input
        if (!IsMultiplayerAuthority())
            return;

        HandleMovement(delta);
        HandleShooting(delta);
    }

    private void HandleMovement(double delta)
    {
        Vector2 inputDir = Vector2.Zero;

        if (Input.IsActionPressed("move_left")) inputDir.X -= 1;
        if (Input.IsActionPressed("move_right")) inputDir.X += 1;
        if (Input.IsActionPressed("move_up")) inputDir.Y -= 1;
        if (Input.IsActionPressed("move_down")) inputDir.Y += 1;

        inputDir = inputDir.Normalized();
        Velocity = inputDir * Speed;
        MoveAndSlide();

        // Clamp to arena bounds
        Vector2 viewportSize = GetViewportRect().Size;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 16, viewportSize.X - 16),
            Mathf.Clamp(Position.Y, 16, viewportSize.Y - 16)
        );
    }

    private void HandleShooting(double delta)
    {
        _shootTimer -= (float)delta;

        if (Input.IsActionPressed("shoot") && _shootTimer <= 0)
        {
            _shootTimer = _shootCooldown;

            // Get direction toward mouse
            Vector2 mousePos = GetGlobalMousePosition();
            Vector2 direction = (mousePos - GlobalPosition).Normalized();

            // Call RPC to spawn bullet on all peers
            Rpc("SpawnBullet", GlobalPosition, direction, PeerId);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true,
         TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void SpawnBullet(Vector2 position, Vector2 direction, long shooterId)
    {
        if (BulletScene == null) return;

        var bullet = BulletScene.Instantiate<Bullet>();
        bullet.Direction = direction;
        bullet.ShooterPeerId = shooterId;
        bullet.GlobalPosition = position + direction * 24; // Offset from player center
        GetTree().Root.GetNode("Arena").AddChild(bullet);
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true,
         TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    public void TakeDamage(int amount, long attackerId)
    {
        if (_isDead) return;

        Health -= amount;

        if (Health <= 0)
        {
            Health = 0;
            Die(attackerId);
        }
    }

    private void Die(long killerId)
    {
        _isDead = true;
        Deaths++;
        _sprite.Visible = false;
        GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true;
        _respawnTimer = RespawnDelay;

        // Award a point to the killer
        var arena = GetTree().Root.GetNodeOrNull<Arena>("Arena");
        arena?.AwardKill(killerId);
    }

    private void HandleRespawnTimer(double delta)
    {
        if (!IsMultiplayerAuthority()) return;

        _respawnTimer -= (float)delta;
        if (_respawnTimer <= 0)
        {
            Rpc("Respawn");
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true,
         TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void Respawn()
    {
        Health = MaxHealth;
        _isDead = false;
        _sprite.Visible = true;
        GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;

        // Random spawn position
        var rng = new RandomNumberGenerator();
        rng.Randomize();
        Position = new Vector2(
            rng.RandfRange(100, 1180),
            rng.RandfRange(100, 620)
        );
    }
}
```

---

### The Bullet

Bullets are simple `Area2D` nodes that move in a straight line and detect collisions with players.

#### scripts/Bullet.cs

```csharp
using Godot;

public partial class Bullet : Area2D
{
    [Export]
    public float Speed = 600.0f;

    [Export]
    public int Damage = 25;

    public Vector2 Direction = Vector2.Right;
    public long ShooterPeerId = -1;

    private float _lifetime = 3.0f;

    public override void _Ready()
    {
        // Rotate to face direction
        Rotation = Direction.Angle();

        BodyEntered += OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Direction * Speed * (float)delta;

        _lifetime -= (float)delta;
        if (_lifetime <= 0)
        {
            QueueFree();
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            // Do not hit the player who shot this bullet
            if (player.PeerId == ShooterPeerId)
                return;

            // Only the server processes damage to prevent double-hits
            if (Multiplayer.IsServer())
            {
                player.Rpc("TakeDamage", Damage, ShooterPeerId);
            }

            QueueFree();
        }
    }
}
```

**Why only the server processes damage:** If every peer processed collision damage independently, a bullet hitting a player could deal damage multiple times (once per peer that detects the collision). By having only the server handle it, damage is applied exactly once and then replicated via the RPC.

---

### The Arena

The Arena scene is the main gameplay area. It spawns players, manages the scoreboard, and handles player disconnections.

#### scripts/Arena.cs

```csharp
using Godot;
using System.Collections.Generic;

public partial class Arena : Node2D
{
    [Export]
    public PackedScene PlayerScene;

    private Dictionary<long, Player> _players = new();
    private NetworkManager _networkManager;
    private Label _scoreLabel;

    public override void _Ready()
    {
        _networkManager = GetNode<NetworkManager>("/root/NetworkManager");
        _scoreLabel = GetNode<Label>("HUD/ScoreLabel");

        _networkManager.PlayerDisconnected += OnPlayerDisconnected;

        // Spawn all connected players
        foreach (long peerId in _networkManager.Players.Keys)
        {
            SpawnPlayer(peerId);
        }

        UpdateScoreboard();
    }

    private void SpawnPlayer(long peerId)
    {
        if (PlayerScene == null)
        {
            GD.PrintErr("PlayerScene is not assigned!");
            return;
        }

        var player = PlayerScene.Instantiate<Player>();
        player.Name = "Player_" + peerId;
        player.PeerId = peerId;

        // Set authority to the peer that owns this player
        player.SetMultiplayerAuthority((int)peerId);

        // Random spawn position
        var rng = new RandomNumberGenerator();
        rng.Randomize();
        player.Position = new Vector2(
            rng.RandfRange(100, 1180),
            rng.RandfRange(100, 620)
        );

        AddChild(player);
        _players[peerId] = player;
    }

    private void OnPlayerDisconnected(long peerId)
    {
        if (_players.TryGetValue(peerId, out Player player))
        {
            player.QueueFree();
            _players.Remove(peerId);
            UpdateScoreboard();
        }
    }

    public void AwardKill(long killerId)
    {
        if (_players.TryGetValue(killerId, out Player killer))
        {
            killer.Score++;
            UpdateScoreboard();
        }
    }

    private void UpdateScoreboard()
    {
        string text = "SCOREBOARD\n";
        foreach (var kvp in _players)
        {
            text += $"P{kvp.Key}: {kvp.Value.Score} kills, {kvp.Value.Deaths} deaths\n";
        }
        if (_scoreLabel != null)
        {
            _scoreLabel.Text = text;
        }
    }

    public override void _Process(double delta)
    {
        UpdateScoreboard();
    }

    public override void _ExitTree()
    {
        _networkManager.PlayerDisconnected -= OnPlayerDisconnected;
    }
}
```

---

### The Main Scene and HUD

#### scripts/Main.cs

```csharp
using Godot;

public partial class Main : Node
{
    public override void _Ready()
    {
        // Start with the lobby scene
        GetTree().ChangeSceneToFile("res://scenes/Lobby.tscn");
    }
}
```

#### scripts/HUD.cs

```csharp
using Godot;

public partial class HUD : CanvasLayer
{
    // The HUD contains the score label; logic is handled by Arena.cs
}
```

---

### Scene Files

The project includes the following scene files. These are provided in the `project/` folder.

#### scenes/Main.tscn

The root scene that loads the Lobby on startup.

#### scenes/Lobby.tscn

A `Control` scene with a centered `VBoxContainer` containing the title, host/join buttons, IP input, status label, player list, and start button.

#### scenes/Player.tscn

A `CharacterBody2D` with a 32x32 `CollisionShape2D`, a `ColorRect` for the visual, a `Label` for the player name, and a `MultiplayerSynchronizer` to sync position.

#### scenes/Bullet.tscn

An `Area2D` with a small `CollisionShape2D` (12x4) and a `ColorRect` sprite. The bullet is on collision layer 2 and masks layer 1 (players).

#### scenes/Arena.tscn

A `Node2D` with a background `ColorRect`, four `StaticBody2D` walls around the perimeter, and a `CanvasLayer` HUD with a score label.

> **Note:** The Arena scene references wall sub-resources. In practice, you should create these in the editor. The wall shapes are RectangleShape2D with sizes `Vector2(1280, 16)` for horizontal walls and `Vector2(16, 720)` for vertical walls.

---

### How It All Fits Together

Here is the flow of the complete game:

1. **Game starts** -- `Main.cs` loads `Lobby.tscn`.
2. **Host clicks "Host Game"** -- `NetworkManager.CreateServer()` creates an ENet server on port 7000.
3. **Client enters IP and clicks "Join"** -- `NetworkManager.JoinServer()` connects to the server.
4. **Connection signals fire** -- `PeerConnected` updates the player list in the lobby.
5. **Host clicks "Start Game"** -- The `LoadArena` RPC transitions all peers to `Arena.tscn`.
6. **Arena spawns players** -- One `Player` node per peer, each with authority set to its owner.
7. **Players move** -- Only the authority peer processes input; `MultiplayerSynchronizer` syncs position to others.
8. **Players shoot** -- The `SpawnBullet` RPC creates bullets on all peers.
9. **Bullets hit players** -- Only the server processes damage (via `TakeDamage` RPC) to prevent double-hits.
10. **Players die and respawn** -- The authority peer handles the respawn timer and calls the `Respawn` RPC.
11. **Scoreboard updates** -- `Arena.cs` tracks kills and deaths per player.

## Summary
- A complete multiplayer game requires a lobby for connection management, a game scene with player spawning, and networked gameplay logic.
- The lobby handles hosting, joining, player listing, and synchronized scene transitions via RPC.
- Each player node has authority set to its owning peer, ensuring only that peer processes input.
- Bullets are spawned via RPC on all peers, but damage is only processed by the server to prevent duplication.
- The `MultiplayerSynchronizer` handles position sync, while RPCs handle discrete events (shooting, damage, respawning).
- Signal cleanup in `_ExitTree()` prevents crashes during scene transitions.
- Multiplayer is one of the most challenging aspects of game development -- start with local multiplayer if networking feels overwhelming, and gradually add network features as your confidence grows.

## Next Steps
This concludes the Multiplayer module. You now have a working foundation for networked multiplayer games in Godot 4.6 with C#. Continue experimenting by adding features like weapon pickups, match timers, spectator mode, or dedicated server support.
