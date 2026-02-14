# Lesson 61 Exercises

## Exercise 1: Network Architecture Research

**Difficulty:** Easy

**Description:** Research and compare different multiplayer architectures used in real games.

**Requirements:**
1. Find three games that use client-server architecture and explain why that architecture fits.
2. Find two games that use peer-to-peer architecture and explain the trade-offs.
3. Identify which category Godot's networking model falls into and explain why.
4. Write a short paragraph describing when you would choose client-server over peer-to-peer for your own game.

---

## Exercise 2: Network Statistics Display

**Difficulty:** Medium

**Description:** Show real-time network statistics: ping, packet loss, and bandwidth usage.

**Requirements:**
1. Add a small debug panel in the corner of the screen (toggle with F1).
2. Display current ping to the server (round-trip time).
3. Show the number of connected peers.
4. Display the local peer ID.
5. Update statistics every 0.5 seconds.

**Hints:**
- Godot does not provide a built-in ping measurement, but you can estimate it by sending a timestamp and measuring the round-trip:
  ```csharp
  [Rpc(MultiplayerApi.RpcMode.AnyPeer,
       TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
  private void PingRequest(double timestamp)
  {
      RpcId(Multiplayer.GetRemoteSenderId(), "PingResponse", timestamp);
  }

  [Rpc(MultiplayerApi.RpcMode.AnyPeer,
       TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
  private void PingResponse(double originalTimestamp)
  {
      double rtt = Time.GetTicksMsec() - originalTimestamp;
      _currentPing = rtt;
  }
  ```
- Toggle visibility with `Input.IsActionJustPressed("toggle_debug")`.

---

## Exercise 3: Connection Manager Prototype

**Difficulty:** Medium

**Description:** Build a standalone connection manager that handles server creation and client joining, with proper error feedback.

**Requirements:**
1. Create a simple UI with Host and Join buttons.
2. When hosting, display the port number and a status message.
3. When joining, accept an IP address and display connection status (connecting, connected, failed).
4. Display a list of connected peer IDs that updates in real time.
5. Add a Disconnect button that cleanly shuts down the connection.

**Hints:**
- Use the `ENetMultiplayerPeer` class to create server and client connections.
- Subscribe to all five multiplayer signals to track connection state.
- Display appropriate error messages when `CreateServer()` or `CreateClient()` returns an error.
