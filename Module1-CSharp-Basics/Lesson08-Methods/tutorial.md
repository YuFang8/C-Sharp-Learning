# Lesson 08: Methods (Functions)

## Introduction

A **method** (also called a function) is a reusable block of code that performs a specific task. Instead of writing the same code over and over, you put it in a method and call it whenever you need it.

Think of methods like skills in a game: you define the skill once, then the character can use it any time.

**Why use methods?**
- **Reusability:** Write code once, use it many times
- **Organization:** Break a big program into smaller, manageable pieces
- **Readability:** Give a meaningful name to a block of code
- **Debugging:** Easier to find and fix problems in isolated methods

---

## 8.1 void Methods (No Return Value)

A `void` method performs an action but does not give back a value.

### Basic Method

```csharp
void SayHello()
{
    Console.WriteLine("Hello!");
    Console.WriteLine("Welcome to the game!");
}

// Call the method
SayHello();
SayHello();  // can call it as many times as you want
```

**Structure breakdown:**
- `void` -- this method does not return a value
- `SayHello` -- the method name (you choose this)
- `()` -- parentheses for parameters (empty means no parameters)
- `{ }` -- the method body containing the code to execute

---

## 8.2 Methods with Parameters

Parameters let you pass data into a method, making it flexible.

### One Parameter

```csharp
void Greet(string name)
{
    Console.WriteLine($"Hello, {name}!");
}

Greet("Alice");   // Output: Hello, Alice!
Greet("Bob");     // Output: Hello, Bob!
```

### Multiple Parameters

```csharp
void ShowDamage(string attacker, string target, int damage)
{
    Console.WriteLine($"{attacker} dealt {damage} damage to {target}!");
}

ShowDamage("Warrior", "Slime", 50);
ShowDamage("Mage", "Goblin", 80);
```

**Parameter vs Argument:**
- **Parameter:** The variable in the method definition (`string name`)
- **Argument:** The actual value passed when calling the method (`"Alice"`)

---

## 8.3 Methods with Return Values

When you want a method to calculate something and give the result back, use a return type instead of `void`.

### Returning a Value

```csharp
int CalculateDamage(int attack, int defense)
{
    int damage = attack - defense;
    if (damage < 0) damage = 0;
    return damage;
}

int result = CalculateDamage(50, 30);
Console.WriteLine($"Dealt {result} damage");  // Dealt 20 damage
```

**Key points:**
- Replace `void` with the return type (`int`, `string`, `bool`, `double`, etc.)
- Use the `return` keyword to send a value back
- The method stops executing when it hits `return`

### Returning a bool

```csharp
bool IsCritical(int critRate)
{
    Random random = new Random();
    return random.Next(100) < critRate;
}

if (IsCritical(20))  // 20% chance
{
    Console.WriteLine("Critical hit!");
}
```

### Returning a string

```csharp
string GetRank(int score)
{
    if (score >= 90) return "S";
    if (score >= 80) return "A";
    if (score >= 70) return "B";
    if (score >= 60) return "C";
    return "F";
}

Console.WriteLine($"Your rank: {GetRank(85)}");  // Your rank: A
```

---

## 8.4 Method Overloading (Brief Introduction)

You can have multiple methods with the **same name** but **different parameters**. The compiler chooses the right one based on what arguments you pass:

```csharp
void Heal(string name, int amount)
{
    Console.WriteLine($"{name} heals for {amount} HP!");
}

void Heal(string name)
{
    Console.WriteLine($"{name} heals for 50 HP!");  // default healing
}

Heal("Warrior", 100);  // calls the first version
Heal("Mage");           // calls the second version
```

This is called **method overloading**. The methods must differ in the number or types of parameters.

---

## 8.5 Optional Parameters and Default Values

Instead of writing multiple overloaded methods, you can give parameters **default values**. Parameters with defaults become optional when calling the method.

```csharp
// Parameters with default values are optional
static int CalculateDamage(int baseDamage, float multiplier = 1.0f, bool isCritical = false)
{
    int damage = (int)(baseDamage * multiplier);
    if (isCritical) damage *= 2;
    return damage;
}

// Call with different argument combinations
CalculateDamage(50);                      // baseDamage=50, multiplier=1.0, isCritical=false
CalculateDamage(50, 1.5f);               // baseDamage=50, multiplier=1.5, isCritical=false
CalculateDamage(50, 1.5f, true);         // baseDamage=50, multiplier=1.5, isCritical=true

// Named arguments (skip optional params)
CalculateDamage(50, isCritical: true);   // baseDamage=50, multiplier=1.0, isCritical=true
```

**Key rule:** Optional parameters must come **after** all required parameters in the method signature. You cannot put an optional parameter before a required one.

**Named arguments** let you skip over optional parameters you do not want to change. In the last example above, we skipped `multiplier` and only set `isCritical` by using the parameter name followed by a colon.

---

## 8.6 Error Handling with try-catch

When something goes wrong during program execution, C# throws an **exception**. Without handling, exceptions crash your program. The `try-catch` statement lets you handle errors gracefully.

### Basic try-catch

```csharp
// Without error handling -- crashes on bad input
// int value = int.Parse("abc");  // FormatException!

// With try-catch -- handle errors gracefully
try
{
    Console.Write("Enter a number: ");
    int value = int.Parse(Console.ReadLine());
    Console.WriteLine($"You entered {value}");
}
catch (FormatException)
{
    Console.WriteLine("That was not a valid number.");
}
catch (OverflowException)
{
    Console.WriteLine("Number is too large or too small.");
}
```

### try-catch-finally

The `finally` block always runs, whether or not an exception occurred. It is useful for cleanup:

```csharp
// try-catch-finally
try
{
    int result = 10 / 0;  // DivideByZeroException
}
catch (DivideByZeroException e)
{
    Console.WriteLine($"Error: {e.Message}");
}
finally
{
    // Always runs, whether or not an exception occurred
    Console.WriteLine("Calculation attempt finished.");
}
```

### Common Game Exceptions

```csharp
// NullReferenceException
string name = null;
// Console.WriteLine(name.Length);  // crashes

// IndexOutOfRangeException
int[] arr = { 1, 2, 3 };
// Console.WriteLine(arr[5]);  // crashes

// Throwing your own exceptions
static void SetHealth(int hp)
{
    if (hp < 0)
        throw new ArgumentException("Health cannot be negative");
}
```

**How to think about it:**
- `try` = the code that might fail
- `catch` = what to do if it fails (one catch block per exception type)
- `finally` = code that always runs, no matter what

**Tip:** Use specific exception types (`FormatException`, `DivideByZeroException`) rather than catching everything with `catch (Exception e)`. Catching all exceptions makes it harder to find real bugs.

**Godot note:** In Godot, `GD.PrintErr()` is also useful for logging errors to the output panel without crashing the game.

---

## 8.7 Local vs Class-Level Scope

Variables declared inside a method only exist within that method:

```csharp
void MethodA()
{
    int x = 10;  // x only exists inside MethodA
    Console.WriteLine(x);
}

void MethodB()
{
    // Console.WriteLine(x);  // ERROR: x does not exist here
    int x = 20;  // this is a DIFFERENT x, local to MethodB
    Console.WriteLine(x);
}
```

In top-level statements (like we have been using), variables declared at the top of the file are accessible by all local functions below them:

```csharp
int playerHP = 100;  // accessible to functions below

void TakeDamage(int damage)
{
    playerHP -= damage;  // can access playerHP
    Console.WriteLine($"HP: {playerHP}");
}

TakeDamage(30);  // HP: 70
TakeDamage(20);  // HP: 50
```

---

## 8.8 Game Utility Methods

Here are practical methods you might use in a game:

### Health Bar Display

```csharp
void ShowHealthBar(string name, int current, int max)
{
    int barLength = 20;
    int filled = (int)((float)current / max * barLength);

    string bar = new string('#', filled) + new string('-', barLength - filled);
    Console.WriteLine($"{name}: [{bar}] {current}/{max}");
}

ShowHealthBar("Player", 75, 100);
// Player: [###############-----] 75/100

ShowHealthBar("Enemy", 30, 80);
// Enemy:  [#######-------------] 30/80
```

### Random Damage Calculator

```csharp
Random rng = new Random();

int RandomDamage(int baseAttack, int variance)
{
    return baseAttack + rng.Next(-variance, variance + 1);
}

int dmg = RandomDamage(20, 5);
// Returns a random value between 15 and 25
```

### Drop Chance

```csharp
bool TryGetDrop(int dropRate)
{
    return rng.Next(100) < dropRate;
}

if (TryGetDrop(30))  // 30% drop chance
{
    Console.WriteLine("Dropped an item!");
}
else
{
    Console.WriteLine("No drop this time.");
}
```

---

## Summary

| Concept               | Syntax                                              |
|-----------------------|-----------------------------------------------------|
| void method           | `void MethodName() { }`                             |
| Method with params    | `void Attack(string name, int power) { }`           |
| Method with return    | `int Calculate(int a, int b) { return a + b; }`     |
| Call a method         | `MethodName(arg1, arg2);`                            |
| Store return value    | `int result = Calculate(10, 5);`                     |
| Method overloading    | Same name, different parameters                      |
| Optional parameter    | `void Heal(int amount = 50) { }`                    |
| Named argument        | `CalculateDamage(50, isCritical: true);`            |
| try-catch             | `try { } catch (ExceptionType e) { }`              |
| try-catch-finally     | `try { } catch { } finally { }`                    |
| Throw exception       | `throw new ArgumentException("message");`           |
| return keyword        | Sends a value back and exits the method              |

---

## Next Steps

Try running the project in the `project/` folder, then attempt the exercises in `exercises.md`. Check your answers against `solutions/Program.cs` when you are done.
