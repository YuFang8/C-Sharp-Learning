# Lesson 53 Exercises

## Exercise 1: Dungeon Difficulty Scaling

**Difficulty:** Medium

**Description:** Create a system where dungeon difficulty increases as the player explores deeper floors.

**Requirements:**
- Track the current "floor level" (starting at 1)
- Each time the player reaches the exit room, advance to the next floor
- Difficulty parameters scale with floor level:
  - Floor 1: max 2 enemies per room, 60% item chance
  - Floor 5: max 4 enemies per room, 40% item chance
  - Floor 10: max 6 enemies per room, 20% item chance
- Dungeon size increases: width and height grow by 5 tiles per floor (capped at 100)
- Enemy speed increases by 10% per floor
- Display the current floor level on screen
- When regenerating (R key), reset to floor 1

**Hints:**
- Use linear interpolation between the floor 1 and floor 10 values.
- Cap parameters with `Mathf.Min` and `Mathf.Max` to avoid extreme values.

---

## Exercise 2: Export Dungeon as JSON

**Difficulty:** Medium

**Description:** Create a save/export system that serializes a generated dungeon to JSON and can reload it.

**Requirements:**
- Export format includes:
  ```json
  {
      "seed": 12345,
      "width": 60,
      "height": 40,
      "rooms": [
          { "x": 5, "y": 3, "width": 10, "height": 8, "type": "normal" }
      ],
      "player_spawn": { "x": 10, "y": 7 },
      "enemies": [
          { "x": 25, "y": 15 }
      ],
      "items": [
          { "x": 30, "y": 20 }
      ]
  }
  ```
- `ExportDungeon(string filePath)` saves the current dungeon layout
- `ImportDungeon(string filePath)` loads and recreates a saved dungeon
- Include a "Copy Seed" button that copies the current seed to clipboard
- Validate imported data: check that rooms do not overlap and all positions are within bounds

**Hints:**
- Use Godot's `Json.Stringify` for writing and `Json.Parse` for reading.
- Check room overlap by testing if any two rooms' `Rect2I` bounds intersect.

## Solutions

Solution files are provided in the `solutions/` directory:
- `Exercise2_DungeonExport.cs` -- Dungeon JSON export/import
