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
        player.SetMultiplayerAuthority((int)peerId);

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
            text += "P" + kvp.Key + ": " + kvp.Value.Score + " kills, "
                  + kvp.Value.Deaths + " deaths\n";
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
