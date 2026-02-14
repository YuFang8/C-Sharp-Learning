# Lesson 04: Exercises

Complete each exercise by writing a C# program. Test your solutions by modifying the `project/Program.cs` file or creating a new console project.

---

## Exercise 4-1: Simple Calculator

Create a calculator that takes two numbers from the user and shows the results of all four basic operations.

**Requirements:**
- Ask the user to input the first number (integer)
- Ask the user to input the second number (integer)
- Display the results of addition, subtraction, multiplication, and division
- For division, show both integer division and the float result

**Example interaction:**
```
=== Simple Calculator ===
Enter the first number: 20
Enter the second number: 6

=== Results ===
20 + 6 = 26
20 - 6 = 14
20 * 6 = 120
20 / 6 = 3 (integer)
20 / 6 = 3.33 (decimal)
```

**Hint:** For the decimal division result, cast one of the integers to `float` before dividing.

---

## Exercise 4-2: Auto-Generate Character

Create a character generator that automatically calculates stats based on the player's chosen name and level.

**Requirements:**
- Ask the user for their character name (string)
- Ask the user for their character level (integer, 1-99)
- Auto-calculate:
  - HP = 100 + (level * 10)
  - Attack = 10 + (level * 3)
  - Defense = 5 + (level * 2)
  - Gold = level * 50
- Print a complete character sheet

**Example interaction:**
```
=== Character Generator ===
Enter character name: Raven
Enter character level (1-99): 15

=== Character Sheet ===
Name:    Raven
Level:   15
HP:      250
Attack:  55
Defense: 35
Gold:    750
========================
```

---

## Exercise 4-3: Temperature Converter

Create a temperature converter that converts between Celsius and Fahrenheit.

**Requirements:**
- Ask the user to enter a temperature in Celsius (can be a decimal)
- Convert to Fahrenheit using: F = (C * 9/5) + 32
- Display the result
- Then ask for a temperature in Fahrenheit
- Convert to Celsius using: C = (F - 32) * 5/9
- Display the result

**Example interaction:**
```
=== Temperature Converter ===

Enter temperature in Celsius: 100
100 C = 212 F

Enter temperature in Fahrenheit: 72
72 F = 22.22 C
```

**Hint:** Use `float.Parse()` to read decimal numbers. Make sure to use `float` for your calculations so you do not lose precision from integer division.

---

## Checking Your Answers

Compare your solutions with `solutions/Program.cs` in this lesson folder.
