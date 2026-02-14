# Lesson 43 Exercises

## Exercise 1: Save Slot Preview Display

**Difficulty:** Easy

**Description:** Create a method that displays detailed information about each save slot, including a formatted date, score, health bar indicator, and play time.

**Requirements:**
1. Add a `GetDetailedSlotInfo(int slot)` method to `SaveManager` that returns a formatted string.
2. The string should include:
   - Slot number
   - Score
   - Health as a text bar (e.g., `[########--]` for 80%)
   - Play time formatted as `mm:ss`
   - Save date
3. If the slot is empty, return `"Slot N: --- Empty ---"`.
4. If the slot is corrupted, return `"Slot N: --- Corrupted ---"`.

**Expected Output:**
```
Slot 1: Score: 500 | HP: [########--] 80/100 | Time: 05:32 | Jan 15, 2025 3:30 PM
Slot 2: --- Empty ---
Slot 3: Score: 200 | HP: [##########] 100/100 | Time: 01:15 | Jan 14, 2025 7:00 PM
```

**Hints:**
- Use integer division to compute the number of `#` characters: `int filled = (health * 10) / maxHealth;`
- Format play time with: `$"{minutes:D2}:{seconds:D2}"`
- Store `MaxHealth` in `GameSaveData` alongside `Health`.

**What You Will Learn:**
- String formatting and text-based UI
- Working with time values
- Defensive programming with null checks

---

## Exercise 2: Settings Save System

**Difficulty:** Medium

**Description:** Add a separate settings file that saves and loads user preferences (volume, controls, display settings).

**Requirements:**
1. Create a `GameSettings` class with properties:
   - `MasterVolume` (float, 0.0 to 1.0, default 1.0)
   - `MusicVolume` (float, 0.0 to 1.0, default 0.8)
   - `SfxVolume` (float, 0.0 to 1.0, default 1.0)
   - `Fullscreen` (bool, default false)
   - `ShowFps` (bool, default false)
2. Save settings to `user://settings.json` (not inside the saves folder).
3. Load settings automatically on game start (`_Ready`).
4. Settings should be separate from game saves -- deleting a save slot should not affect settings.
5. Add a `ResetToDefaults()` method.

**Hints:**
- Create a `SettingsManager` autoload similar to `SaveManager`.
- Load settings in `_Ready()` and apply them:
  ```csharp
  AudioServer.SetBusVolumeDb(
      AudioServer.GetBusIndex("Master"),
      Mathf.LinearToDb(settings.MasterVolume)
  );
  ```
- Use `DisplayServer.WindowSetMode()` for fullscreen toggling.

**What You Will Learn:**
- Separating game state from user preferences
- Applying loaded settings to engine systems
- Default value patterns

---

## Exercise 3: Save File Encryption

**Difficulty:** Medium

**Description:** Add basic encryption to save files so players cannot easily edit their scores.

**Requirements:**
1. Create a `SaveEncryptor` static class with `Encrypt(string plainText)` and `Decrypt(string cipherText)` methods.
2. Use a simple XOR cipher with a fixed key (this is not secure cryptography, but demonstrates the concept).
3. Store encrypted data as a Base64-encoded string.
4. Modify `SaveManager` to optionally encrypt/decrypt when saving/loading.
5. Add a `bool UseEncryption` toggle to `SaveManager`.

**Implementation Guide:**
```csharp
public static class SaveEncryptor
{
    private static readonly byte[] Key = { 0x4A, 0x7B, 0x2C, 0x9D, 0x1E, 0x5F, 0x8A, 0x3B };

    public static string Encrypt(string plainText)
    {
        byte[] data = System.Text.Encoding.UTF8.GetBytes(plainText);
        for (int i = 0; i < data.Length; i++)
        {
            data[i] ^= Key[i % Key.Length];
        }
        return Convert.ToBase64String(data);
    }

    public static string Decrypt(string cipherText)
    {
        byte[] data = Convert.FromBase64String(cipherText);
        for (int i = 0; i < data.Length; i++)
        {
            data[i] ^= Key[i % Key.Length];
        }
        return System.Text.Encoding.UTF8.GetString(data);
    }
}
```

**Hints:**
- XOR encryption is symmetric: encrypting twice with the same key produces the original text.
- Wrap `Decrypt` in a try/catch for `FormatException` in case the file was tampered with.
- Remember that real games use proper encryption (AES) for anti-cheat. This exercise is educational.

**What You Will Learn:**
- Basic encryption concepts
- Base64 encoding
- Toggling features with boolean flags
