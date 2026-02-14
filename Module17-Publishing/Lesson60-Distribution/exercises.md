# Lesson 60 Exercises

## Exercise 1: Create an itch.io Game Page

**Difficulty:** Medium

**Description:** Create a complete, professional itch.io page for the Sky Dodge game (or any game you have built in this course).

**Requirements:**
1. Create an itch.io account if you do not have one.
2. Create a new project page with:
   - A descriptive title.
   - At least 3 screenshots.
   - A cover image (630x500).
   - A description with gameplay instructions.
   - Appropriate genre and tags.
3. Export the game for at least one platform (Windows or macOS).
4. Upload the build with the correct platform label.
5. Share the link.

**Deliverable:**
- The itch.io URL for your published game page.
- A short write-up of what you learned about the publishing process.

---

## Exercise 2: Add a High Score System

**Difficulty:** Medium

**Description:** Save and display the top 5 high scores with player initials.

**Requirements:**
1. When the game ends, check if the score qualifies for the top 5.
2. If it does, show an input for 3-character initials (e.g., "AAA").
3. Save high scores to a file that persists between sessions.
4. Display the high score table on the Game Over screen and the Title Screen.

**Hints:**
- Use a JSON file for high scores:
  ```csharp
  public class HighScoreEntry
  {
      public string Initials { get; set; }
      public int Score { get; set; }
  }
  ```
- Save with `FileAccess`:
  ```csharp
  using var file = FileAccess.Open("user://highscores.json", FileAccess.ModeFlags.Write);
  string json = JsonSerializer.Serialize(_highScores);
  file.StoreString(json);
  ```
- Sort scores descending and keep only the top 5.

---

## Exercise 3: Add Accessibility Features

**Difficulty:** Hard

**Description:** Add basic accessibility features to make your game more inclusive.

**Requirements:**
1. **Color blind mode**: Offer an option that changes obstacle colors to use patterns (stripes, dots) in addition to color, or uses a color-blind-friendly palette.
2. **Screen reader support**: Add `tooltip_text` to all buttons for screen reader compatibility.
3. **Key remapping hint**: Show current key bindings on the title screen.
4. **High contrast mode**: An option that increases contrast between game elements and the background.
5. Add these options to the Settings menu.

**Hints:**
- For color blind mode, add a secondary visual indicator (shape, pattern, or label) to each obstacle type:
  ```csharp
  if (_colorBlindMode)
  {
      // Add a letter label to obstacles: "F" for fast, "S" for slow
      var label = new Label();
      label.Text = obstacleType == ObstacleType.Fast ? "F" : "S";
      obstacle.AddChild(label);
  }
  ```
- For high contrast, adjust the background color and increase element sizes:
  ```csharp
  if (_highContrastMode)
  {
      _background.Color = Colors.Black;
      _player.GetNode<ColorRect>("Sprite").Color = Colors.White;
  }
  ```
