# Lesson 29 Exercises

## Exercise 1: Score Multiplier

**Difficulty:** Medium

**Description:** Add a score multiplier that increases when killing enemies quickly and decays over time.

**Requirements:**
1. Start with a multiplier of 1x.
2. When the player kills an enemy within 2 seconds of the last kill, the multiplier increases by 0.5x (up to a maximum of 5x).
3. If more than 3 seconds pass without a kill, the multiplier resets to 1x.
4. The score gained from each kill is `scoreValue * multiplier`.
5. Display the current multiplier on screen (e.g., "x2.5").
6. The multiplier text changes color based on its value:
   - 1x: white
   - 2x-3x: yellow
   - 3.5x-5x: red

**Hints:**
- Add variables to GameManager:
  ```csharp
  private float _scoreMultiplier = 1.0f;
  private float _maxMultiplier = 5.0f;
  private float _timeSinceLastKill = 0.0f;
  private float _comboWindow = 2.0f;     // seconds to increase multiplier
  private float _comboDecayTime = 3.0f;  // seconds before multiplier resets
  ```
- Track time since last kill in `_Process`:
  ```csharp
  _timeSinceLastKill += (float)delta;
  if (_timeSinceLastKill > _comboDecayTime && _scoreMultiplier > 1.0f)
  {
      _scoreMultiplier = 1.0f;
      UpdateMultiplierUI();
  }
  ```
- In `OnEnemyDied`, update the multiplier:
  ```csharp
  if (_timeSinceLastKill <= _comboWindow)
  {
      _scoreMultiplier = Mathf.Min(_scoreMultiplier + 0.5f, _maxMultiplier);
  }
  _timeSinceLastKill = 0.0f;
  _score += (int)(scoreValue * _scoreMultiplier);
  ```
- Add a `MultiplierLabel` to the UI:
  ```csharp
  private void UpdateMultiplierUI()
  {
      var label = GetNode<Label>("UI/MultiplierLabel");
      label.Text = $"x{_scoreMultiplier:F1}";

      if (_scoreMultiplier >= 3.5f)
          label.AddThemeColorOverride("font_color", new Color(1, 0.2f, 0.2f));
      else if (_scoreMultiplier >= 2.0f)
          label.AddThemeColorOverride("font_color", new Color(1, 1, 0.2f));
      else
          label.AddThemeColorOverride("font_color", new Color(1, 1, 1));
  }
  ```

**What You Will Learn:**
- Combo/multiplier systems for rewarding skilled play
- Time tracking with delta accumulation
- Dynamic UI color changes using theme overrides
- Float formatting with `$"{value:F1}"` (one decimal place)
