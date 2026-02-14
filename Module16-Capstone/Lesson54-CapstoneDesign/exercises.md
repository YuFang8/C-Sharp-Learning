# Lesson 54 Exercises

## Exercise 1: Game Design Document

**Difficulty:** Easy

**Description:** Before coding, write a concise game design document for your roguelike.

**Requirements:**
- Document the core gameplay loop in 3-5 sentences
- List all enemy types with their stats and behavior descriptions
- List all item types with their effects and spawn weights
- Define 3 difficulty tiers and how they differ (enemy count, item availability, dungeon size)
- Sketch the scene hierarchy on paper or in text form
- Define the win condition (is there one?) and the loss condition

**Hints:**
- Keep it short. One page is enough.
- Focus on what makes your roguelike unique compared to the tutorial version.

---

## Exercise 2: Equipment System

**Difficulty:** Hard

**Description:** Add an equipment system where the player can wear a weapon and armor piece, each modifying stats.

**Requirements:**
1. Create an `EquipmentData` class with properties: Name, Type (Weapon/Armor), AttackBonus, DefenseBonus, SpeedBonus.
2. Add two equipment slots to the player: Weapon and Armor.
3. Equipment items drop from enemies (20% chance).
4. Equipment names are randomly generated (e.g., "Iron Sword", "Rusty Shield").
5. When equipment is picked up, compare it to the currently equipped item. Show a prompt: "Equip [New Item]? (Current: [Old Item])".
6. Stats should update immediately when equipment changes.
7. Display equipped items in the HUD.

**Hints:**
- Create an `EquipmentSlot` enum: `Weapon`, `Armor`.
- Generate equipment with scaling based on floor:
  ```csharp
  public EquipmentData GenerateEquipment(int floor, EquipmentSlot slot)
  {
      int bonus = _rng.RandiRange(1, 3) + floor / 2;
      string[] prefixes = { "Rusty", "Iron", "Steel", "Golden", "Diamond" };
      string prefix = prefixes[Mathf.Min(floor / 3, prefixes.Length - 1)];

      if (slot == EquipmentSlot.Weapon)
          return new EquipmentData(prefix + " Sword", slot, bonus, 0, 0);
      else
          return new EquipmentData(prefix + " Shield", slot, 0, bonus, 0);
  }
  ```

## Solutions

Solution files are provided in the `solutions/` directory:
- `EquipmentSystem.cs` -- Equipment system with procedural generation
