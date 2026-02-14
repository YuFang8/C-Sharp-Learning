# Lesson 22 Exercises

## Exercise 1: Difficulty Scaling

**Difficulty:** Easy

**Description:** Make the game progressively harder by spawning enemies faster as the player's score increases.

**Requirements:**
1. Start with the base enemy spawn interval of 0.5 seconds.
2. Every time the score increases by 1, reduce the spawn interval by 0.02 seconds.
3. The spawn interval should never go below 0.15 seconds.
4. The difficulty resets when a new game starts.

**Hints:**
- Add variables to track the base interval, minimum interval, and difficulty rate.
- In `OnScoreTimerTimeout`, recalculate the enemy timer's `WaitTime`:
  ```csharp
  float newInterval = _baseEnemyInterval - (_score * _difficultyRate);
  newInterval = Mathf.Max(newInterval, _minEnemyInterval);
  GetNode<Timer>("EnemyTimer").WaitTime = newInterval;
  ```
- Reset the timer's WaitTime back to `_baseEnemyInterval` in `NewGame()`.

**What You Will Learn:**
- Dynamic difficulty adjustment (DDA)
- Using `Mathf.Max()` to enforce minimum values
- Modifying timer properties at runtime
