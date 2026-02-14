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
