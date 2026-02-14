# Lesson 23: Dodge Game -- HUD, Polish, and Final Integration

## Learning Objectives
- Create a HUD using CanvasLayer for score display, messages, and start button
- Use Button signals and Label nodes for UI interaction
- Connect all game components through signals for a complete game loop
- Test and troubleshoot a complete Godot game project
- Understand the role of CanvasLayer in separating UI from game world rendering

## Content

In this final Dodge Game lesson, you will create the HUD (Heads-Up Display) overlay, connect all the pieces together, and test the complete game. You will also learn about CanvasLayer and how UI elements are managed separately from the game world.

---

### Step 8: Create the HUD Scene

The HUD (Heads-Up Display) shows the score, messages, and a start button.

1. Create a new scene with a **CanvasLayer** root. Rename to `HUD`.
   - CanvasLayer draws on top of everything, perfect for UI.
2. Add a **Label** child. Rename to `ScoreLabel`.
   - Anchor it to top-center of the screen.
   - Set **Theme Overrides > Font Sizes > Font Size** to `32`.
   - Set **Horizontal Alignment** to `Center`.
   - Set **Text** to `0`.
   - Position: `offset_left=-50, offset_top=20, offset_right=50, offset_bottom=60`.
3. Add another **Label**. Rename to `MessageLabel`.
   - Anchor to center area.
   - Set font size to `48`.
   - Set **Horizontal Alignment** to `Center`.
   - Set **Text** to `Dodge the Creeps!`.
   - Position: `offset_left=-200, offset_top=200, offset_right=200, offset_bottom=260`.
4. Add a **Button** child. Rename to `StartButton`.
   - Anchor to bottom-center.
   - Set font size to `24`.
   - Set **Text** to `Start`.
   - Position: `offset_left=-100, offset_top=-120, offset_right=100, offset_bottom=-80` (relative to bottom anchor).
5. Add a **Timer** child. Rename to `MessageTimer`.
   - Set **Wait Time** to `2.0`.
   - Set **One Shot** to `true`.
6. Save as `res://scenes/HUD.tscn`.

Scene tree:
```
HUD (CanvasLayer)
  +-- ScoreLabel (Label)
  +-- MessageLabel (Label)
  +-- StartButton (Button)
  +-- MessageTimer (Timer)
```

---

### Step 9: HUD Script

1. Attach a script to the HUD node, save as `res://scripts/HUD.cs`.
2. Replace contents with:

```csharp
using Godot;

public partial class HUD : CanvasLayer
{
    [Signal]
    public delegate void StartGameEventHandler();

    private Label _scoreLabel;
    private Label _messageLabel;
    private Button _startButton;
    private Timer _messageTimer;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("ScoreLabel");
        _messageLabel = GetNode<Label>("MessageLabel");
        _startButton = GetNode<Button>("StartButton");
        _messageTimer = GetNode<Timer>("MessageTimer");
        _startButton.Pressed += OnStartButtonPressed;
        _messageTimer.Timeout += OnMessageTimerTimeout;
    }

    public void UpdateScore(int score)
    {
        _scoreLabel.Text = score.ToString();
    }

    public void ShowMessage(string text)
    {
        _messageLabel.Text = text;
        _messageLabel.Show();
        _messageTimer.Start();
    }

    public void ShowGameOver()
    {
        ShowMessage("Game Over");
        GetTree().CreateTimer(2.0).Timeout += () => _startButton.Show();
    }

    private void OnStartButtonPressed()
    {
        _startButton.Hide();
        EmitSignal(SignalName.StartGame);
    }

    private void OnMessageTimerTimeout()
    {
        _messageLabel.Hide();
    }
}
```

### Key Concepts Explained

**`CanvasLayer`**
CanvasLayer renders its children on a separate drawing layer from the game world. This means the HUD stays fixed on screen even if you add a camera later.

**`Pressed` signal**
The Button node emits `Pressed` when clicked. We connect it to our handler method using `+=`.

**`GetTree().CreateTimer(2.0).Timeout`**
This creates a one-shot timer that fires after 2 seconds. We use a lambda expression `() => _startButton.Show()` to show the start button after the "Game Over" message has been displayed.

**`EmitSignal(SignalName.StartGame)`**
This fires the custom `StartGame` signal. The Main script listens for this signal to start a new game.

---

### Step 10: Connect Everything and Test

#### Assign the Enemy Scene

1. Open `Main.tscn` in the editor.
2. Select the Main root node.
3. In the Inspector, find the **Enemy Scene** export property.
4. Drag `Enemy.tscn` from the FileSystem panel into this slot (or click the dropdown and select it).

#### Set the Main Scene

1. Go to **Project > Project Settings > Application > Run**.
2. Set **Main Scene** to `res://scenes/Main.tscn`.

#### Test the Game

1. Press **F5** (or the Play button) to run the game.
2. You should see:
   - A dark background with the message "Dodge the Creeps!" and a "Start" button.
   - Click Start -- the player appears and "Get Ready!" shows briefly.
   - After 2 seconds, enemies start spawning from screen edges.
   - Use WASD or arrow keys to dodge the red squares.
   - Your score increases every second.
   - If an enemy touches you, the game ends and "Game Over" appears.
   - After 2 seconds, the Start button reappears.

#### Troubleshooting

| Problem | Solution |
|---------|----------|
| Player does not move | Check that input actions are correctly named in Project Settings (move_left, etc.) |
| Enemies do not spawn | Make sure EnemyScene is assigned in the Main node Inspector |
| No collision detected | Verify the Player's collision monitoring is enabled and Enemy is a RigidBody2D |
| Score does not increase | Check that ScoreTimer is connected to OnScoreTimerTimeout |
| Build errors | Make sure all scripts reference the correct node names matching your scene tree |

---

### Summary of C# Concepts Used

| Concept | Where Used | Description |
|---------|-----------|-------------|
| Custom signals | Player.cs, HUD.cs | Communicate events between nodes without tight coupling |
| `[Export]` properties | Player.cs, Main.cs | Expose variables to the Godot Inspector |
| `Input.GetVector()` | Player.cs | Combine 4 directional inputs into one Vector2 |
| `Mathf.Clamp()` | Player.cs | Restrict a value within a range |
| `SetDeferred()` | Player.cs | Safely change physics properties during callbacks |
| Lambda expressions | HUD.cs | Inline anonymous functions for signal handlers |
| `PackedScene.Instantiate()` | Main.cs | Create node instances from a scene template |
| `GetTree().CallGroup()` | Main.cs | Call a method on all nodes in a group |
| Signal connection with `+=` | All scripts | C# event syntax for connecting Godot signals |
| `QueueFree()` | Enemy.cs | Safely delete a node at end of frame |

---

### Complete File List

```
project/
  project.godot          -- Project configuration (480x720, input mappings)
  DodgeGame.csproj       -- C# project file
  scenes/
    Main.tscn            -- Main game scene (root)
    Player.tscn          -- Player scene (Area2D + blue square)
    Enemy.tscn           -- Enemy scene (RigidBody2D + red square)
    HUD.tscn             -- UI overlay (score, messages, start button)
  scripts/
    Main.cs              -- Game flow: spawning, scoring, game over
    Player.cs            -- 4-direction movement, collision detection
    Enemy.cs             -- Auto-delete when off screen
    HUD.cs               -- Score display, messages, start button
```

---

## Summary
- The HUD uses CanvasLayer to render UI elements on a separate layer from the game world.
- Button signals and lambda expressions provide clean, concise UI interaction handling.
- `GetTree().CreateTimer()` creates one-shot timers for delayed actions without adding Timer nodes.
- The full Dodge Game is now complete: player movement, enemy spawning, scoring, and game over flow all connected through Godot's signal system.

## Next Steps
You have completed the Dodge Game. In Module 6, you will build a side-scrolling platformer with gravity, jumping, collectible coins, and patrol enemies -- introducing CharacterBody2D and StaticBody2D for platformer physics.
