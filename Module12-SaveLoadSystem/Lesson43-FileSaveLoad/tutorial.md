# Lesson 43: File I/O and JSON Serialization

## Learning Objectives
- Use C# `System.IO` classes to read and write files
- Serialize and deserialize game data with `System.Text.Json`
- Understand Godot's `user://` directory for persistent storage
- Define a save data structure with serializable properties
- Handle errors in file operations with try/catch

## Content

### Understanding File I/O in C#

Before we build anything in Godot, let us review how C# handles reading and writing files.

#### System.IO Basics

The `System.IO` namespace provides classes for file operations:

```csharp
using System.IO;

// Writing text to a file
File.WriteAllText("path/to/file.txt", "Hello, World!");

// Reading text from a file
string content = File.ReadAllText("path/to/file.txt");

// Check if a file exists
bool exists = File.Exists("path/to/file.txt");

// Delete a file
File.Delete("path/to/file.txt");

// Create a directory
Directory.CreateDirectory("path/to/folder");

// Check if a directory exists
bool dirExists = Directory.Exists("path/to/folder");
```

#### Key Classes

| Class | Purpose |
|-------|---------|
| `File` | Static methods for file read/write/delete |
| `Directory` | Static methods for directory operations |
| `Path` | Utility methods for path manipulation |
| `FileStream` | Low-level byte stream for files |
| `StreamReader` / `StreamWriter` | Character-based file reading/writing |

#### Path Manipulation

The `Path` class helps build file paths safely across platforms:

```csharp
using System.IO;

// Combine paths (handles separators automatically)
string savePath = Path.Combine("saves", "slot1", "game.json");

// Get just the file name
string name = Path.GetFileName(savePath); // "game.json"

// Get the directory
string dir = Path.GetDirectoryName(savePath); // "saves/slot1"

// Get extension
string ext = Path.GetExtension(savePath); // ".json"
```

---

### JSON Serialization with System.Text.Json

Games store save data in a structured format. JSON is human-readable, easy to debug, and built into modern C#.

#### Basic Serialization

```csharp
using System.Text.Json;

// Define a data class
public class PlayerData
{
    public float X { get; set; }
    public float Y { get; set; }
    public int Health { get; set; }
    public int Score { get; set; }
}

// Serialize (object to JSON string)
var data = new PlayerData { X = 100, Y = 200, Health = 80, Score = 500 };
string json = JsonSerializer.Serialize(data);
// Result: {"X":100,"Y":200,"Health":80,"Score":500}

// Deserialize (JSON string to object)
PlayerData loaded = JsonSerializer.Deserialize<PlayerData>(json);
GD.Print(loaded.Score); // 500
```

#### Pretty Printing

For save files, indented JSON is easier to inspect:

```csharp
var options = new JsonSerializerOptions
{
    WriteIndented = true
};

string prettyJson = JsonSerializer.Serialize(data, options);
// Result:
// {
//   "X": 100,
//   "Y": 200,
//   "Health": 80,
//   "Score": 500
// }
```

#### Working with Collections

```csharp
using System.Collections.Generic;
using System.Text.Json;

public class GameSaveData
{
    public float PlayerX { get; set; }
    public float PlayerY { get; set; }
    public int Health { get; set; }
    public int Score { get; set; }
    public List<string> CollectedItems { get; set; } = new();
    public string SaveDate { get; set; }
}
```

#### Important Notes About System.Text.Json

1. **Properties must have public getters and setters** for serialization to work.
2. **Fields are not serialized by default** -- use properties or configure `JsonSerializerOptions.IncludeFields = true`.
3. **Godot types like `Vector2` cannot be serialized directly** -- you must convert them to simple types (floats).

---

### Godot's user:// Directory

Godot provides a special `user://` path for saving persistent data. This maps to a platform-specific location:

| Platform | Actual Path |
|----------|-------------|
| Windows | `%APPDATA%\Godot\app_userdata\ProjectName\` |
| macOS | `~/Library/Application Support/Godot/app_userdata/ProjectName/` |
| Linux | `~/.local/share/godot/app_userdata/ProjectName/` |

#### Getting the Actual Path in Code

```csharp
// Convert Godot path to system path
string userDir = ProjectSettings.GlobalizePath("user://");
GD.Print(userDir);
// Example on macOS: /Users/you/Library/Application Support/Godot/app_userdata/MyGame/

// Build a save file path
string savePath = ProjectSettings.GlobalizePath("user://save_slot1.json");
```

#### Why Use user:// Instead of res://?

- `res://` is the project directory -- it is read-only in exported builds.
- `user://` is writable and persists between sessions.
- Save data, settings, and logs should always go in `user://`.

---

### Define the Save Data Structure

Create `res://scripts/GameSaveData.cs`. This plain C# class holds everything we want to save:

```csharp
using System;
using System.Collections.Generic;

public class GameSaveData
{
    public float PlayerX { get; set; }
    public float PlayerY { get; set; }
    public int Health { get; set; }
    public int Score { get; set; }
    public List<string> CollectedItemIds { get; set; } = new();
    public string SaveDate { get; set; } = "";
    public float PlayTime { get; set; }
    public int SaveVersion { get; set; } = 1;
}
```

Notice:

- We store `float` values for position instead of `Vector2` because `Vector2` is a Godot struct that `System.Text.Json` cannot serialize natively.
- `CollectedItemIds` tracks which items have been picked up, so we do not respawn them on load.
- `SaveDate` stores a human-readable timestamp.
- `SaveVersion` allows future migration if the format changes.

---

### Error Handling Deep Dive

Save/load systems must be robust. Files can be corrupted, missing, or from a different version.

#### Types of Errors to Handle

```csharp
// 1. File not found
if (!File.Exists(path))
{
    GD.Print("No save file found.");
    return null;
}

// 2. Corrupted JSON
try
{
    var data = JsonSerializer.Deserialize<GameSaveData>(json);
}
catch (JsonException ex)
{
    GD.PrintErr($"Save file is corrupted: {ex.Message}");
    return null;
}

// 3. Permission denied (disk full, read-only, etc.)
try
{
    File.WriteAllText(path, json);
}
catch (IOException ex)
{
    GD.PrintErr($"Cannot write save file: {ex.Message}");
    return false;
}

// 4. Version mismatch
if (data.SaveVersion != CurrentSaveVersion)
{
    GD.PrintErr("Save file is from an incompatible version.");
    // Optionally: migrate the data
    return null;
}
```

---

### Save File Validation

You can add a checksum to detect tampering or corruption:

```csharp
using System.Security.Cryptography;
using System.Text;

public class SaveFileValidator
{
    private const string Salt = "MyGameSecretSalt2024";

    public static string ComputeChecksum(string json)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(json + Salt);
        byte[] hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }

    public static bool ValidateChecksum(string json, string expectedChecksum)
    {
        string actualChecksum = ComputeChecksum(json);
        return actualChecksum == expectedChecksum;
    }
}
```

You would then store the checksum alongside the save data:

```csharp
public class SaveFileWrapper
{
    public string Data { get; set; }     // The JSON of GameSaveData
    public string Checksum { get; set; } // SHA-256 hash
}
```

This is an advanced technique. For most indie games, basic try/catch around deserialization is sufficient.

## Summary
- `System.IO.File` provides static methods for reading, writing, and deleting files in C#.
- `System.Text.Json.JsonSerializer` converts C# objects to and from JSON strings.
- Godot's `user://` directory is the correct place for save files -- it is writable and platform-independent.
- Save data classes should use simple types (not Godot types like Vector2) for JSON compatibility.
- Always wrap file operations in try/catch blocks to handle corruption, missing files, and permission errors.

## Next Steps
In Lesson 44, you will build a complete save system with a SaveManager singleton, multiple save slots, auto-save, and a full UI for saving and loading game progress.
