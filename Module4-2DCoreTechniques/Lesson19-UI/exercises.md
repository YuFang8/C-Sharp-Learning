# Lesson 19: Exercises

## Exercise 1: Game Over Screen

Add a game over screen that appears when the player's health reaches zero.
Include a "Retry" button that restarts the game.

**Requirements:**
- When health reaches 0, show a "Game Over" panel in the center of the screen
- The panel should have:
  - A "GAME OVER" title label
  - A "Retry" button that restarts the current scene
  - A "Quit" button that closes the application
- The game should be paused when the game over screen is visible
- Clicking "Retry" should unpause, hide the panel, and reload the scene

**Hints:**
- Create a new Control node called "GameOverPanel" under the CanvasLayer
- Hide it by default: `_gameOverPanel.Visible = false`
- Connect to the Player's "Died" signal (or check when health reaches 0)
- Restart the scene:
  ```csharp
  GetTree().Paused = false;
  GetTree().ReloadCurrentScene();
  ```
- Quit the game: `GetTree().Quit();`

**Expected behavior:**
- Player loses all health (e.g., by entering a danger zone multiple times)
- "GAME OVER" panel appears centered on screen
- Game pauses (nothing moves in the background)
- Click "Retry": game restarts from the beginning
- Click "Quit": application closes

---

## Exercise 2: Start Menu

Create a simple start menu with "Play" and "Quit" buttons. The game should begin
at this menu, not at the gameplay scene.

**Requirements:**
- Create a new scene: `res://scenes/MainMenu.tscn`
- The menu should have:
  - A title label with the game name (e.g., "My Awesome Game")
  - A "Play" button that loads the gameplay scene
  - A "Quit" button that exits the application
- Set the main menu scene as the project's main scene in project.godot

**Hints:**
- The root node can be a **Control** with the "Full Rect" anchor preset
- Use a **VBoxContainer** centered on the screen to stack the title and buttons
- Load the game scene:
  ```csharp
  GetTree().ChangeSceneToFile("res://scenes/Game.tscn");
  ```
- For nice centering, use a **CenterContainer** as the root, or set the VBox anchors
  to center
- Style the title: `label.AddThemeFontSizeOverride("font_size", 48);`

**Expected behavior:**
- Game launches and shows the main menu
- Click "Play": transitions to the gameplay scene
- Click "Quit": application closes
- The menu looks clean and centered
