# Lesson 03: Operators

## Arithmetic Operators

C# supports the standard math operators you already know, plus a few extras:

| Operator | Name           | Example    | Result |
|----------|----------------|------------|--------|
| `+`      | Addition       | `20 + 6`   | `26`   |
| `-`      | Subtraction    | `20 - 6`   | `14`   |
| `*`      | Multiplication | `20 * 6`   | `120`  |
| `/`      | Division       | `20 / 6`   | `3`    |
| `%`      | Modulus (remainder) | `20 % 6` | `2` |

```csharp
int a = 20;
int b = 6;

Console.WriteLine($"{a} + {b} = {a + b}");   // 26
Console.WriteLine($"{a} - {b} = {a - b}");   // 14
Console.WriteLine($"{a} * {b} = {a * b}");   // 120
Console.WriteLine($"{a} / {b} = {a / b}");   // 3
Console.WriteLine($"{a} % {b} = {a % b}");   // 2
```

---

## Integer Division vs Float Division

This is one of the most common surprises for beginners:

```csharp
// Integer division: result is truncated (decimal part is dropped)
int result1 = 20 / 6;          // 3 (not 3.33!)
Console.WriteLine(result1);     // 3

// Float division: at least one operand must be a float
float result2 = 20.0f / 6;     // 3.333333
Console.WriteLine(result2);     // 3.333333

// Another way: cast one of the integers to float
int x = 20;
int y = 6;
float result3 = (float)x / y;  // 3.333333
```

**Rule of thumb:** If both operands are `int`, the result is `int` (truncated). If either operand is `float`, the result is `float`.

---

## The Modulus Operator (%)

The modulus operator returns the **remainder** after division. It is incredibly useful:

```csharp
Console.WriteLine(10 % 3);   // 1  (10 / 3 = 3 remainder 1)
Console.WriteLine(15 % 5);   // 0  (15 / 5 = 3 remainder 0)
Console.WriteLine(7 % 2);    // 1  (7 / 2 = 3 remainder 1)
```

**Common uses:**
- Check if a number is even or odd: `number % 2` (0 = even, 1 = odd)
- Calculate remaining experience for next level: `totalExp % expPerLevel`
- Convert total seconds into minutes and seconds
- Wrap around values (e.g., cycling through menu items)

---

## Shorthand Operators

Instead of writing `x = x + 5`, C# provides shorthand:

| Shorthand | Equivalent To     | Example                        |
|-----------|--------------------|--------------------------------|
| `+=`      | `x = x + value`   | `hp += 20;` (add 20 to hp)    |
| `-=`      | `x = x - value`   | `hp -= 30;` (subtract 30)     |
| `*=`      | `x = x * value`   | `hp *= 2;`  (double hp)       |
| `/=`      | `x = x / value`   | `hp /= 3;`  (divide by 3)     |
| `%=`      | `x = x % value`   | `hp %= 100;`(remainder by 100)|

```csharp
int hp = 100;

hp += 20;    // hp is now 120
hp -= 30;    // hp is now 90
hp *= 2;     // hp is now 180
hp /= 3;     // hp is now 60
```

### Increment and Decrement

The `++` and `--` operators add or subtract 1:

```csharp
int count = 0;
count++;     // count is now 1 (same as count = count + 1)
count++;     // count is now 2
count--;     // count is now 1 (same as count = count - 1)
```

---

## Operator Precedence

Just like in math, operators have an order of precedence:

1. `()` Parentheses (highest priority)
2. `*`, `/`, `%` (multiplication, division, modulus)
3. `+`, `-` (addition, subtraction)

```csharp
int result1 = 2 + 3 * 4;       // 14 (not 20!) -- multiplication first
int result2 = (2 + 3) * 4;     // 20 -- parentheses override precedence

int result3 = 10 - 2 * 3 + 1;  // 5  (10 - 6 + 1)
int result4 = 10 - 2 * (3 + 1);// 2  (10 - 8)
```

**Tip:** When in doubt, use parentheses to make your intent clear. Even if they are not required, they make code easier to read.

---

## Game Applications

### Damage Calculation

```csharp
int baseAttack = 50;
int weaponBonus = 15;
int enemyDefense = 20;

int totalAttack = baseAttack + weaponBonus;      // 65
int damage = totalAttack - enemyDefense;          // 45
Console.WriteLine($"You dealt {damage} damage!");

// Critical hit: double damage
int critDamage = damage * 2;                      // 90
Console.WriteLine($"Critical hit! {critDamage} damage!");
```

### Experience and Leveling

```csharp
int totalExp = 350;
int expPerLevel = 100;

int currentLevel = totalExp / expPerLevel;        // 3
int remainingExp = totalExp % expPerLevel;         // 50
int expToNextLevel = expPerLevel - remainingExp;   // 50

Console.WriteLine($"Level: {currentLevel}");
Console.WriteLine($"EXP: {remainingExp}/{expPerLevel}");
Console.WriteLine($"Need {expToNextLevel} more EXP to level up");
```

### Currency Conversion

```csharp
int totalCopper = 1234;
int gold = totalCopper / 100;           // 12
int silver = (totalCopper % 100) / 10;  // 3
int copper = totalCopper % 10;          // 4

Console.WriteLine($"{gold} gold, {silver} silver, {copper} copper");
```

---

## Math Class

C# provides a built-in `Math` class with common mathematical functions. You do not need to import anything -- it is always available.

```csharp
// Common Math methods
Math.Max(10, 20)        // 20 -- larger of two values
Math.Min(10, 20)        // 10 -- smaller of two values
Math.Abs(-15)           // 15 -- absolute value
Math.Round(3.7)         // 4  -- round to nearest integer
Math.Floor(3.9)         // 3  -- round down
Math.Ceiling(3.1)       // 4  -- round up
Math.Pow(2, 3)          // 8  -- 2 to the power of 3
Math.Sqrt(16)           // 4  -- square root
Math.Clamp(150, 0, 100) // 100 -- clamp value to range
```

**Return types:** Most `Math` methods return `double`. You may need to cast the result when working with `int` or `float`:

```csharp
double rounded = Math.Round(3.7);      // 4.0 (double)
int roundedInt = (int)Math.Round(3.7);  // 4 (int)
```

### Game Examples

```csharp
// Clamp health to valid range
int health = Math.Clamp(health + healAmount, 0, maxHealth);

// Calculate distance (simplified)
double distance = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

// Round damage display
int displayDamage = (int)Math.Round(rawDamage * multiplier);
```

```csharp
// Ensure damage is never negative
int finalDamage = Math.Max(attack - defense, 0);

// Pick the lower of two values for a damage cap
int cappedDamage = Math.Min(calculatedDamage, maxDamage);

// Absolute difference between two positions
int gap = Math.Abs(playerX - enemyX);
```

**Note about Godot:** In Godot C#, use `Mathf.Clamp()`, `Mathf.Abs()`, `Mathf.Round()`, etc. instead of `Math`. Godot provides its own `Mathf` wrapper that works with `float` directly, which is more convenient for game math. For console applications, use the standard `Math` class.

---

## Summary

| Concept              | Syntax / Example                        |
|----------------------|-----------------------------------------|
| Arithmetic           | `+`, `-`, `*`, `/`, `%`                 |
| Integer division     | `7 / 2` = `3` (truncated)              |
| Float division       | `7.0f / 2` = `3.5`                     |
| Shorthand            | `+=`, `-=`, `*=`, `/=`                  |
| Increment/Decrement  | `count++`, `count--`                    |
| Precedence           | `()` first, then `* / %`, then `+ -`   |
| Math.Max / Math.Min  | `Math.Max(a, b)`, `Math.Min(a, b)`     |
| Math.Clamp           | `Math.Clamp(value, min, max)`           |
| Math.Abs             | `Math.Abs(-15)` = `15`                  |
| Math.Round/Floor/Ceil| `Math.Round(3.7)`, `Math.Floor(3.9)`   |
| Math.Pow / Math.Sqrt | `Math.Pow(2, 3)`, `Math.Sqrt(16)`      |

---

## Next Steps

Run the demo in `project/`, then try the exercises in `exercises.md`.
