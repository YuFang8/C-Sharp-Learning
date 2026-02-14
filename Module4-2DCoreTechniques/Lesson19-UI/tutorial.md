# Lesson 19: UI System

## Overview

Every game needs a user interface: health bars, score displays, menus, and HUDs.
Godot has a powerful UI system built on **Control** nodes. In this lesson, you will
learn how to create UI elements, connect them to game logic, and build a working
pause menu.

---

## 19.1 CanvasLayer for UI

UI elements need to stay on screen regardless of where the camera is or how the
game world moves. This is what **CanvasLayer** does.

### What Is CanvasLayer?

CanvasLayer creates a separate rendering layer. Nodes inside a CanvasLayer are
drawn independently from the main game world. This means:

- UI stays fixed on screen even if the camera scrolls
- UI is always drawn on top of game elements
- UI positioning uses screen coordinates, not world coordinates

### Typical Scene Structure

```
Main (Node2D)
  +-- Player (CharacterBody2D)
  +-- Enemies...
  +-- GameUI (CanvasLayer)         <- UI layer
        +-- HealthBar (ProgressBar)
        +-- ScoreLabel (Label)
        +-- PauseMenu (Control)    <- hidden by default
```

---

## 19.2 Common Control Nodes

All UI elements in Godot inherit from the **Control** base class. Here are the most
commonly used ones:

### Label

Displays text. The simplest UI element.

```csharp
var label = GetNode<Label>("ScoreLabel");
label.Text = "Score: 100";

// Styling
label.AddThemeColorOverride("font_color", new Color(1, 1, 0));  // Yellow text
label.AddThemeFontSizeOverride("font_size", 24);
```

### Button

A clickable button that emits a `Pressed` signal.

```csharp
var button = GetNode<Button>("StartButton");
button.Pressed += OnStartButtonPressed;

private void OnStartButtonPressed()
{
    GD.Print("Start button clicked!");
}
```

### ProgressBar

A horizontal bar that shows a value within a range. Perfect for health bars.

```csharp
var healthBar = GetNode<ProgressBar>("HealthBar");
healthBar.MinValue = 0;
healthBar.MaxValue = 100;
healthBar.Value = 75;  // 75% full

// Update it when health changes
public void UpdateHealth(int health)
{
    healthBar.Value = health;
}
```

### TextureRect

Displays an image in UI space. Used for icons, portraits, and backgrounds.

```csharp
var icon = GetNode<TextureRect>("ItemIcon");
icon.Texture = GD.Load<Texture2D>("res://assets/sword_icon.png");
```

### Container Nodes

Containers automatically arrange their children:

| Container | Layout |
|-----------|--------|
| **HBoxContainer** | Children arranged horizontally |
| **VBoxContainer** | Children arranged vertically |
| **MarginContainer** | Adds margins around a single child |
| **GridContainer** | Children arranged in a grid |
| **CenterContainer** | Centers a single child |

Example: a horizontal health bar with a label

```
HBoxContainer
  +-- Label ("HP:")
  +-- ProgressBar
```

---

## 19.3 Anchors and Margins

### Anchors

Anchors determine where a Control node is positioned relative to its parent. They
are defined as normalized values (0.0 to 1.0):

| Anchor Preset | Position |
|---------------|----------|
| Top Left | (0, 0) |
| Top Right | (1, 0) |
| Bottom Left | (0, 1) |
| Bottom Right | (1, 1) |
| Center | (0.5, 0.5) |
| Full Rect | Stretches to fill parent |

### Setting Anchors in the Editor

1. Select a Control node
2. In the Inspector, look for **Layout > Anchors Preset**
3. Choose a preset, or manually set Anchor Left/Top/Right/Bottom

### Setting Anchors in Code

```csharp
// Position a label in the top-right corner
var label = GetNode<Label>("ScoreLabel");
label.AnchorLeft = 1.0f;
label.AnchorTop = 0.0f;
label.AnchorRight = 1.0f;
label.AnchorBottom = 0.0f;
label.OffsetLeft = -200;  // 200px from the right edge
label.OffsetTop = 10;
```

### Practical Tip

For most cases, use the **Layout** menu in the 2D toolbar (when a Control node is
selected) to quickly set anchor presets. The most common ones:

- **Top Left**: Score, health bar
- **Top Right**: Timer, mini-map
- **Bottom Center**: Action bar, ability cooldowns
- **Center**: Pause menu, dialog boxes
- **Full Rect**: Background panels, full-screen menus

---

## 19.4 Connecting Button Signals

Buttons are the primary interactive UI element. Here is how to connect them:

### Method 1: C# Event (Recommended)

```csharp
public override void _Ready()
{
    var playButton = GetNode<Button>("PlayButton");
    playButton.Pressed += OnPlayButtonPressed;

    var quitButton = GetNode<Button>("QuitButton");
    quitButton.Pressed += OnQuitButtonPressed;
}

private void OnPlayButtonPressed()
{
    GD.Print("Play!");
    GetTree().ChangeSceneToFile("res://scenes/Game.tscn");
}

private void OnQuitButtonPressed()
{
    GD.Print("Quit!");
    GetTree().Quit();
}
```

### Method 2: Connect in Editor

1. Select the Button node
2. Click the **Node** tab (top right)
3. Double-click the `pressed()` signal
4. Choose the target node and method name
5. Click **Connect**

The code approach is preferred because it is easier to track and refactor.

---

## 19.5 Updating UI from Game Logic

The key challenge with UI is connecting it to your game state. Here are two patterns:

### Pattern 1: Direct Reference

The UI script gets a reference to the game node and reads its state:

```csharp
public partial class GameUI : CanvasLayer
{
    private ProgressBar _healthBar;
    private Label _scoreLabel;
    private Player _player;

    public override void _Ready()
    {
        _healthBar = GetNode<ProgressBar>("Control/HealthBar");
        _scoreLabel = GetNode<Label>("Control/ScoreLabel");
        _player = GetTree().GetFirstNodeInGroup("player") as Player;
    }

    public override void _Process(double delta)
    {
        // Poll player health every frame
        if (_player != null)
        {
            _healthBar.Value = _player.Health;
        }
    }
}
```

### Pattern 2: Signal-Based (Recommended)

The game node emits a signal when state changes, and the UI listens:

```csharp
// Player.cs
[Signal]
public delegate void HealthChangedEventHandler(int newHealth);

public void TakeDamage(int damage)
{
    Health -= damage;
    EmitSignal(SignalName.HealthChanged, Health);
}

// GameUI.cs
public override void _Ready()
{
    _healthBar = GetNode<ProgressBar>("Control/HealthBar");
    var player = GetTree().GetFirstNodeInGroup("player");
    if (player != null)
    {
        player.Connect("HealthChanged", new Callable(this, nameof(OnHealthChanged)));
    }
}

private void OnHealthChanged(int newHealth)
{
    _healthBar.Value = newHealth;
}
```

The signal-based approach is better because:
- The UI only updates when something actually changes (not every frame)
- The Player does not need to know about the UI
- It is easier to add more listeners (e.g., a sound effect on damage)

---

## 19.6 Pause Menu

A pause menu is a fundamental game feature. Here is how to implement one in Godot.

### How GetTree().Paused Works

Setting `GetTree().Paused = true` stops all nodes from processing. However, nodes
with `ProcessMode = ProcessModeEnum.Always` continue to run even when paused.

The pause menu itself must keep running when the game is paused (so the player can
click "Resume"). This is why we set its ProcessMode to Always.

### Process Mode Options

| Mode | When Paused | When Unpaused |
|------|------------|---------------|
| `Inherit` | Follows parent's mode | Processes normally |
| `Pausable` (default) | Stops processing | Processes normally |
| `WhenPaused` | Processes normally | Stops processing |
| `Always` | Processes normally | Processes normally |
| `Disabled` | Stops processing | Stops processing |

### Implementation

```csharp
using Godot;

public partial class GameUI : CanvasLayer
{
    private Control _pausePanel;
    private ProgressBar _healthBar;
    private Label _scoreLabel;
    private int _score = 0;

    public override void _Ready()
    {
        _healthBar = GetNode<ProgressBar>("HUD/HealthBar");
        _scoreLabel = GetNode<Label>("HUD/ScoreLabel");
        _pausePanel = GetNode<Control>("PausePanel");

        // Hide pause menu initially
        _pausePanel.Visible = false;

        // IMPORTANT: This node must process even when the tree is paused
        ProcessMode = ProcessModeEnum.Always;

        // Connect buttons
        var resumeButton = GetNode<Button>("PausePanel/VBox/ResumeButton");
        var quitButton = GetNode<Button>("PausePanel/VBox/QuitButton");
        resumeButton.Pressed += OnResumePressed;
        quitButton.Pressed += OnQuitPressed;

        // Connect to player health signal
        var player = GetTree().GetFirstNodeInGroup("player");
        if (player != null)
        {
            player.Connect("HealthChanged", new Callable(this, nameof(OnHealthChanged)));
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("pause"))
        {
            TogglePause();
        }
    }

    private void TogglePause()
    {
        bool isPaused = !GetTree().Paused;
        GetTree().Paused = isPaused;
        _pausePanel.Visible = isPaused;
    }

    private void OnResumePressed()
    {
        TogglePause();
    }

    private void OnQuitPressed()
    {
        GetTree().Paused = false;
        GetTree().Quit();
    }

    private void OnHealthChanged(int newHealth)
    {
        _healthBar.Value = newHealth;
    }

    public void AddScore(int amount)
    {
        _score += amount;
        _scoreLabel.Text = $"Score: {_score}";
    }
}
```

### Scene Structure for Pause Menu

```
GameUI (CanvasLayer)
  +-- HUD (Control)
  |     +-- HealthBar (ProgressBar)
  |     +-- ScoreLabel (Label)
  +-- PausePanel (Control)       <- centered on screen, hidden by default
        +-- ColorRect            <- semi-transparent dark background
        +-- VBox (VBoxContainer)
              +-- PausedLabel (Label) "PAUSED"
              +-- ResumeButton (Button) "Resume"
              +-- QuitButton (Button) "Quit"
```

---

## 19.7 Theming UI Elements

You can customize the appearance of Control nodes:

### Per-Node Overrides

```csharp
// Change font color
label.AddThemeColorOverride("font_color", Colors.Yellow);

// Change font size
label.AddThemeFontSizeOverride("font_size", 32);

// Change a button's style
var styleBox = new StyleBoxFlat();
styleBox.BgColor = new Color(0.2f, 0.2f, 0.8f);
styleBox.CornerRadiusTopLeft = 8;
styleBox.CornerRadiusTopRight = 8;
styleBox.CornerRadiusBottomLeft = 8;
styleBox.CornerRadiusBottomRight = 8;
button.AddThemeStyleboxOverride("normal", styleBox);
```

### Theme Resources

For consistent styling across all UI elements, create a **Theme** resource:

1. Create a new Theme resource in the FileSystem
2. Assign it to the root Control node's Theme property
3. Customize colors, fonts, and styles in the Theme editor
4. All child Control nodes inherit the theme

---

## Summary

Key takeaways:

1. **CanvasLayer** keeps UI fixed on screen, independent of the game camera
2. **Control** nodes (Label, Button, ProgressBar) are the building blocks of UI
3. **Anchors** position UI relative to the screen edges (top-left, center, etc.)
4. **Containers** automatically arrange child controls (HBox, VBox, Grid)
5. Connect **Button.Pressed** signals to handler methods for interactivity
6. Use **signals** to update UI when game state changes (not polling every frame)
7. **GetTree().Paused** stops all nodes except those with `ProcessMode = Always`
8. The pause menu node must have `ProcessMode = Always` to remain interactive

Next up: Lesson 20 -- Audio.
