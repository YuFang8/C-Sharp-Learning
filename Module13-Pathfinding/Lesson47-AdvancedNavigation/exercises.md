# Lesson 47 Exercises

## Exercise 1: Patrol Route Editor

**Difficulty:** Medium

**Description:** Create a patrol system where an enemy follows a list of waypoints in sequence, looping back to the first waypoint after reaching the last one.

**Requirements:**
- Store waypoints as a `Vector2[]` exported array
- Track the current waypoint index
- When the enemy reaches a waypoint (within a threshold distance), advance to the next one
- After the last waypoint, wrap back to index 0
- Use the Arrive steering behavior to approach each waypoint smoothly
- Add a `PatrolSpeed` export variable separate from a `ChaseSpeed`
- Include a `WaitTime` at each waypoint before continuing (use a Timer)

**What You Will Learn:**
- Waypoint-based navigation systems
- Index wrapping with modulo operator
- Timer-based delays in game logic
- Separating patrol and chase speeds

---

## Exercise 2: Line-of-Sight Detection

**Difficulty:** Medium

**Description:** Implement a line-of-sight check using raycasting. The enemy should only chase the player when it has a clear line of sight (no walls between them).

**Requirements:**
- Use `PhysicsRayQueryParameters2D` and `GetWorld2D().DirectSpaceState`
- Cast a ray from the enemy to the player
- If the ray hits a wall before reaching the player, there is no line of sight
- Combine with a detection radius: the enemy must be within range AND have line of sight to detect the player
- The enemy should lose track of the player if line of sight is broken for more than 3 seconds (use a timer)
- Add the detection radius as an `[Export]` variable

**Hints:**
```csharp
var spaceState = GetWorld2D().DirectSpaceState;
var query = PhysicsRayQueryParameters2D.Create(
    GlobalPosition,
    targetPosition
);
query.Exclude = new Godot.Collections.Array<Rid> { GetRid() };
var result = spaceState.IntersectRay(query);
```

**What You Will Learn:**
- Physics raycasting in Godot
- Line-of-sight AI patterns
- Combining distance and visibility checks
- Timer-based state persistence

---

## Exercise 3: Formation Movement

**Difficulty:** Hard

**Description:** Create a group of 3 enemies that maintain a triangle formation while chasing the player. Each enemy has an assigned offset position relative to a "formation leader."

**Requirements:**
- One enemy is the **leader** who uses NavigationAgent2D to find a path to the player
- Two follower enemies maintain offset positions relative to the leader:
  - Follower 1: 80 pixels behind and 60 pixels to the left of the leader
  - Follower 2: 80 pixels behind and 60 pixels to the right of the leader
- The offsets should rotate based on the leader's facing direction
- Followers use the Arrive steering behavior to move toward their offset positions
- If a follower gets too far from its target position (more than 200 pixels), it uses Seek instead of Arrive for faster catch-up
- If the leader is destroyed, the first follower becomes the new leader

**Hints:**
```csharp
float leaderAngle = leaderVelocity.Angle();
Vector2 rotatedOffset = offset.Rotated(leaderAngle);
Vector2 targetPosition = leaderPosition + rotatedOffset;
```

**What You Will Learn:**
- Group AI coordination
- Formation-based movement patterns
- Dynamic role assignment
- Rotating offsets based on facing direction
