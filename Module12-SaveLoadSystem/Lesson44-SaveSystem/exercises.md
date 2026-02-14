# Lesson 44 Exercises

## Exercise 1: Undo Last Action (Memento Pattern)

**Difficulty:** Medium

**Description:** Implement an undo system that lets the player press **U** to undo their last item collection.

**Requirements:**
1. Maintain a stack of `GameSaveData` snapshots (maximum 10 snapshots).
2. Each time the player collects an item, push the *current* state (before collection) onto the stack.
3. When the player presses **U**, pop the most recent state and restore it.
4. The undo should restore: player position, score, and re-add the collected item.
5. Display "Undo! (N remaining)" in the score label temporarily.

**Hints:**
- Use `Stack<GameSaveData>` for the undo history.
- Capture a snapshot before each item is collected:
  ```csharp
  private void OnItemCollected(string itemId, int points)
  {
      PushUndoSnapshot();
      _score += points;
      _collectedIds.Add(itemId);
      UpdateUI();
  }
  ```
- To re-add a collected item, you need to reinstantiate the `Collectible` scene and set its position. Store positions in the save data or in a separate dictionary.
- Limit the stack size to avoid memory issues:
  ```csharp
  if (_undoStack.Count > 10)
  {
      // Convert to list, remove oldest, convert back
  }
  ```

**What You Will Learn:**
- The Memento design pattern
- Stack data structure for undo history
- State snapshot and restoration

---

## Exercise 2: Save File Migration

**Difficulty:** Medium

**Description:** Add a version migration system that upgrades old save files to the current format.

**Requirements:**
1. Define `SaveVersion = 2` in `SaveManager` (upgrading from version 1).
2. Version 2 adds two new fields: `Difficulty` (string, default `"Normal"`) and `TotalItemsInLevel` (int, default 8).
3. When loading a version 1 file, automatically migrate it to version 2 by adding the new fields with default values.
4. After migration, save the updated file back to disk.
5. Add a `MigrateSaveData` method that handles the conversion.

**Implementation Guide:**
```csharp
private GameSaveData MigrateSaveData(GameSaveData data)
{
    if (data.SaveVersion == 1)
    {
        GD.Print("Migrating save from version 1 to version 2...");
        data.Difficulty = "Normal";
        data.TotalItemsInLevel = 8;
        data.SaveVersion = 2;
    }

    return data;
}
```

**Hints:**
- Add the new properties to `GameSaveData` with default values so deserialization does not break:
  ```csharp
  public string Difficulty { get; set; } = "Normal";
  public int TotalItemsInLevel { get; set; } = 8;
  ```
- `System.Text.Json` ignores unknown properties by default and uses defaults for missing properties, which makes this migration smooth.
- Always migrate from version N to N+1, then N+1 to N+2, and so on (chain migrations).

**What You Will Learn:**
- Save file versioning strategies
- Backward compatibility
- Data migration patterns

---

## Exercise 3: Auto-Save with Visual Indicator

**Difficulty:** Easy

**Description:** Add a visual indicator that shows when the game is auto-saving, with a smooth fade animation.

**Requirements:**
1. Create an "Auto-saving..." label in the top-right corner.
2. When auto-save triggers, show the label for 2 seconds, then fade it out over 1 second.
3. The label should use a different color (e.g., yellow) to distinguish from regular UI.
4. If an auto-save fails, show "Auto-save failed!" in red for 3 seconds.
5. The fade-out should use a `Tween` for smooth animation.

**Hints:**
- Create the label in code or in the scene tree:
  ```csharp
  _autoSaveLabel = new Label();
  _autoSaveLabel.Text = "Auto-saving...";
  _autoSaveLabel.Position = new Vector2(1050, 20);
  _autoSaveLabel.Modulate = new Color(1, 1, 0, 0); // Start invisible
  GetNode<CanvasLayer>("UI").AddChild(_autoSaveLabel);
  ```
- Use a `Tween` for the fade effect:
  ```csharp
  private void ShowAutoSaveIndicator(bool success)
  {
      _autoSaveLabel.Text = success ? "Auto-saved!" : "Auto-save failed!";
      _autoSaveLabel.Modulate = success
          ? new Color(1, 1, 0, 1)
          : new Color(1, 0, 0, 1);

      var tween = CreateTween();
      tween.TweenInterval(2.0); // Show for 2 seconds
      tween.TweenProperty(_autoSaveLabel, "modulate:a", 0.0f, 1.0f); // Fade over 1 second
  }
  ```

**What You Will Learn:**
- Visual feedback for background operations
- Tween animations in Godot
- UX patterns for save indicators

---

## Exercise 4: Export/Import Save Files

**Difficulty:** Hard

**Description:** Allow the player to export a save file to a custom location and import save files from outside the game directory.

**Requirements:**
1. Add an "Export" button next to each save slot.
2. When pressed, open a `FileDialog` that lets the player choose where to export the JSON file.
3. Add an "Import" button that opens a `FileDialog` to select a save file.
4. Validate the imported file before accepting it (check JSON structure and version).
5. Show an error message if the import fails validation.

**Hints:**
- Create a `FileDialog` in code:
  ```csharp
  var dialog = new FileDialog();
  dialog.FileMode = FileDialog.FileModeEnum.SaveFile; // for export
  dialog.Filters = new string[] { "*.json ; JSON Save Files" };
  dialog.FileSelected += OnExportPathSelected;
  AddChild(dialog);
  dialog.PopupCentered(new Vector2I(800, 600));
  ```
- For import, use `FileDialog.FileModeEnum.OpenFile`.
- Copy the file to the appropriate save slot location after validation.

**What You Will Learn:**
- FileDialog usage in Godot
- File copy operations
- Input validation for user-provided files

---

## Exercise 5: Save System Unit Tests

**Difficulty:** Medium

**Description:** Write a set of test methods that verify the save/load system works correctly without running the full game.

**Requirements:**
1. Create a `SaveSystemTests.cs` script attached to a simple test scene.
2. Implement these test methods:
   - `TestSaveAndLoad()` -- save data, load it, verify all fields match
   - `TestEmptySlot()` -- loading a non-existent slot returns null
   - `TestInvalidSlot()` -- slot numbers outside 1-3 are rejected
   - `TestCorruptedFile()` -- writing garbage to a save file and loading returns null
   - `TestDeleteSave()` -- saving, deleting, then checking slot is empty
   - `TestOverwriteSave()` -- saving twice to the same slot overwrites correctly
3. Print PASS/FAIL for each test.
4. Run all tests in `_Ready()`.

**Implementation Guide:**
```csharp
public partial class SaveSystemTests : Node
{
    private SaveManager _saveManager;

    public override void _Ready()
    {
        _saveManager = GetNode<SaveManager>("/root/SaveManager");

        RunTest("SaveAndLoad", TestSaveAndLoad);
        RunTest("EmptySlot", TestEmptySlot);
        RunTest("InvalidSlot", TestInvalidSlot);
        RunTest("CorruptedFile", TestCorruptedFile);
        RunTest("DeleteSave", TestDeleteSave);
        RunTest("OverwriteSave", TestOverwriteSave);
    }

    private void RunTest(string name, Func<bool> test)
    {
        bool result = false;
        try
        {
            result = test();
        }
        catch (System.Exception ex)
        {
            GD.PrintErr($"  Exception: {ex.Message}");
        }

        GD.Print($"[{(result ? "PASS" : "FAIL")}] {name}");
    }

    // Implement each test method...
}
```

**Hints:**
- Create test-specific save data with known values and verify each field after loading.
- For the corrupted file test, use `System.IO.File.WriteAllText()` to write invalid JSON to the save path.
- Clean up test files after each test to avoid interfering with other tests.

**What You Will Learn:**
- Writing test methods for game systems
- Test isolation and cleanup
- Verifying serialization round-trips
