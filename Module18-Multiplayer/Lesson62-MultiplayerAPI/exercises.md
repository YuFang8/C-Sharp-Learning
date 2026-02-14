# Lesson 62 Exercises

## Exercise 1: Chat System

**Difficulty:** Medium

**Description:** Add a text chat system to the multiplayer arena. Players can type messages that appear on all connected peers.

**Requirements:**
1. Add a `LineEdit` and a `VBoxContainer` (for chat messages) to the Arena HUD.
2. When a player presses Enter after typing a message, send it to all peers via RPC.
3. Display the message with the sender's peer ID prefix: `"P1234: Hello everyone"`.
4. Limit the chat log to the most recent 10 messages.
5. The chat should work for both the host and all clients.

**Hints:**
- Create a `ChatManager.cs` script or add methods to `Arena.cs`.
- Use an RPC with `AnyPeer` mode so any player can send messages:
  ```csharp
  [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true,
       TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
  public void SendChatMessage(string senderName, string message)
  {
      AddMessageToLog(senderName + ": " + message);
  }
  ```
- Connect the `LineEdit.TextSubmitted` signal to send the message.
- After sending, clear the `LineEdit` text.

---

## Exercise 2: Player Ready System

**Difficulty:** Medium

**Description:** Add a "Ready" system to the lobby. Each player toggles a ready checkbox. The host can only start when all players are ready.

**Requirements:**
1. Add a "Ready" button/checkbox next to each player's name in the lobby.
2. When a player clicks Ready, broadcast their ready state to all peers.
3. Display a checkmark or "[Ready]" text next to ready players.
4. The Start button should be disabled until all connected players are ready.
5. If a player un-readies, disable the Start button again.

**Hints:**
- Add a `Dictionary<long, bool> _readyStates` to track who is ready.
- Create an RPC to broadcast ready state:
  ```csharp
  [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true,
       TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
  private void SetPlayerReady(long peerId, bool isReady)
  {
      _readyStates[peerId] = isReady;
      UpdatePlayerList();
      CheckAllReady();
  }
  ```
- In `CheckAllReady()`, iterate through all players and enable/disable the Start button.

---

## Exercise 3: Disconnection Handling

**Difficulty:** Medium

**Description:** Gracefully handle player disconnections. Show a message when a player leaves, remove their character, and handle the case when the host disconnects.

**Requirements:**
1. When a player disconnects, show a notification: "Player [ID] has left the game."
2. Remove the disconnected player's character from the arena.
3. If the host disconnects, show a "Host disconnected" screen and return to the lobby.
4. Add a "Leave Game" button to the HUD that disconnects and returns to the lobby.
5. Clean up all network resources when leaving.

**Hints:**
- In `NetworkManager`, subscribe to `ServerDisconnected`:
  ```csharp
  private void OnServerDisconnected()
  {
      GD.Print("Server disconnected!");
      Players.Clear();
      Multiplayer.MultiplayerPeer = null;
      // Emit a signal or change scene
  }
  ```
- Create a popup or overlay for the "Host disconnected" message.
- In the "Leave Game" button handler, call `_networkManager.Disconnect()` and change to the Lobby scene.
