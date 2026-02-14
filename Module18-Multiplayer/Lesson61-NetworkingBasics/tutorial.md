# Lesson 61: Networking Basics

## Learning Objectives
- Understand the difference between client-server and peer-to-peer architectures
- Learn key networking concepts: peer ID, authority, RPC, and replication
- Understand how Godot's hybrid networking model works with ENet
- Grasp the role of the server peer (peer ID 1) as the authoritative source
- Recognize the challenges unique to multiplayer game development

## Content

### Introduction

In this lesson, you will learn the foundational networking concepts needed for multiplayer game development in Godot 4.6 with C#. Multiplayer is one of the most challenging aspects of game development, so building a strong conceptual understanding before writing code is essential.

**A word of caution:** Multiplayer in Godot with C# can be tricky. The `[Rpc]` attribute behaves differently from GDScript's `@rpc` annotation in subtle ways, some features have less documentation for C# than for GDScript, and debugging networked code is inherently harder than single-player code. This module aims to be honest about those rough edges and help you navigate them.

---

### Client-Server vs. Peer-to-Peer

There are two main architectures for multiplayer games:

#### Client-Server

- One machine acts as the **server** (the authority).
- All other machines are **clients** that send input to the server.
- The server processes game logic and sends results back to clients.
- Advantages: easier to prevent cheating, simpler to reason about state.
- Disadvantages: the server is a single point of failure; requires a dedicated machine or one player to host.

#### Peer-to-Peer

- Every machine communicates directly with every other machine.
- No central authority -- each peer manages its own state.
- Advantages: no dedicated server needed; lower latency in small groups.
- Disadvantages: harder to prevent cheating; complex synchronization; scales poorly.

#### Godot's Hybrid Approach

**Godot uses a hybrid approach:** one peer is designated as the **server** (peer ID 1), and others are **clients**. This is technically peer-to-peer at the network level (using ENet), but logically it follows a client-server pattern. The server peer has authority over the game state.

---

### Key Networking Concepts

Understanding these four concepts is essential before writing any multiplayer code:

#### Peer ID

Every connected machine gets a unique integer ID. The server is always ID 1. Clients receive unique IDs assigned by the server when they connect.

#### Authority

Each node has an "authority" peer -- the peer that controls that node. By default, the server (peer 1) has authority over everything. You can transfer authority to other peers (for example, giving a player node's authority to the peer that controls it).

#### RPC (Remote Procedure Call)

A way to call a method on a node across the network. You mark a method with `[Rpc]` and call it with `Rpc("MethodName")` or the typed version. RPCs are the primary way peers communicate game actions.

#### Replication

The process of keeping game state synchronized across all peers. When the server updates a player's health, for example, that change must be replicated to all clients so they display the correct value.

---

### ENet and the Network Layer

Godot uses the **ENet library** for reliable UDP networking. ENet provides:

- **Reliable delivery**: Guaranteed delivery of important messages (like dealing damage), similar to TCP.
- **Unreliable delivery**: Fast, no-guarantee delivery for frequent updates (like position sync), similar to raw UDP.
- **Ordered delivery**: Messages arrive in the order they were sent (within a channel).
- **Multiple channels**: Separate logical channels so different types of data do not block each other.

ENet sits between raw UDP (too low-level) and TCP (too slow for real-time games). It gives you the speed of UDP with optional reliability guarantees.

#### Why Not TCP?

TCP guarantees delivery and ordering, but it does this by retransmitting lost packets and blocking until they arrive. In a fast-paced game, this causes stuttering. If one packet is lost, all subsequent packets are held up waiting for the retransmission. ENet lets you choose per-message whether you need reliability, avoiding this problem for non-critical data.

---

### The ENetMultiplayerPeer Class

The main class for networking in Godot is `ENetMultiplayerPeer`. Here is how servers and clients are created:

```csharp
// Creating a server
var peer = new ENetMultiplayerPeer();
peer.CreateServer(7000, 4); // Port 7000, max 4 clients
Multiplayer.MultiplayerPeer = peer;

// Creating a client
var peer = new ENetMultiplayerPeer();
peer.CreateClient("127.0.0.1", 7000); // Connect to server IP and port
Multiplayer.MultiplayerPeer = peer;
```

Once you assign the peer to `Multiplayer.MultiplayerPeer`, the networking system activates. The `Multiplayer` object is accessible from any node in the scene tree.

---

### Important Multiplayer Signals

The `Multiplayer` object provides these signals that let you react to connection events:

```csharp
Multiplayer.PeerConnected += OnPeerConnected;       // A new peer joined
Multiplayer.PeerDisconnected += OnPeerDisconnected; // A peer left
Multiplayer.ConnectedToServer += OnConnectedToServer;     // (Client only) Connected successfully
Multiplayer.ConnectionFailed += OnConnectionFailed;       // (Client only) Connection failed
Multiplayer.ServerDisconnected += OnServerDisconnected;   // (Client only) Server dropped
```

These signals form the backbone of connection management. Your game reacts to these events to update the UI, spawn or remove players, and handle error cases.

---

### Local Multiplayer as a Simpler Alternative

If networking feels too complex for your current project, local multiplayer is a great alternative. The concept is simpler: multiple players share the same screen (or use split screen) with different input bindings.

#### Setting Up Split Screen

```csharp
// In your main scene, create two SubViewportContainers side by side
public partial class SplitScreenMain : Control
{
    public override void _Ready()
    {
        // Left viewport follows Player 1
        var leftViewport = GetNode<SubViewport>("LeftContainer/SubViewport");
        var leftCamera = new Camera2D();
        leftViewport.AddChild(leftCamera);

        // Right viewport follows Player 2
        var rightViewport = GetNode<SubViewport>("RightContainer/SubViewport");
        var rightCamera = new Camera2D();
        rightViewport.AddChild(rightCamera);
    }
}
```

#### Different Input Bindings

For local multiplayer, you assign different keys to each player:

```
Player 1: WASD + Space to shoot
Player 2: Arrow Keys + Enter to shoot
```

You create separate input actions: `p1_move_left`, `p1_move_right`, `p2_move_left`, `p2_move_right`, etc. Each player script reads from its own set of actions.

```csharp
public partial class LocalPlayer : CharacterBody2D
{
    [Export]
    public int PlayerIndex = 0; // 0 or 1

    private string _moveLeftAction;
    private string _moveRightAction;
    private string _moveUpAction;
    private string _moveDownAction;
    private string _shootAction;

    public override void _Ready()
    {
        string prefix = "p" + (PlayerIndex + 1) + "_";
        _moveLeftAction = prefix + "move_left";
        _moveRightAction = prefix + "move_right";
        _moveUpAction = prefix + "move_up";
        _moveDownAction = prefix + "move_down";
        _shootAction = prefix + "shoot";
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 inputDir = Vector2.Zero;
        if (Input.IsActionPressed(_moveLeftAction)) inputDir.X -= 1;
        if (Input.IsActionPressed(_moveRightAction)) inputDir.X += 1;
        if (Input.IsActionPressed(_moveUpAction)) inputDir.Y -= 1;
        if (Input.IsActionPressed(_moveDownAction)) inputDir.Y += 1;

        Velocity = inputDir.Normalized() * 300;
        MoveAndSlide();
    }
}
```

Local multiplayer is **much simpler** than networked multiplayer and is a good starting point if you are new to multiplayer game development.

## Summary
- Client-server architecture uses a central authority (the server) that processes game logic, while peer-to-peer has no central authority.
- Godot uses a hybrid approach: ENet provides peer-to-peer networking, but one peer is logically designated as the server (peer ID 1).
- Key concepts include peer ID (unique per machine), authority (which peer controls a node), RPC (remote method calls), and replication (keeping state in sync).
- ENet provides reliable UDP networking with optional guaranteed delivery, sitting between raw UDP and TCP.
- The `ENetMultiplayerPeer` class creates servers and clients, and `Multiplayer` signals handle connection lifecycle events.
- Local multiplayer (split screen with separate input bindings) is a simpler alternative to network multiplayer.

## Next Steps
In the next lesson, you will learn how to use Godot's MultiplayerAPI in C#, including RPCs with the `[Rpc]` attribute, MultiplayerSpawner, MultiplayerSynchronizer, and authority management.
