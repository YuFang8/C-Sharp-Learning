# Lesson 02: Variables and Data Types

## What is a Variable?

Think of a variable as a **labeled box** that stores a piece of data. Just like you might have a box labeled "Coins" that holds the number 50, a variable in C# has:

1. A **type** (what kind of data it holds)
2. A **name** (the label on the box)
3. A **value** (what is inside the box)

```csharp
int coins = 50;
//  ^     ^   ^
//  type  name value
```

---

## The Four Essential Data Types

### 1. `int` - Whole Numbers (Integers)

Used for things you count: health points, coins, score, level, quantity.

```csharp
int health = 100;
int coins = 50;
int score = 0;
int level = 1;
```

### 2. `float` - Decimal Numbers

Used for things that need precision: speed, coordinates, percentages. Always add `f` at the end of the number.

```csharp
float speed = 5.5f;
float positionX = 100.0f;
float critChance = 0.25f;   // 25% chance
float temperature = 98.6f;
```

**Why the `f`?** By default, C# treats decimal numbers as `double` (a more precise type). The `f` tells C# "this is a float."

### 3. `string` - Text

Used for names, dialogue, messages. Always enclosed in double quotes.

```csharp
string playerName = "Hero";
string dialogue = "Welcome to the dungeon!";
string emptyText = "";  // An empty string is valid
```

### 4. `bool` - True or False

Used for yes/no states: is the player alive? Does the player have a key? Is the game paused?

```csharp
bool isAlive = true;
bool hasKey = false;
bool isPaused = false;
bool isGameOver = false;
```

---

## Variable Naming Rules

### Rules (breaking these causes errors):
- Must start with a letter or underscore `_`
- Can contain letters, numbers, and underscores
- Cannot use C# reserved keywords (`int`, `class`, `if`, etc.)
- Names are case-sensitive (`health` and `Health` are different variables)

### Convention (best practice):
- Use **camelCase** for local variables: `playerHealth`, `totalScore`, `isAlive`
- Start with a lowercase letter
- Use descriptive names that explain what the variable holds

```csharp
// Good names:
int playerHealth = 100;
string weaponName = "Iron Sword";
bool isGameOver = false;
float moveSpeed = 3.5f;

// Bad names (but technically legal):
int x = 100;          // What does x mean?
string s = "sword";   // Not descriptive
bool b = true;        // Meaningless

// Illegal names (these cause errors):
// int 2fast = 10;       // Cannot start with a number
// int player-hp = 100;  // Cannot use hyphens
// int class = 5;        // "class" is a reserved keyword
```

---

## String Interpolation

String interpolation lets you embed variables directly inside a string. Use `$` before the opening quote, and put variables inside `{ }`:

```csharp
string name = "Alice";
int level = 5;
int hp = 120;

// Method 1: String concatenation (the old way)
Console.WriteLine("Name: " + name + ", Level: " + level + ", HP: " + hp);

// Method 2: String interpolation (recommended!)
Console.WriteLine($"Name: {name}, Level: {level}, HP: {hp}");

// You can even put expressions inside the braces
Console.WriteLine($"In 5 levels you will be level {level + 5}");
Console.WriteLine($"Double HP would be {hp * 2}");
```

String interpolation is cleaner and easier to read. Always prefer it over concatenation.

---

## Modifying Variables

Variables can be changed after they are created. The old value is replaced by the new value.

```csharp
int hp = 100;
Console.WriteLine($"Starting HP: {hp}");     // 100

hp = 80;                 // Assign a new value directly
Console.WriteLine($"After hit: {hp}");       // 80

hp = hp - 30;            // Use the current value in a calculation
Console.WriteLine($"After second hit: {hp}");// 50

hp = hp + 20;            // Heal
Console.WriteLine($"After potion: {hp}");    // 70
```

**Important:** When you modify a variable, you do NOT re-declare the type:

```csharp
int score = 0;
score = 10;      // Correct: just assign
// int score = 10;  // Wrong: you cannot declare the same variable twice
```

---

## Type Conversion Basics

Sometimes you need to convert between types:

```csharp
// int to float
int wholeNumber = 42;
float decimalNumber = (float)wholeNumber;  // 42.0

// float to int (truncates - cuts off the decimal part)
float price = 19.99f;
int roundedPrice = (int)price;  // 19 (not 20!)

// int/float to string
int score = 100;
string scoreText = score.ToString();  // "100"

// string to int
string input = "42";
int number = int.Parse(input);  // 42

// string to float
string decimalInput = "3.14";
float pi = float.Parse(decimalInput);  // 3.14
```

---

## Constants (const)

A **constant** is a variable whose value is set at compile time and can never change. Use `const` to declare values that should remain fixed throughout the program.

```csharp
const int MaxHealth = 100;
const float Gravity = 9.8f;
const string GameTitle = "Dungeon Quest";
// MaxHealth = 200;  // ERROR: cannot assign to a constant
```

**Key points:**
- The value must be known at compile time -- you cannot assign the result of a method call or user input to a constant
- By convention, constants use **PascalCase** (e.g., `MaxHealth`, not `maxHealth` or `MAX_HEALTH`)
- Attempting to reassign a constant causes a compile-time error

**Game uses:**
- Maximum values: `const int MaxHealth = 100;`, `const int MaxInventorySlots = 20;`
- Physics constants: `const float Gravity = 9.8f;`, `const float JumpForce = 15.0f;`
- Configuration that never changes: `const string GameTitle = "Dungeon Quest";`, `const int TileSize = 64;`

```csharp
const int MaxHP = 100;
int currentHP = MaxHP;  // Start at max health

currentHP -= 30;        // Take damage -- this is allowed (currentHP is not const)
// MaxHP = 200;         // This would cause a compile error
```

---

## String Methods

Strings in C# come with many built-in methods for manipulating text. Here are the most commonly used ones:

```csharp
string name = "  Dark Knight  ";
name.Length              // 15
name.Trim()             // "Dark Knight"
name.ToUpper()          // "  DARK KNIGHT  "
name.ToLower()          // "  dark knight  "
name.Contains("Knight") // true
name.Replace("Dark", "Holy") // "  Holy Knight  "
name.Substring(2, 4)   // "Dark"
name.IndexOf("Knight")  // 7
name.StartsWith("  D")  // true

string csv = "sword,shield,potion";
string[] items = csv.Split(',');  // ["sword", "shield", "potion"]

string joined = string.Join(" | ", items); // "sword | shield | potion"
```

**Important:** String methods do not modify the original string. They return a **new** string. Strings in C# are immutable (unchangeable).

```csharp
string title = "dark quest";
title.ToUpper();                    // Returns "DARK QUEST" but title is still "dark quest"
string upperTitle = title.ToUpper(); // Now upperTitle is "DARK QUEST"
```

**Game examples:**

```csharp
// Parsing save data
string saveData = "warrior,15,2500";
string[] parts = saveData.Split(',');
string className = parts[0];  // "warrior"
// parts[1] and parts[2] would need int.Parse() to become numbers

// Formatting display text
string playerName = "  xDragonSlayer  ";
string cleanName = playerName.Trim();  // Remove extra spaces

// Checking input
string command = "Attack";
if (command.ToLower() == "attack")
{
    Console.WriteLine("You swing your sword!");
}

// Building formatted output
string[] inventory = { "Sword", "Shield", "Potion" };
string display = string.Join(", ", inventory);  // "Sword, Shield, Potion"
Console.WriteLine($"Inventory: {display}");
```

---

## Verbatim Strings (@"")

A **verbatim string** starts with `@` before the opening quote. It tells C# to treat backslashes as literal characters instead of escape sequences:

```csharp
string path = @"C:\Users\Player\saves\game.json";
// Without @: "C:\\Users\\Player\\saves\\game.json"

string multiLine = @"
    Welcome to the game!
    Press ENTER to start.
";
```

**Why this matters:**
- File paths on Windows use backslashes (`\`). Without `@`, you must double every backslash (`\\`)
- Verbatim strings can span multiple lines without needing `\n`
- Useful for long text blocks like game dialogue or ASCII art

```csharp
// File path -- much cleaner with @
string savePath = @"C:\GameData\saves\slot1.json";

// Multi-line dialogue
string dialogue = @"Old Wizard: Welcome, adventurer.
I have waited many years for someone brave enough
to enter the Dungeon of Shadows.";

// ASCII art
string logo = @"
  ____                   _
 / ___|_   _  ___  ___  | |_
| |  _| | | |/ _ \/ __| | __|
| |_| | |_| |  __/\__ \ | |_
 \____|\__,_|\___||___/  \__|
";
```

**Note:** Inside a verbatim string, if you need a literal double quote, write it twice: `@"She said ""hello"""` produces `She said "hello"`.

---

## Summary

| Concept              | Syntax / Example                        |
|----------------------|-----------------------------------------|
| Integer variable     | `int coins = 50;`                       |
| Float variable       | `float speed = 3.5f;`                   |
| String variable      | `string name = "Alice";`                |
| Boolean variable     | `bool isAlive = true;`                  |
| Constant             | `const int MaxHP = 100;`                |
| String interpolation | `$"Name: {name}, HP: {hp}"`            |
| String methods       | `.Trim()`, `.ToUpper()`, `.Contains()`  |
| Verbatim string      | `@"C:\path\to\file"`                    |
| Modify a variable    | `hp = hp - 10;`                         |
| Cast int to float    | `float x = (float)myInt;`              |
| Cast float to int    | `int x = (int)myFloat;`               |

---

## Next Steps

Run the demo in `project/`, then try the exercises in `exercises.md`.
