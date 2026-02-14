# Lesson 11: Exercises -- Console RPG Enhancements

These exercises build on top of the base RPG game from the project. Complete them in order, as each one adds complexity.

---

## Exercise 1: Magic System

Add a magic system to the Player class. The player has MP (mana points) and can cast spells during battle.

**Requirements:**

1. Add to Player:
   - `MP` (int) -- current mana points, starts at 50
   - `MaxMP` (int) -- maximum mana points, starts at 50
   - On level up: MaxMP increases by 10, MP fully restored

2. Add two spells:
   - **Fireball**: costs 20 MP, deals 2x the player's attack as damage
   - **Heal**: costs 15 MP, restores 30 HP to the player

3. Modify the battle menu:
   ```
   1. Attack  2. Fireball (20 MP)  3. Heal (15 MP)  4. Potion  5. Run
   ```

4. Show MP in the player's status display

5. Resting also restores some MP (random 10-20)

**Example output:**
```
Hero: [################----] 80/100  MP: 30/50
Goblin: [##########----------] 25/50

1. Attack  2. Fireball (20 MP)  3. Heal (15 MP)  4. Potion  5. Run
Choose: 2
You cast Fireball! Deals 40 damage!
```

---

## Exercise 2: Equipment System

Add an equipment system where the player can find weapons during exploration and equip them.

**Requirements:**

1. Create a `Weapon` class:
   - Properties: `Name` (string), `BonusDamage` (int)
   - Constructor: takes name and bonus damage

2. Add to Player:
   - `EquippedWeapon` (Weapon) -- currently equipped weapon (can be null)
   - Modify `CalculateDamage()`: if a weapon is equipped, add its BonusDamage

3. Create a list of possible weapon drops:
   - "Rusty Dagger" (+3 damage)
   - "Iron Sword" (+7 damage)
   - "Steel Axe" (+12 damage)
   - "Magic Staff" (+18 damage)
   - "Dragon Slayer" (+25 damage)

4. Modify Explore():
   - Add a new event (10% chance): "You found a weapon!"
   - Display the found weapon and ask if the player wants to equip it
   - If they already have a weapon, show comparison: "Current: Iron Sword (+7) -> New: Steel Axe (+12)"

5. Show equipped weapon in status display

**Example output:**
```
You found a weapon: Steel Axe (+12 damage)!
Current weapon: Iron Sword (+7 damage)
Equip the new weapon? (y/n): y
Equipped Steel Axe!
```

---

## Exercise 3: Save/Load System

Add the ability to save the player's progress to a file and load it back.

**Requirements:**

1. Save the following data to a text file (`savegame.txt`):
   - Player name
   - Level
   - HP and MaxHP
   - MP and MaxMP (if you completed Exercise 1)
   - Attack
   - Gold
   - Potions
   - Experience
   - Equipped weapon name and bonus (if you completed Exercise 2)

2. File format (one value per line):
   ```
   Hero
   3
   85
   140
   50
   70
   30
   150
   5
   45
   Steel Axe
   12
   ```

3. Add menu options:
   ```
   1. Explore
   2. Rest
   3. Shop
   4. View Status
   5. Save Game
   6. Load Game
   7. Quit Game
   ```

4. Use `System.IO` for file operations:
   - `File.WriteAllLines(path, lines)` -- to save
   - `File.ReadAllLines(path)` -- to load
   - `File.Exists(path)` -- to check if a save exists

5. Handle errors:
   - If no save file exists when loading, print "No save file found!"
   - If the save file is corrupted, print "Error loading save file!"

**Example output:**
```
Save Game:
  Game saved successfully!

Load Game:
  Save file found! Loading...
  Welcome back, Hero! (Level 3)
```

**Hints:**
- Use `int.Parse()` or `int.TryParse()` to convert strings back to numbers
- Put the save/load in a try-catch block to handle file errors gracefully
- Save to the current directory: `"savegame.txt"` or use `Path.Combine()`

---

## Bonus: Combine All Three

After completing all three exercises, you should have a fully-featured RPG with:
- Magic spells that cost MP
- Weapon drops that improve your damage
- The ability to save your progress and continue later

Test the complete game by:
1. Starting a new game
2. Fighting enemies and gaining levels
3. Finding and equipping a weapon
4. Using magic spells in combat
5. Saving the game
6. Quitting and restarting
7. Loading the save file
8. Verifying all stats are correctly restored
