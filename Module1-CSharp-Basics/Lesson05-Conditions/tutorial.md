# Lesson 05: Conditions (if/else)

## Introduction

Conditions let your program make decisions. Instead of always running the same code, your program can choose different paths based on whether something is true or false. This is one of the most fundamental concepts in programming.

Think of it like a game: "If the player's HP reaches 0, show Game Over. Otherwise, keep playing."

---

## 5.1 Basic if Statement

The simplest conditional: do something only when a condition is true.

```csharp
int hp = 30;

if (hp < 50)
{
    Console.WriteLine("WARNING: Health is low!");
}
```

**How it works:**
- The condition inside the parentheses `(hp < 50)` is evaluated
- If the condition is `true`, the code inside the curly braces `{ }` runs
- If the condition is `false`, the code block is skipped entirely

---

## 5.2 if-else Statement

When you want to do one thing if a condition is true, and a different thing if it is false:

```csharp
int currentHP = 0;

if (currentHP <= 0)
{
    Console.WriteLine("You died! Game Over!");
}
else
{
    Console.WriteLine("You are still alive, keep fighting!");
}
```

The `else` block runs only when the `if` condition is `false`. You always get exactly one of the two outcomes -- never both, never neither.

---

## 5.3 if-else if-else (Multiple Conditions)

When you need to check several conditions in sequence:

```csharp
int score = 85;

if (score >= 90)
{
    Console.WriteLine("Rating: S - Perfect!");
}
else if (score >= 80)
{
    Console.WriteLine("Rating: A - Excellent!");
}
else if (score >= 70)
{
    Console.WriteLine("Rating: B - Good");
}
else if (score >= 60)
{
    Console.WriteLine("Rating: C - Pass");
}
else
{
    Console.WriteLine("Rating: F - Fail");
}
```

**Key points:**
- Conditions are checked top to bottom
- As soon as one condition is `true`, its block runs and the rest are skipped
- The final `else` is a catch-all for when none of the conditions match
- Order matters! If you checked `score >= 60` first, a score of 95 would match it and stop there

---

## 5.4 Comparison Operators

These operators compare two values and return `true` or `false`:

| Operator | Meaning              | Example          | Result  |
|----------|----------------------|------------------|---------|
| `==`     | Equal to             | `10 == 10`       | `true`  |
| `!=`     | Not equal to         | `10 != 20`       | `true`  |
| `>`      | Greater than         | `10 > 20`        | `false` |
| `<`      | Less than            | `10 < 20`        | `true`  |
| `>=`     | Greater than or equal| `10 >= 10`       | `true`  |
| `<=`     | Less than or equal   | `10 <= 10`       | `true`  |

```csharp
int a = 10;
int b = 20;

Console.WriteLine(a == b);   // false
Console.WriteLine(a != b);   // true
Console.WriteLine(a > b);    // false
Console.WriteLine(a < b);    // true
Console.WriteLine(a >= 10);  // true
Console.WriteLine(a <= 10);  // true
```

**Common mistake:** Using `=` (assignment) instead of `==` (comparison). In C#, `=` assigns a value, while `==` checks for equality.

---

## 5.5 Logical Operators

Logical operators combine multiple conditions:

| Operator | Meaning | Description                          |
|----------|---------|--------------------------------------|
| `&&`     | AND     | Both conditions must be true         |
| `\|\|`   | OR      | At least one condition must be true  |
| `!`      | NOT     | Inverts true to false, false to true |

### AND (&&) -- both must be true

```csharp
int playerHP = 80;
int mp = 30;

if (playerHP > 50 && mp > 20)
{
    Console.WriteLine("Status: Good condition!");
}
```

### OR (||) -- at least one must be true

```csharp
if (playerHP < 30 || mp < 10)
{
    Console.WriteLine("Need to rest!");
}
```

### NOT (!) -- inverts the condition

```csharp
bool hasPotion = true;

if (!hasPotion)
{
    Console.WriteLine("No potions left!");
}
```

### Combining operators

You can use parentheses to group conditions:

```csharp
if ((playerHP < 50 || mp < 20) && hasPotion)
{
    Console.WriteLine("Recommend using a potion!");
}
```

This reads as: "If (HP is low OR MP is low) AND you have a potion, recommend using it."

---

## 5.6 Nested Conditions

You can put `if` statements inside other `if` statements:

```csharp
int level = 15;
bool hasKey = true;

if (level >= 10)
{
    Console.WriteLine("Level requirement met.");

    if (hasKey)
    {
        Console.WriteLine("You have the key. The gate opens!");
    }
    else
    {
        Console.WriteLine("You need a key to open this gate.");
    }
}
else
{
    Console.WriteLine("You must be at least level 10 to enter.");
}
```

**Tip:** Try not to nest too deeply (more than 2-3 levels). Deeply nested code is hard to read. You can often restructure with logical operators or early returns instead.

---

## 5.7 switch Statement

When you have a single variable that you want to compare against many specific values, `switch` is cleaner than a long chain of `if-else if`:

```csharp
string command = "attack";

switch (command)
{
    case "attack":
        Console.WriteLine("You swing your sword!");
        break;
    case "defend":
        Console.WriteLine("You raise your shield!");
        break;
    case "heal":
        Console.WriteLine("You drink a potion!");
        break;
    case "run":
        Console.WriteLine("You flee from battle!");
        break;
    default:
        Console.WriteLine("Unknown command!");
        break;
}
```

**Key points:**
- Each `case` checks for a specific value
- `break` exits the switch block (required in C#)
- `default` handles any value that does not match the cases
- Works well with `string`, `int`, `char`, and `enum` types

---

## 5.8 Enums

An **enum** (short for enumeration) defines a set of named constants. Instead of using plain strings or "magic numbers" to represent a fixed set of options, enums give you a type-safe way to express them.

### Defining and Using an Enum

```csharp
// Define an enum -- a set of named constants
enum WeaponType
{
    Sword,
    Bow,
    Staff,
    Dagger
}

// Using an enum
WeaponType equipped = WeaponType.Sword;

// Enum + switch is a natural pairing
switch (equipped)
{
    case WeaponType.Sword:
        Console.WriteLine("Melee attack! +10 STR");
        break;
    case WeaponType.Bow:
        Console.WriteLine("Ranged attack! +10 DEX");
        break;
    case WeaponType.Staff:
        Console.WriteLine("Magic attack! +10 INT");
        break;
    case WeaponType.Dagger:
        Console.WriteLine("Quick attack! +5 STR, +5 DEX");
        break;
}
```

### More Enum Examples

Enums are useful whenever you have a fixed set of related values:

```csharp
enum Direction { Up, Down, Left, Right }
enum GameState { MainMenu, Playing, Paused, GameOver }
enum Rarity { Common, Uncommon, Rare, Epic, Legendary }

// Comparing enums
if (currentState == GameState.Playing)
{
    // update game logic
}

// Enum to string
Console.WriteLine(equipped);          // "Sword"
Console.WriteLine(equipped.ToString()); // "Sword"

// Enum from string
WeaponType parsed = Enum.Parse<WeaponType>("Bow");
```

### Why Use Enums Instead of Strings?

Enums prevent invalid values. With strings, a typo like `"Sord"` instead of `"Sword"` compiles just fine but causes bugs at runtime. With enums, `WeaponType.Sord` would cause a compile error immediately -- the mistake is caught before you even run the program.

```csharp
// With strings -- typo compiles but causes a bug
string weapon = "Sord";  // No error, but "Sord" will never match any case

// With enums -- typo caught at compile time
// WeaponType weapon = WeaponType.Sord;  // ERROR: 'WeaponType' does not contain 'Sord'
```

**Note:** Enums are heavily used in Godot C# for built-in constants such as `Key.Escape`, `MouseButton.Left`, `JoyButton.A`, and many more. Understanding enums now will make working with Godot much easier.

---

## 5.9 Ternary Operator (Conditional Expression)

The ternary operator `? :` is a compact one-line alternative to a simple if-else. It evaluates a condition and returns one of two values:

```csharp
// Syntax: condition ? valueIfTrue : valueIfFalse

int health = 30;
string status = health > 50 ? "Healthy" : "Wounded";
Console.WriteLine(status);  // "Wounded"
```

This is equivalent to:
```csharp
string status;
if (health > 50)
    status = "Healthy";
else
    status = "Wounded";
```

**Game examples:**

```csharp
// Damage type based on weapon
int damage = hasFireSword ? baseDamage * 2 : baseDamage;

// Display text
Console.WriteLine(isAlive ? "Still fighting!" : "Game Over");

// Clamping a value
int hp = newHP > maxHP ? maxHP : newHP;
```

**When to use:**
- Simple assignments where the condition picks between two values
- Inline expressions in string interpolation: `$"HP: {hp} ({hp > 50 ? "OK" : "LOW"})"`

**When NOT to use:**
- Complex logic with multiple statements -- use if-else instead
- Nested ternaries (`a ? b ? c : d : e`) -- hard to read, avoid this

---

## 5.10 Game Example: Battle with Crit Chance and Score Rating

Here is a more complete example that combines several concepts:

```csharp
Random random = new Random();

int playerAttack = 50;
int enemyDefense = 10;
int enemyHP = 100;

Console.WriteLine("=== Battle Start ===\n");

// Calculate base damage
int damage = playerAttack - enemyDefense;

// 20% chance for critical hit
bool isCrit = random.Next(100) < 20;

if (isCrit)
{
    damage *= 2;
    Console.WriteLine("CRITICAL HIT!");
}

enemyHP -= damage;
Console.WriteLine($"You dealt {damage} damage to the enemy!");
Console.WriteLine($"Enemy remaining HP: {enemyHP}");

if (enemyHP <= 0)
{
    Console.WriteLine("\nEnemy defeated! You win!");
}
else
{
    Console.WriteLine("\nThe enemy is still fighting back...");
}

// Rate the player's performance
int score = damage;

if (score >= 80)
    Console.WriteLine("Performance: S Rank!");
else if (score >= 60)
    Console.WriteLine("Performance: A Rank!");
else if (score >= 40)
    Console.WriteLine("Performance: B Rank");
else
    Console.WriteLine("Performance: C Rank");
```

---

## Summary

| Concept                | Syntax                                      |
|------------------------|---------------------------------------------|
| Basic if               | `if (condition) { ... }`                    |
| if-else                | `if (condition) { ... } else { ... }`       |
| if-else if-else        | `if (...) { } else if (...) { } else { }`  |
| Equal / Not equal      | `==` / `!=`                                 |
| Greater / Less         | `>` / `<` / `>=` / `<=`                    |
| AND / OR / NOT         | `&&` / `\|\|` / `!`                        |
| switch                 | `switch (value) { case x: ... break; }`    |
| Enum (define)          | `enum WeaponType { Sword, Bow, Staff }`     |
| Enum (use)             | `WeaponType w = WeaponType.Sword;`          |
| Ternary operator       | `condition ? valueIfTrue : valueIfFalse`   |

---

## Next Steps

Try running the project in the `project/` folder, then attempt the exercises in `exercises.md`. Check your answers against `solutions/Program.cs` when you are done.
