# Lesson 56 Exercises

## Exercise 1: Special Room Types

**Difficulty:** Hard

**Description:** Add three special room types to the dungeon: Treasure Room, Trap Room, and Shop.

**Requirements:**
1. **Treasure Room** (gold border): Contains 3-5 gold piles and one guaranteed rare item. Appears on 30% of floors.
2. **Trap Room** (red border): Contains spike traps that deal damage when stepped on. 3-6 traps per room. Appears on 40% of floors.
3. **Shop** (blue border): Contains a shopkeeper NPC and 3 items for sale. Player spends gold to buy items. Appears on every 4th floor.
4. Special rooms are visually distinct from normal rooms.
5. Each floor has at most one special room (randomly chosen).

**Hints:**
- Add a `RoomType` enum: `Normal`, `Treasure`, `Trap`, `Shop`.
- Add the type to the `Room` class and assign it during generation.
- For traps, create a `Trap` Area2D that deals damage when the player enters.
- For the shop, display items with prices as Labels.

---

## Exercise 2: Achievement System

**Difficulty:** Hard

**Description:** Add an achievement system that tracks player milestones across multiple runs.

**Requirements:**
1. Define 8 achievements:
   - "First Blood" -- Defeat your first enemy.
   - "Floor 5" -- Reach floor 5.
   - "Floor 10" -- Reach floor 10.
   - "Hoarder" -- Collect 100 total gold.
   - "Boss Slayer" -- Defeat a boss.
   - "Untouchable" -- Clear a floor without taking damage.
   - "Full Inventory" -- Fill all 5 inventory slots.
   - "Speed Runner" -- Clear 3 floors in under 5 minutes.
2. Save achievement progress to a persistent file (separate from the game save).
3. Show a notification when an achievement is unlocked.
4. Add an Achievements screen accessible from the title screen.

**Hints:**
- Use a `Dictionary<string, bool>` to track achievement status.
- Save to `user://achievements.json` using `System.Text.Json`.

## Solutions

Solution files are provided in the `solutions/` directory:
- `AchievementManager.cs` -- Achievement system
