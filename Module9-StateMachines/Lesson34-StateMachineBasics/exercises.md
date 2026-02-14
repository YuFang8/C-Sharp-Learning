# Lesson 34 Exercises

## Exercise 1: Dash State for the Player
**Difficulty:** Medium
**Description:** Add a Dash state that gives the player a brief burst of speed when pressing Shift. The dash has a 1-second cooldown to prevent spamming.
**Requirements:**
1. Create `res://scripts/PlayerStates/DashState.cs` implementing `IState`.
2. Dash lasts 0.15 seconds (very brief burst) and moves at 600 speed in the current movement direction.
3. If no direction is pressed, dash moves to the right by default.
4. The player must track whether dash is available:
   - Add a `bool CanDash` property to `Player.cs`.
   - Add a `StartDashCooldown()` method that sets `CanDash` to false and uses `CreateTimer` to reset it after 1 second.
5. Dash can be triggered from Idle or Run states.
6. Visual feedback: make the player semi-transparent during the dash (color alpha = 0.6).
7. After the dash completes, transition to Run (if moving) or Idle (if not).
**Hints:**
- Register the new state in Player._Ready(): `_stateMachine.AddState("Dash", new PlayerDashState(this, _stateMachine));`
- In IdleState and RunState, add before other checks: `if (Input.IsActionJustPressed("dash") && _player.CanDash) { _stateMachine.TransitionTo("Dash"); return; }`
- Use expression-bodied property for CanDash: `public bool CanDash => _canDash;`
