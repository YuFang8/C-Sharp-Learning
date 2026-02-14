# Lesson 23 Exercises

## Exercise 1: High Score Display

**Difficulty:** Easy

**Description:** Track the highest score achieved across multiple games (stored in memory, not saved to file).

**Requirements:**
1. After each game over, compare the current score to the high score.
2. If the current score is higher, update the high score.
3. Show the high score in the "Get Ready!" message at the start of each new game.
4. The high score persists between games but resets when the application is closed.

**Hints:**
- Use a `static` field so the value persists across scene reloads:
  ```csharp
  private static int _highScore = 0;
  ```
- In `GameOver()`, update the high score:
  ```csharp
  if (_score > _highScore)
  {
      _highScore = _score;
  }
  ```
- In `NewGame()`, modify the message:
  ```csharp
  if (_highScore > 0)
  {
      GetNode<HUD>("HUD").ShowMessage($"Get Ready!\nHigh Score: {_highScore}");
  }
  ```

**What You Will Learn:**
- The `static` keyword in C# -- a variable shared across all instances of a class
- String interpolation with `$""` syntax
- Persisting data in memory without file I/O
