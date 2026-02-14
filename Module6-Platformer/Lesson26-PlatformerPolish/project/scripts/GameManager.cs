using Godot;

public partial class GameManager : Node
{
    private int _coinsCollected = 0;
    private int _totalCoins = 0;
    private Label _scoreLabel;
    private Player _player;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("UI/ScoreLabel");
        _player = GetNode<Player>("Player");

        // Connect all coins to the coin collection handler
        var coins = GetTree().GetNodesInGroup("coins");
        _totalCoins = coins.Count;
        foreach (var coinNode in coins)
        {
            if (coinNode is Coin coin)
            {
                coin.Collected += OnCoinCollected;
            }
        }

        // Connect death zone
        var deathZone = GetNode<Area2D>("DeathZone");
        deathZone.BodyEntered += OnDeathZoneBodyEntered;

        // Connect enemy collision areas
        var enemies = GetTree().GetNodesInGroup("enemies");
        foreach (var enemyNode in enemies)
        {
            if (enemyNode is CharacterBody2D enemy)
            {
                var hitZone = enemy.GetNode<Area2D>("HitZone");
                hitZone.BodyEntered += OnEnemyHitPlayer;
            }
        }

        UpdateUI();
    }

    private void OnCoinCollected()
    {
        _coinsCollected++;
        UpdateUI();

        if (_coinsCollected >= _totalCoins)
        {
            _scoreLabel.Text = $"Coins: {_coinsCollected}/{_totalCoins} - YOU WIN!";
        }
    }

    private void OnDeathZoneBodyEntered(Node2D body)
    {
        if (body.IsInGroup("Player") && body is Player player)
        {
            player.Respawn();
        }
    }

    private void OnEnemyHitPlayer(Node2D body)
    {
        if (body.IsInGroup("Player") && body is Player player)
        {
            player.Respawn();
        }
    }

    private void UpdateUI()
    {
        _scoreLabel.Text = $"Coins: {_coinsCollected}/{_totalCoins}";
    }
}
