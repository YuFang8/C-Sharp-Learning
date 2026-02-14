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

    public Dictionary<long, string> Players { get; private set; } = new();

    public bool IsServer => Multiplayer.MultiplayerPeer != null && Multiplayer.IsServer();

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
            GD.PrintErr("Failed to create server: " + error);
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
            GD.PrintErr("Failed to create client: " + error);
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
        GD.Print("Connected to server. My ID: " + Multiplayer.GetUniqueId());
        long myId = Multiplayer.GetUniqueId();
        Players[myId] = "Player " + myId;
        EmitSignal(SignalName.ConnectionSucceeded);
    }

    private void OnConnectionFailed()
    {
        GD.Print("Connection failed.");
        Multiplayer.MultiplayerPeer = null;
        EmitSignal(SignalName.ConnectionFailed);
    }

    private void OnServerDisconnected()
    {
        GD.Print("Server disconnected.");
        Players.Clear();
        Multiplayer.MultiplayerPeer = null;
    }
}
