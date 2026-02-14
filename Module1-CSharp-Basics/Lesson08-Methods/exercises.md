# Lesson 08: Exercises -- Methods (Functions)

---

## Exercise 8-1: Calculator

Create a simple calculator using four methods.

**Requirements:**
- Write four methods: `Add`, `Subtract`, `Multiply`, `Divide`
- Each method takes two `double` parameters and returns a `double` result
- For `Divide`, handle division by zero: if the divisor is 0, print a warning and return 0
- Demonstrate each method by calling it with sample values and printing the results

**Expected output:**
```
=== Calculator ===

Add(10, 5)      = 15
Subtract(10, 5) = 5
Multiply(10, 5) = 50
Divide(10, 5)   = 2
Divide(10, 0)   = Warning: Cannot divide by zero!
0
```

---

## Exercise 8-2: Attack Method

Create a battle attack method with critical hit support.

**Requirements:**
- Write a method called `Attack` with the following parameters:
  - `string attackerName` -- name of the attacker
  - `int attackPower` -- base attack power
  - `string targetName` -- name of the target
  - `int targetHP` -- current HP of the target
- The method should:
  - Have a 20% chance to land a critical hit (2x damage)
  - Print the attack details (who attacks whom, damage dealt, whether it was a crit)
  - Return the target's remaining HP (can be negative)
- Call the method several times to simulate a short battle

**Example output** (will vary due to random crits):
```
=== Battle ===

Warrior attacks Goblin for 25 damage. Goblin HP: 75/100
Warrior attacks Goblin for 25 damage. Goblin HP: 50/100
Warrior attacks Goblin for 50 damage! CRITICAL HIT! Goblin HP: 0/100
Goblin has been defeated!
```

---

## Exercise 8-3: Level Check Method

Create a leveling system using a method that calculates the player's new level.

**Requirements:**
- Write a method called `CheckLevelUp` with the following parameters:
  - `int experience` -- total experience points
  - `int currentLevel` -- current level
- Leveling rules: every 100 exp = 1 level (level 1 at 0 exp, level 2 at 100 exp, etc.)
- The method should return the new level based on the experience
- If the player leveled up, print a message for each level gained
- Demonstrate with several scenarios

**Expected output:**
```
=== Level System ===

Player starts at Level 1 with 0 EXP.

Gained 250 EXP! Total: 250
  Level Up! Level 2!
  Level Up! Level 3!
Current Level: 3

Gained 150 EXP! Total: 400
  Level Up! Level 4!
  Level Up! Level 5!
Current Level: 5

Gained 50 EXP! Total: 450
  No level up.
Current Level: 5
```
