# Lesson 63 Exercises

## Exercise 1: Kill Feed

**Difficulty:** Medium

**Description:** Display a kill feed in the top-right corner of the screen showing recent kills.

**Requirements:**
1. Add a `VBoxContainer` in the top-right corner of the HUD.
2. When a player dies, display a message like "P[killer] eliminated P[victim]".
3. Each kill message should fade out and disappear after 4 seconds.
4. Show the most recent 5 kills.
5. Color the killer's name in their player color.

**Hints:**
- Create an RPC that all peers call when a kill happens:
  ```csharp
  [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true,
       TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
  private void ShowKillMessage(long killerId, long victimId)
  {
      var label = new Label();
      label.Text = "P" + killerId + " eliminated P" + victimId;
      _killFeed.AddChild(label);
      // Set up a timer to remove after 4 seconds
  }
  ```
- Use `GetTree().CreateTimer(4.0)` to remove messages:
  ```csharp
  GetTree().CreateTimer(4.0).Timeout += () => label.QueueFree();
  ```

---

## Exercise 2: Game Timer and Match End

**Difficulty:** Hard

**Description:** Add a match timer. The game lasts 3 minutes. When time runs out, show a results screen with final scores.

**Requirements:**
1. Add a countdown timer to the HUD showing remaining time (e.g., "2:45").
2. The server manages the timer and syncs it to clients.
3. When time reaches zero, stop the game and show a results screen.
4. The results screen shows all players ranked by kills, with their kill/death ratio.
5. Include a "Return to Lobby" button on the results screen.

**Hints:**
- Only the server should decrement the timer and broadcast the remaining time:
  ```csharp
  [Rpc(MultiplayerApi.RpcMode.Authority, CallLocal = true,
       TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
  private void SyncTimer(float timeRemaining)
  {
      _timeRemaining = timeRemaining;
      UpdateTimerDisplay();
  }
  ```
- Use `UnreliableOrdered` for timer sync since it updates every second and does not need guaranteed delivery.
- Format time as minutes:seconds: `$"{minutes}:{seconds:D2}"`.

---

## Exercise 3: Weapon Pickups

**Difficulty:** Hard

**Description:** Add weapon pickup items that spawn randomly in the arena. Picking up a weapon changes your bullet properties (damage, speed, fire rate).

**Requirements:**
1. Create a `Pickup.tscn` scene: an `Area2D` with a colored `ColorRect` (16x16).
2. Three pickup types:
   - **Rapid Fire** (cyan): Fire rate decreased to 0.1 seconds for 10 seconds.
   - **Heavy Shot** (orange): Damage increased to 50 for 10 seconds.
   - **Speed Boost** (green): Player speed increased to 500 for 10 seconds.
3. Spawn 1-3 pickups at random positions every 15 seconds (server decides where).
4. When a player touches a pickup, apply the effect and remove the pickup on all peers.
5. Effects are temporary (10 seconds) and then revert.

**Hints:**
- The server should handle pickup spawning and broadcast spawn positions:
  ```csharp
  [Rpc(MultiplayerApi.RpcMode.Authority, CallLocal = true,
       TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
  private void SpawnPickup(Vector2 position, int pickupType)
  {
      var pickup = PickupScene.Instantiate<Pickup>();
      pickup.PickupType = (PickupType)pickupType;
      pickup.Position = position;
      AddChild(pickup);
  }
  ```
- Use a `Timer` in the player script to revert effects after 10 seconds.
- Store original values before applying effects so you can restore them.

---

## Exercise 4: Spectator Mode

**Difficulty:** Hard

**Description:** When a player dies, they enter spectator mode. They can cycle through watching other living players until they respawn.

**Requirements:**
1. When a player dies, switch their camera to follow another living player.
2. Add "Next Player" and "Previous Player" buttons (or use Q/E keys) to cycle between players.
3. Show "Spectating: P[ID]" text on screen while spectating.
4. When the player respawns, return the camera to their own character.
5. Dead players should not be able to shoot or interact.

**Hints:**
- Add a `Camera2D` to the Player scene. When spectating, reparent the camera or set its target:
  ```csharp
  private void StartSpectating()
  {
      var alivePlayers = GetAlivePlayers();
      if (alivePlayers.Count > 0)
      {
          _spectateIndex = 0;
          _spectating = true;
          _camera.GlobalPosition = alivePlayers[0].GlobalPosition;
      }
  }
  ```
- Use `_Process` to follow the spectated player's position smoothly.
