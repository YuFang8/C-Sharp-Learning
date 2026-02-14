using Godot;

public partial class Game : Node2D
{
    [Export] public PackedScene PlayerScene;
    [Export] public PackedScene SlimeScene;
    [Export] public PackedScene SkeletonScene;
    [Export] public PackedScene GhostScene;
    [Export] public PackedScene BossScene;
    [Export] public PackedScene ItemScene;

    private TileMapLayer _tileMap;
    private DungeonData _dungeonData;
    private GameManager _gameManager;
    private DungeonGenerator _dungeonGenerator;
    private ItemDatabase _itemDatabase;
    private PlayerController _player;
    private HUDController _hud;
    private MinimapController _minimap;
    private RandomNumberGenerator _rng = new();

    public override void _Ready()
    {
        _rng.Randomize();
        _gameManager = GetNode<GameManager>("/root/GameManager");
        _dungeonGenerator = GetNode<DungeonGenerator>("/root/DungeonGenerator");
        _itemDatabase = GetNode<ItemDatabase>("/root/ItemDatabase");
        _tileMap = GetNode<TileMapLayer>("DungeonTileMap");
        _hud = GetNode<HUDController>("UILayer/HUD");
        _minimap = GetNode<MinimapController>("UILayer/Minimap");

        // Generate dungeon
        _dungeonData = _dungeonGenerator.Generate(_gameManager.CurrentFloor);

        // Render tiles
        RenderDungeon();

        // Spawn entities
        SpawnPlayer();
        SpawnEnemies();
        SpawnItems();

        // Initialize minimap
        _minimap.Initialize(_dungeonData);

        // Connect HUD
        _hud.UpdateFloor(_gameManager.CurrentFloor);

        // Set up inventory UI reference
        var inventoryUI = GetNode<InventoryUI>("UILayer/Inventory");
        inventoryUI.SetPlayer(_player);
    }

    public override void _Process(double delta)
    {
        // Update minimap with player position
        if (_player != null && IsInstanceValid(_player))
        {
            _minimap.UpdatePlayerPosition(_player.GlobalPosition);
        }
    }

    private void RenderDungeon()
    {
        for (int x = 0; x < _dungeonData.Width; x++)
        {
            for (int y = 0; y < _dungeonData.Height; y++)
            {
                Vector2I tileCoord = new Vector2I(x, y);
                int tileIndex = (int)_dungeonData.Tiles[x, y];
                _tileMap.SetCell(tileCoord, 0, new Vector2I(tileIndex, 0));
            }
        }
    }

    private void SpawnPlayer()
    {
        if (PlayerScene == null) return;

        _player = PlayerScene.Instantiate<PlayerController>();
        _player.Position = new Vector2(
            _dungeonData.PlayerSpawn.X * DungeonGenerator.TileSize
                + DungeonGenerator.TileSize / 2,
            _dungeonData.PlayerSpawn.Y * DungeonGenerator.TileSize
                + DungeonGenerator.TileSize / 2
        );
        AddChild(_player);

        // Camera
        var camera = new Camera2D();
        camera.Zoom = new Vector2(2, 2);
        camera.PositionSmoothingEnabled = true;
        camera.PositionSmoothingSpeed = 8.0f;
        _player.AddChild(camera);
        camera.MakeCurrent();

        // Connect player signals to HUD
        _player.HealthChanged += _hud.UpdateHP;
        _player.GoldChanged += _hud.UpdateGold;

        // Load saved stats if continuing
        var saveManager = GetNode<SaveManager>("/root/SaveManager");
        var saveData = saveManager.LoadGame();
        if (saveData != null && saveData.Floor == _gameManager.CurrentFloor)
        {
            var stats = new PlayerStats
            {
                MaxHP = saveData.MaxHP,
                CurrentHP = saveData.HP,
                Attack = saveData.Attack,
                Defense = saveData.Defense,
                Speed = saveData.Speed,
                Gold = saveData.Gold,
                Keys = saveData.Keys,
            };
            _player.LoadStats(stats);
        }
    }

    private void SpawnEnemies()
    {
        int floor = _gameManager.CurrentFloor;

        for (int i = 0; i < _dungeonData.EnemySpawns.Count; i++)
        {
            Vector2I tilePos = _dungeonData.EnemySpawns[i];
            Vector2 worldPos = new Vector2(
                tilePos.X * DungeonGenerator.TileSize + DungeonGenerator.TileSize / 2,
                tilePos.Y * DungeonGenerator.TileSize + DungeonGenerator.TileSize / 2
            );

            PackedScene enemyScene = ChooseEnemyType(floor);
            if (enemyScene == null) continue;

            var enemy = enemyScene.Instantiate<BaseEnemy>();
            enemy.Position = worldPos;
            enemy.ApplyDifficultyScaling(_gameManager.GetDifficultyMultiplier());
            AddChild(enemy);
        }

        // Boss on boss floors
        if (_gameManager.IsBossFloor() && BossScene != null
            && _dungeonData.Rooms.Count >= 2)
        {
            Room bossRoom = _dungeonData.Rooms[_dungeonData.Rooms.Count - 2];
            Vector2 bossPos = new Vector2(
                bossRoom.Center.X * DungeonGenerator.TileSize
                    + DungeonGenerator.TileSize / 2,
                bossRoom.Center.Y * DungeonGenerator.TileSize
                    + DungeonGenerator.TileSize / 2
            );

            var boss = BossScene.Instantiate<BaseEnemy>();
            boss.Position = bossPos;
            boss.ApplyDifficultyScaling(_gameManager.GetDifficultyMultiplier());
            AddChild(boss);
        }
    }

    private PackedScene ChooseEnemyType(int floor)
    {
        int roll = _rng.RandiRange(1, 100);

        if (floor < 3)
        {
            if (roll <= 70) return SlimeScene;
            return SkeletonScene;
        }
        else if (floor < 6)
        {
            if (roll <= 40) return SlimeScene;
            if (roll <= 75) return SkeletonScene;
            return GhostScene;
        }
        else
        {
            if (roll <= 20) return SlimeScene;
            if (roll <= 55) return SkeletonScene;
            return GhostScene;
        }
    }

    private void SpawnItems()
    {
        for (int i = 0; i < _dungeonData.ItemSpawns.Count; i++)
        {
            Vector2I tilePos = _dungeonData.ItemSpawns[i];
            Vector2 worldPos = new Vector2(
                tilePos.X * DungeonGenerator.TileSize + DungeonGenerator.TileSize / 2,
                tilePos.Y * DungeonGenerator.TileSize + DungeonGenerator.TileSize / 2
            );

            if (ItemScene == null) continue;

            var item = ItemScene.Instantiate<Item>();
            item.Position = worldPos;

            ItemData itemData = _itemDatabase.GetRandomItem();
            item.Initialize(itemData);

            AddChild(item);
        }
    }

    public bool IsOnStairs(int tileX, int tileY)
    {
        if (tileX >= 0 && tileX < _dungeonData.Width
            && tileY >= 0 && tileY < _dungeonData.Height)
        {
            return _dungeonData.Tiles[tileX, tileY] == DungeonData.TileType.Stairs;
        }
        return false;
    }

    public void OnStairsReached()
    {
        var saveManager = GetNode<SaveManager>("/root/SaveManager");
        saveManager.SaveGame(_player, _gameManager);
        _gameManager.DescendToNextFloor();
    }
}
