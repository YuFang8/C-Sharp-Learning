# Lesson 62: Multiplayer API

## Learning Objectives
- Use RPCs with the `[Rpc]` attribute in C# and understand RPC modes and transfer modes
- Configure MultiplayerSpawner for automatic scene replication across peers
- Configure MultiplayerSynchronizer for automatic property synchronization
- Understand authority and ownership: setting, checking, and transferring node authority
- Recognize common C# multiplayer pitfalls and how to avoid them
- Implement lag compensation basics: client-side prediction, interpolation, and server reconciliation

## Content

### RPCs in C#

This is where C# differs from GDScript significantly. In C#, you use the `[Rpc]` attribute to mark methods that can be called across the network:

```csharp
[Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
public void TakeDamage(int amount)
{
    Health -= amount;
}
```

#### RPC Modes

| Mode | Description |
|------|-------------|
| `Authority` | Only the authority peer can call this RPC (default) |
| `AnyPeer` | Any peer can call this RPC |

#### CallLocal

When `true`, the RPC also executes locally on the caller. When `false` (default), it only executes on remote peers. This is a subtle but important distinction. If a player shoots a bullet and you use an RPC to spawn it, setting `CallLocal = true` ensures the bullet also spawns on the shooter's machine.

#### Transfer Modes

| Mode | Description |
|------|-------------|
| `Reliable` | Guaranteed delivery, ordered (like TCP) |
| `Unreliable` | No guarantee, may arrive out of order (like UDP) |
| `UnreliableOrdered` | No guarantee, but ordered if it arrives |

Use `Reliable` for important game events (damage, spawning, chat messages). Use `Unreliable` for frequent updates that are quickly outdated (position sync, timer sync).

#### Calling RPCs

**Common pitfall in C#:** You must call RPCs using `Rpc("MethodName", args)` or `RpcId(peerId, "MethodName", args)`. The method name must match exactly (case-sensitive):

```csharp
// Calling an RPC on all peers
Rpc("TakeDamage", 10);

// Calling an RPC on a specific peer
RpcId(1, "TakeDamage", 10); // Call on the server (peer 1)
```

---

### MultiplayerSpawner

The `MultiplayerSpawner` node automatically replicates scene instantiation across all peers. When the server spawns a node, the spawner ensures all clients also spawn it.

#### Setup

1. Add a `MultiplayerSpawner` as a child of the node that will contain spawned children.
2. Set the `SpawnPath` to the parent node.
3. Add the scenes that can be spawned to the `AutoSpawnList`.

When the server adds a child node (that matches the auto-spawn list) to the spawn path, the `MultiplayerSpawner` automatically instantiates that same scene on all clients.

---

### MultiplayerSynchronizer

The `MultiplayerSynchronizer` node automatically synchronizes properties across peers. You configure which properties to sync and it handles the rest.

#### Setup

1. Add a `MultiplayerSynchronizer` as a child of the node to synchronize.
2. In the inspector, add properties to the `ReplicationConfig`.
3. Set the synchronization interval (default is every physics frame).

```
Player (CharacterBody2D)
  +-- MultiplayerSynchronizer  // Syncs position, rotation, etc.
  +-- CollisionShape2D
  +-- Sprite (ColorRect)
```

**C# Pitfall:** When adding properties to the `MultiplayerSynchronizer` replication config, you reference them by node path relative to the synchronizer's parent. For position, it would be `:position`. In the editor, you click "Add property" and select the CharacterBody2D's Position.

---

### Authority and Ownership

Every node in a multiplayer game has an authority peer -- the peer that "owns" and controls it. This concept is central to making multiplayer work correctly.

#### Setting Authority

When spawning a player node, you assign authority to the peer that should control it:

```csharp
player.SetMultiplayerAuthority((int)peerId);
```

#### Checking Authority

Before processing input, always check whether this peer has authority:

```csharp
if (!IsMultiplayerAuthority())
    return; // This player belongs to another peer; do not process input
```

Without this check, every peer would process input for every player, causing chaos.

#### Why Authority Matters

Authority determines:
- Which peer processes input for a node.
- Which peer's state is considered "correct" for that node.
- Which peer can call `Authority`-mode RPCs from that node.
- Which peer the `MultiplayerSynchronizer` reads property values from.

---

### NetworkManager Singleton

A common pattern is to create a `NetworkManager` autoload singleton that handles all connection logic. Register it in **Project > Project Settings > Autoload** as `NetworkManager`.

```csharp
using Godot;
using System.Collections.Generic;

public partial class NetworkManager : Node
{
    [Signal]
    public delegate void PlayerConnectedEventHandler(long peerId);

    [Signal]
    public delegate void PlayerDisconnectedEventHandler(long peerId);

    [Signal]
    public delegate void ConnectionSucceededEventHandler();

    [Signal]
    public delegate void ConnectionFailedEventHandler();

    [Signal]
    public delegate void ServerCreatedEventHandler();

    public const int Port = 7000;
    public const int MaxClients = 4;

    // Store info about connected players: peerId -> playerName
    public Dictionary<long, string> Players { get; private set; } = new();

    public bool IsServer => Multiplayer.IsServer();

    public override void _Ready()
    {
        Multiplayer.PeerConnected += OnPeerConnected;
        Multiplayer.PeerDisconnected += OnPeerDisconnected;
        Multiplayer.ConnectedToServer += OnConnectedToServer;
        Multiplayer.ConnectionFailed += OnConnectionFailed;
        Multiplayer.ServerDisconnected += OnServerDisconnected;
    }

    public Error CreateServer()
    {
        var peer = new ENetMultiplayerPeer();
        Error error = peer.CreateServer(Port, MaxClients);

        if (error != Error.Ok)
        {
            GD.PrintErr($"Failed to create server: {error}");
            return error;
        }

        Multiplayer.MultiplayerPeer = peer;
        Players[1] = "Host";
        GD.Print("Server created on port " + Port);
        EmitSignal(SignalName.ServerCreated);
        return Error.Ok;
    }

    public Error JoinServer(string address)
    {
        var peer = new ENetMultiplayerPeer();
        Error error = peer.CreateClient(address, Port);

        if (error != Error.Ok)
        {
            GD.PrintErr($"Failed to create client: {error}");
            return error;
        }

        Multiplayer.MultiplayerPeer = peer;
        GD.Print("Connecting to " + address + ":" + Port);
        return Error.Ok;
    }

    public void Disconnect()
    {
        if (Multiplayer.MultiplayerPeer != null)
        {
            Multiplayer.MultiplayerPeer.Close();
            Multiplayer.MultiplayerPeer = null;
        }
        Players.Clear();
    }

    private void OnPeerConnected(long id)
    {
        GD.Print("Peer connected: " + id);
        Players[id] = "Player " + id;
        EmitSignal(SignalName.PlayerConnected, id);
    }

    private void OnPeerDisconnected(long id)
    {
        GD.Print("Peer disconnected: " + id);
        Players.Remove(id);
        EmitSignal(SignalName.PlayerDisconnected, id);
    }

    private void OnConnectedToServer()
    {
        GD.Print("Connected to server! My ID: " + Multiplayer.GetUniqueId());
        long myId = Multiplayer.GetUniqueId();
        Players[myId] = "Player " + myId;
        EmitSignal(SignalName.ConnectionSucceeded);
    }

    private void OnConnectionFailed()
    {
        GD.Print("Connection failed!");
        Multiplayer.MultiplayerPeer = null;
        EmitSignal(SignalName.ConnectionFailed);
    }

    private void OnServerDisconnected()
    {
        GD.Print("Server disconnected!");
        Players.Clear();
        Multiplayer.MultiplayerPeer = null;
    }
}
```

**Key points:**
- The singleton lives forever, surviving scene changes.
- It wraps Godot's multiplayer signals into custom signals the rest of the game can subscribe to.
- `Players` dictionary tracks who is connected.
- `CreateServer()` and `JoinServer()` return `Error` so the UI can show feedback.

---

### Lag Compensation Basics

In a networked game, there is always latency between peers. A player presses a key, the input travels to the server, the server processes it, and the result travels back. This round-trip delay causes "lag."

#### Client-Side Prediction

The client immediately applies movement locally without waiting for the server. If the server disagrees, the client corrects itself. This makes movement feel responsive.

```csharp
// Simplified client-side prediction
public override void _PhysicsProcess(double delta)
{
    if (IsMultiplayerAuthority())
    {
        // Apply movement locally for immediate feedback
        Vector2 input = GetInputVector();
        Velocity = input * Speed;
        MoveAndSlide();

        // Send input to server for validation
        RpcId(1, "ServerProcessInput", input);
    }
}
```

#### Interpolation

Instead of snapping remote players to their latest position, smoothly interpolate between positions. This hides jitter caused by varying network latency.

```csharp
// In a remote player's process
private Vector2 _targetPosition;
private float _interpolationSpeed = 15.0f;

public override void _PhysicsProcess(double delta)
{
    if (!IsMultiplayerAuthority())
    {
        // Smoothly move toward the synced position
        Position = Position.Lerp(_targetPosition, _interpolationSpeed * (float)delta);
    }
}
```

#### Server Reconciliation

The server is the ultimate authority. If the client's predicted position drifts too far from the server's authoritative position, the client snaps back.

These techniques are advanced and not fully implemented in our project, but understanding them is important for building responsive multiplayer games.

---

### Common Pitfalls in C# Multiplayer

1. **RPC method name must match exactly.** `Rpc("takeDamage")` will not find `TakeDamage`. C# is case-sensitive.

2. **Forgetting `CallLocal = true`.** By default, RPCs only execute on remote peers. If you want the caller to also run the function, set `CallLocal = true`.

3. **Not checking authority.** Always check `IsMultiplayerAuthority()` before processing input. Otherwise, every peer will move every player.

4. **Scene tree differences.** After an RPC, the scene tree might look different on different peers if nodes were added or removed. Always verify node existence before accessing it.

5. **Autoload order matters.** Make sure `NetworkManager` is registered as an autoload before scenes that reference it.

6. **ENet port conflicts.** If you get `Error.AlreadyInUse`, another instance is using the port. Close it or change the port number.

7. **C# signal disconnection.** Always unsubscribe from signals in `_ExitTree()` to prevent crashes when scenes change.

8. **Serialization limits.** RPCs can send basic types (int, float, string, Vector2, etc.) but not arbitrary C# objects. If you need to send complex data, serialize it to a byte array or use multiple parameters.

## Summary
- RPCs in C# use the `[Rpc]` attribute with configurable mode (`Authority` or `AnyPeer`), `CallLocal`, and transfer mode (`Reliable`, `Unreliable`, `UnreliableOrdered`).
- `MultiplayerSpawner` automatically replicates scene instantiation from server to all clients.
- `MultiplayerSynchronizer` automatically syncs configured properties (like position) across peers.
- Authority determines which peer controls a node; check with `IsMultiplayerAuthority()` and set with `SetMultiplayerAuthority()`.
- A `NetworkManager` autoload singleton centralizes connection management and survives scene changes.
- Lag compensation techniques (prediction, interpolation, reconciliation) make networked games feel responsive despite latency.
- Common C# pitfalls include case-sensitive RPC names, forgetting `CallLocal`, and not checking authority before processing input.

## Next Steps
In the next lesson, you will put everything together by building a complete multiplayer arena game with a lobby system, player spawning, shooting, scoring, and game state synchronization.
