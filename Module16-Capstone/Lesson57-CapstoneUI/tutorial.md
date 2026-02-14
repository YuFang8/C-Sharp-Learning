# Lesson 57: Capstone UI

## Learning Objectives
- Build a HUD that displays HP bar, floor number, gold count, and key count
- Create an inventory screen with item list and "Use" buttons
- Implement a pixel-based minimap using Image and ImageTexture
- Build a title screen with New Game, Continue, and Quit buttons
- Create a death screen that displays run statistics
- Connect UI elements to game systems using signals

## Content

### HUD Controller

The HUD displays essential information at the top of the screen:

```csharp
using Godot;

public partial class HUDController : CanvasLayer
{
    private Label _hpLabel;
    private ProgressBar _hpBar;
    private Label _floorLabel;
    private Label _goldLabel;
    private Label _keysLabel;

    private GameManager _gameManager;

    public override void _Ready()
    {
        _hpLabel = GetNode<Label>("TopBar/HPLabel");
        _hpBar = GetNode<ProgressBar>("TopBar/HPBar");
        _floorLabel = GetNode<Label>("TopBar/FloorLabel");
        _goldLabel = GetNode<Label>("TopBar/GoldLabel");
        _keysLabel = GetNode<Label>("TopBar/KeysLabel");

        _gameManager = GetNode<GameManager>("/root/GameManager");
        _floorLabel.Text = "Floor: " + _gameManager.CurrentFloor;
    }

    public void UpdateHP(int current, int max)
    {
        _hpLabel.Text = "HP: " + current + "/" + max;
        _hpBar.MaxValue = max;
        _hpBar.Value = current;

        // Change color based on HP percentage
        float percentage = (float)current / max;
        if (percentage > 0.5f)
            _hpBar.Modulate = new Color(0.2f, 0.8f, 0.2f);
        else if (percentage > 0.25f)
            _hpBar.Modulate = new Color(0.9f, 0.9f, 0.2f);
        else
            _hpBar.Modulate = new Color(0.9f, 0.2f, 0.2f);
    }

    public void UpdateGold(int gold)
    {
        _goldLabel.Text = "Gold: " + gold;
    }

    public void UpdateKeys(int keys)
    {
        _keysLabel.Text = "Keys: " + keys;
    }

    public void UpdateFloor(int floor)
    {
        _floorLabel.Text = "Floor: " + floor;
    }
}
```

The HP bar changes color based on the player's health percentage: green above 50%, yellow between 25-50%, red below 25%.

---

### Inventory UI

The inventory screen shows items in a vertical list with "Use" buttons:

```csharp
using Godot;

public partial class InventoryUI : Control
{
    private bool _isVisible = false;
    private VBoxContainer _slotContainer;
    private PlayerController _player;

    public override void _Ready()
    {
        _slotContainer = GetNode<VBoxContainer>("Panel/SlotContainer");
        Visible = false;
    }

    public void Toggle()
    {
        _isVisible = !_isVisible;
        Visible = _isVisible;

        if (_isVisible)
        {
            RefreshDisplay();
        }
    }

    public void SetPlayer(PlayerController player)
    {
        _player = player;
    }

    public void RefreshDisplay()
    {
        foreach (Node child in _slotContainer.GetChildren())
        {
            child.QueueFree();
        }

        if (_player == null) return;

        ItemData[] slots = _player.Inventory.GetAllSlots();

        for (int i = 0; i < slots.Length; i++)
        {
            var slotUI = new HBoxContainer();

            var slotLabel = new Label();
            slotLabel.CustomMinimumSize = new Vector2(150, 30);

            if (slots[i] != null)
            {
                slotLabel.Text = (i + 1) + ". " + slots[i].Name;
                slotLabel.AddThemeColorOverride("font_color", slots[i].DisplayColor);

                var useButton = new Button();
                useButton.Text = "Use";
                int slotIndex = i; // Capture for closure
                useButton.Pressed += () =>
                {
                    _player.UseItem(slotIndex);
                    RefreshDisplay();
                };
                slotUI.AddChild(slotLabel);
                slotUI.AddChild(useButton);
            }
            else
            {
                slotLabel.Text = (i + 1) + ". [Empty]";
                slotLabel.AddThemeColorOverride("font_color", new Color(0.5f, 0.5f, 0.5f));
                slotUI.AddChild(slotLabel);
            }

            _slotContainer.AddChild(slotUI);
        }
    }
}
```

---

### Minimap Controller

The minimap renders the dungeon layout as a small image in the corner, with color-coded tiles:

```csharp
using Godot;

public partial class MinimapController : Control
{
    private DungeonData _dungeonData;
    private Image _mapImage;
    private ImageTexture _mapTexture;
    private TextureRect _textureRect;

    private static readonly Color WallColor = new Color(0.15f, 0.15f, 0.2f);
    private static readonly Color FloorColor = new Color(0.4f, 0.4f, 0.5f);
    private static readonly Color StairsColor = new Color(0, 1, 1);
    private static readonly Color PlayerColor = new Color(0.2f, 0.7f, 1.0f);
    private static readonly Color DoorColor = new Color(0.6f, 0.4f, 0.2f);

    public void Initialize(DungeonData data)
    {
        _dungeonData = data;
        CreateMinimapImage();
    }

    private void CreateMinimapImage()
    {
        if (_dungeonData == null) return;

        _mapImage = Image.CreateEmpty(_dungeonData.Width, _dungeonData.Height,
                                       false, Image.Format.Rgba8);

        for (int x = 0; x < _dungeonData.Width; x++)
        {
            for (int y = 0; y < _dungeonData.Height; y++)
            {
                Color color = _dungeonData.Tiles[x, y] switch
                {
                    DungeonData.TileType.Wall => WallColor,
                    DungeonData.TileType.Floor => FloorColor,
                    DungeonData.TileType.Door => DoorColor,
                    DungeonData.TileType.LockedDoor => new Color(0.8f, 0.2f, 0.2f),
                    DungeonData.TileType.Stairs => StairsColor,
                    _ => WallColor,
                };

                _mapImage.SetPixel(x, y, color);
            }
        }

        _mapTexture = ImageTexture.CreateFromImage(_mapImage);
        _textureRect.Texture = _mapTexture;
    }

    public void UpdatePlayerPosition(Vector2 worldPos)
    {
        if (_dungeonData == null || _mapImage == null) return;

        CreateMinimapImage();

        int px = (int)(worldPos.X / DungeonGenerator.TileSize);
        int py = (int)(worldPos.Y / DungeonGenerator.TileSize);

        if (px >= 0 && px < _dungeonData.Width &&
            py >= 0 && py < _dungeonData.Height)
        {
            // Draw a 3x3 player dot
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = px + dx;
                    int ny = py + dy;
                    if (nx >= 0 && nx < _dungeonData.Width &&
                        ny >= 0 && ny < _dungeonData.Height)
                    {
                        _mapImage.SetPixel(nx, ny, PlayerColor);
                    }
                }
            }

            _mapTexture.Update(_mapImage);
        }
    }
}
```

The minimap creates an `Image` pixel-by-pixel from the dungeon data, converts it to an `ImageTexture`, and displays it in a `TextureRect`. The player position is shown as a 3x3 colored dot.

---

### Title Screen

```csharp
using Godot;

public partial class TitleScreen : Control
{
    private Button _newGameButton;
    private Button _continueButton;
    private Button _quitButton;

    public override void _Ready()
    {
        _newGameButton = GetNode<Button>("VBoxContainer/NewGameButton");
        _continueButton = GetNode<Button>("VBoxContainer/ContinueButton");
        _quitButton = GetNode<Button>("VBoxContainer/QuitButton");

        _newGameButton.Pressed += OnNewGamePressed;
        _continueButton.Pressed += OnContinuePressed;
        _quitButton.Pressed += OnQuitPressed;

        // Show/hide continue button based on save file
        var saveManager = GetNode<SaveManager>("/root/SaveManager");
        _continueButton.Visible = saveManager.HasSaveFile();
    }

    private void OnNewGamePressed()
    {
        var saveManager = GetNode<SaveManager>("/root/SaveManager");
        saveManager.DeleteSave();

        var gameManager = GetNode<GameManager>("/root/GameManager");
        gameManager.StartNewGame();
    }

    private void OnContinuePressed()
    {
        var saveManager = GetNode<SaveManager>("/root/SaveManager");
        var saveData = saveManager.LoadGame();

        if (saveData != null)
        {
            var gameManager = GetNode<GameManager>("/root/GameManager");
            gameManager.StartNewGame();
        }
    }

    private void OnQuitPressed()
    {
        GetTree().Quit();
    }
}
```

---

### Death Screen

```csharp
using Godot;

public partial class DeathScreen : Control
{
    public override void _Ready()
    {
        var gameManager = GetNode<GameManager>("/root/GameManager");

        GetNode<Label>("VBoxContainer/TitleLabel").Text = "YOU HAVE FALLEN";
        GetNode<Label>("VBoxContainer/FloorLabel").Text =
            "Reached Floor: " + gameManager.CurrentFloor;
        GetNode<Label>("VBoxContainer/KillsLabel").Text =
            "Enemies Defeated: " + gameManager.EnemiesKilled;
        GetNode<Label>("VBoxContainer/GoldLabel").Text =
            "Gold Collected: " + gameManager.GoldCollected;

        // Delete save on death (permadeath)
        var saveManager = GetNode<SaveManager>("/root/SaveManager");
        saveManager.DeleteSave();

        GetNode<Button>("VBoxContainer/NewGameButton").Pressed += () =>
            gameManager.StartNewGame();
        GetNode<Button>("VBoxContainer/QuitButton").Pressed += () =>
            gameManager.ReturnToTitle();
    }
}
```

The death screen displays the player's run statistics: floor reached, enemies defeated, and gold collected. It also implements permadeath by deleting the save file.

---

### Scene Node Trees

**Player.tscn:**
```
Player (CharacterBody2D) [Group: "Player"]
  +-- CollisionShape2D         -- RectangleShape2D 24x24
  +-- Sprite (ColorRect)       -- 24x24, blue Color(0.2, 0.7, 1, 1)
```

**Enemy Scenes** (Slime, Skeleton, Ghost, Boss) follow the same pattern:
```
EnemyName (CharacterBody2D) [Group: "Enemies"]
  +-- CollisionShape2D         -- RectangleShape2D (size varies)
  +-- Sprite (ColorRect)       -- (size and color vary by type)
```

**Item.tscn:**
```
Item (Area2D) [Group: "Interactable"]
  +-- CollisionShape2D         -- RectangleShape2D 16x16
  +-- Sprite (ColorRect)       -- 16x16 (color set by ItemData)
  +-- NameLabel (Label)        -- Below the item, shows name
```

## Summary
- The **HUD** displays HP bar (color-coded by health percentage), floor number, gold, and keys.
- The **Inventory UI** dynamically creates item rows with "Use" buttons that consume items and refresh the display.
- The **Minimap** renders the dungeon as a pixel-based image with color-coded tile types and a player position marker.
- The **Title Screen** offers New Game (deletes save), Continue (loads save), and Quit.
- The **Death Screen** shows run statistics and implements permadeath by deleting the save.
- All UI elements connect to game systems through signals and direct references to autoload managers.

## Next Steps
In the final lesson, you will add polish and game feel: screen shake, damage numbers, visual feedback, particles, and audio guidance.
