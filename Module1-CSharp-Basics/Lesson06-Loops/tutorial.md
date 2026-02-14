# Lesson 06: Loops

## Introduction

Loops let your program repeat actions. Instead of writing the same code ten times, you write it once and tell the computer to repeat it. Loops are essential for games -- spawning enemies, counting down timers, running turn-based combat, and much more.

---

## 6.1 for Loop

The `for` loop is used when you know how many times you want to repeat something.

### Structure

```csharp
for (initialization; condition; update)
{
    // code to repeat
}
```

- **Initialization:** Runs once before the loop starts (usually declares a counter)
- **Condition:** Checked before each iteration; loop continues while this is `true`
- **Update:** Runs after each iteration (usually increments the counter)

### Counting Up

```csharp
for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"Number: {i}");
}
// Output: Number: 1, Number: 2, Number: 3, Number: 4, Number: 5
```

Step by step:
1. `int i = 1` -- counter starts at 1
2. `i <= 5` -- is 1 <= 5? Yes, so run the body
3. Print "Number: 1"
4. `i++` -- counter becomes 2
5. `i <= 5` -- is 2 <= 5? Yes, so run the body again
6. ... continues until i becomes 6, then the condition is false and the loop stops

### Counting Down

```csharp
for (int i = 3; i >= 1; i--)
{
    Console.WriteLine(i);
}
Console.WriteLine("GO!");
// Output: 3, 2, 1, GO!
```

### Game Example: Spawning Enemies

```csharp
Console.WriteLine("=== Enemies Appear ===");
for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"Enemy #{i} appeared!");
}
```

---

## 6.2 while Loop

The `while` loop repeats as long as a condition is true. Use this when you do not know in advance how many iterations you need.

```csharp
int hp = 100;

while (hp > 0)
{
    Console.WriteLine($"Current HP: {hp}");
    hp -= 25;
}
Console.WriteLine("You died!");
```

**When to use `while` vs `for`:**
- Use `for` when you know the number of iterations (count from 1 to 10, process 5 items)
- Use `while` when you loop until a condition changes (keep playing until HP reaches 0, keep asking until valid input)

### Danger: Infinite Loops

If the condition never becomes `false`, the loop runs forever:

```csharp
// WARNING: This runs forever!
// while (true)
// {
//     Console.WriteLine("Infinite!");
// }
```

Always make sure something inside the loop changes the condition so the loop can eventually stop.

---

## 6.3 do-while Loop

Similar to `while`, but the body runs at least once before checking the condition:

```csharp
int guess;

do
{
    Console.Write("Enter a positive number: ");
    guess = int.Parse(Console.ReadLine()!);
} while (guess <= 0);

Console.WriteLine($"You entered: {guess}");
```

This is useful when you want to execute the code first, then decide whether to repeat. The most common use case is input validation.

---

## 6.4 break and continue

### break -- Exit the Loop Immediately

```csharp
for (int i = 1; i <= 10; i++)
{
    if (i == 5)
    {
        Console.WriteLine("Found 5, stopping!");
        break;
    }
    Console.WriteLine(i);
}
// Output: 1, 2, 3, 4, Found 5, stopping!
```

### continue -- Skip to the Next Iteration

```csharp
Console.WriteLine("Odd numbers only:");
for (int i = 1; i <= 10; i++)
{
    if (i % 2 == 0)  // if even number
    {
        continue;     // skip this iteration
    }
    Console.WriteLine(i);
}
// Output: 1, 3, 5, 7, 9
```

---

## 6.5 Nested Loops

You can put a loop inside another loop. The inner loop runs completely for each iteration of the outer loop:

```csharp
for (int row = 1; row <= 3; row++)
{
    for (int col = 1; col <= 4; col++)
    {
        Console.Write("* ");
    }
    Console.WriteLine();  // new line after each row
}
// Output:
// * * * *
// * * * *
// * * * *
```

### Game Example: Grid Map

```csharp
Console.WriteLine("=== 5x5 Map ===");
for (int y = 0; y < 5; y++)
{
    for (int x = 0; x < 5; x++)
    {
        if (x == 2 && y == 2)
            Console.Write("P ");  // Player position
        else
            Console.Write(". ");  // Empty tile
    }
    Console.WriteLine();
}
```

---

## 6.6 Game Examples

### Countdown Timer

```csharp
Console.WriteLine("=== Game Starting ===");
for (int i = 3; i >= 1; i--)
{
    Console.WriteLine($"{i}...");
}
Console.WriteLine("GO!\n");
```

### Gacha Pull System (10-Pull)

```csharp
Random random = new Random();
int legendaryCount = 0;
int epicCount = 0;

Console.WriteLine("=== 10-Pull Gacha ===");
for (int i = 1; i <= 10; i++)
{
    int luck = random.Next(1, 101);  // 1-100

    if (luck > 95)
    {
        Console.WriteLine($"Pull {i}: [***] Legendary!");
        legendaryCount++;
    }
    else if (luck > 80)
    {
        Console.WriteLine($"Pull {i}: [**]  Epic");
        epicCount++;
    }
    else if (luck > 50)
    {
        Console.WriteLine($"Pull {i}: [*]   Rare");
    }
    else
    {
        Console.WriteLine($"Pull {i}: [ ]   Common");
    }
}
Console.WriteLine($"\nResults: {legendaryCount} Legendary, {epicCount} Epic");
```

---

## Summary

| Concept        | Syntax                                          | Use When                            |
|----------------|-------------------------------------------------|-------------------------------------|
| for loop       | `for (int i = 0; i < n; i++) { }`              | Known number of iterations          |
| while loop     | `while (condition) { }`                         | Unknown iterations, check first     |
| do-while loop  | `do { } while (condition);`                     | Unknown iterations, run at least once|
| break          | `break;`                                        | Need to exit loop early             |
| continue       | `continue;`                                     | Need to skip current iteration      |
| Nested loops   | Loop inside a loop                              | 2D patterns, grids, tables          |

---

## Next Steps

Try running the project in the `project/` folder, then attempt the exercises in `exercises.md`. Check your answers against `solutions/Program.cs` when you are done.
