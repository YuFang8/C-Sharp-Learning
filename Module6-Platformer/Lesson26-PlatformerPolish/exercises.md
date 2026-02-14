# Lesson 26 Exercises

## Exercise 1: Level Complete Trigger

**Difficulty:** Easy

**Description:** When all coins are collected, display a "Level Complete!" message and disable player input.

**Requirements:**
1. Track the total number of coins and how many have been collected.
2. When `_coinsCollected >= _totalCoins`, show a "Level Complete!" message.
3. The message should be a large, centered label.
4. Optionally, freeze the player so they cannot move after winning.

**Hints:**
- The base GameManager already counts `_totalCoins` and `_coinsCollected`. Add a win check in `OnCoinCollected`:
  ```csharp
  if (_coinsCollected >= _totalCoins)
  {
      ShowLevelComplete();
  }
  ```
- Create a `Label` node in the UI CanvasLayer called `WinLabel`:
  - Center it on screen.
  - Set font size to 48.
  - Start with `Visible = false`.
- In `ShowLevelComplete()`:
  ```csharp
  private void ShowLevelComplete()
  {
      var winLabel = GetNode<Label>("UI/WinLabel");
      winLabel.Text = "Level Complete!";
      winLabel.Show();

      // Freeze the player
      _player.SetPhysicsProcess(false);
  }
  ```
- `SetPhysicsProcess(false)` disables the `_PhysicsProcess` method on the player, effectively freezing them.

**What You Will Learn:**
- Win condition detection
- Enabling/disabling node processing at runtime
- UI feedback for game state changes
