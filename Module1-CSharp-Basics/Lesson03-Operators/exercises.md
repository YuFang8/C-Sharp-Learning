# Lesson 03: Exercises

Complete each exercise by writing a C# program. Test your solutions by modifying the `project/Program.cs` file or creating a new console project.

---

## Exercise 3-1: Shop Calculator

A player walks into a shop with 1000 gold. Calculate their purchases and remaining gold.

**Requirements:**
- Starting gold: 1000
- Buy 3 health potions at 50 gold each
- Buy 1 iron sword at 200 gold
- Calculate and print: cost of potions, cost of sword, total cost, remaining gold

**Expected output:**
```
=== Shop Receipt ===
Potions (3 x 50g):  150g
Iron Sword (1):     200g
--------------------
Total cost:         350g
Remaining gold:     650g
```

---

## Exercise 3-2: Damage Calculator

Calculate the final damage dealt in an RPG combat system.

**Requirements:**
- Base attack: 30
- Weapon bonus: +15
- Total attack = base attack + weapon bonus
- Skill multiplier: 1.5x (the total attack is multiplied by 1.5)
- Enemy defense: 20
- Final damage = (total attack * skill multiplier) - enemy defense
- Print each step of the calculation

**Expected output:**
```
=== Damage Calculator ===
Base attack:      30
Weapon bonus:     +15
Total attack:     45
Skill multiplier: x1.5
Boosted attack:   67.5
Enemy defense:    -20
--------------------
Final damage:     47.5
```

**Hint:** You will need to use `float` for the multiplier and the boosted attack value.

---

## Exercise 3-3: Time Converter

Convert a given number of total seconds into hours, minutes, and remaining seconds.

**Requirements:**
- Start with a total of 3661 seconds
- Convert to hours, minutes, and seconds
- Print the result in `H:MM:SS` format

**Expected output:**
```
=== Time Converter ===
Total seconds: 3661
Converted: 1:01:01
---
Breakdown:
  Hours:   1
  Minutes: 1
  Seconds: 1
```

**Hint:** Use integer division `/` and modulus `%`:
- Hours = totalSeconds / 3600
- Remaining after hours = totalSeconds % 3600
- Minutes = remaining / 60
- Seconds = remaining % 60

---

## Checking Your Answers

Compare your solutions with `solutions/Program.cs` in this lesson folder.
