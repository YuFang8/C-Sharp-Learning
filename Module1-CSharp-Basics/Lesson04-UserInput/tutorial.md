# Lesson 04: User Input

## Console.ReadLine() - Getting Text Input

So far, all our data has been hardcoded. Now we will learn how to get input from the user. `Console.ReadLine()` reads one line of text that the user types:

```csharp
Console.WriteLine("What is your name?");
string name = Console.ReadLine();
Console.WriteLine($"Hello, {name}!");
```

**How it works:**
1. `Console.WriteLine()` prints the prompt
2. The program **pauses** and waits for the user to type something and press Enter
3. `Console.ReadLine()` returns what the user typed as a `string`
4. We store it in the variable `name`

---

## Getting Numeric Input

`Console.ReadLine()` always returns a `string`. If you need a number, you must convert it.

### Converting to int

Use `int.Parse()` or `Convert.ToInt32()`:

```csharp
Console.WriteLine("Enter your age:");
string input = Console.ReadLine();
int age = int.Parse(input);

Console.WriteLine($"You are {age} years old.");
Console.WriteLine($"In 10 years, you will be {age + 10}.");
```

You can also do it in one line:

```csharp
Console.WriteLine("Enter your level:");
int level = int.Parse(Console.ReadLine());
```

### Converting to float

Use `float.Parse()`:

```csharp
Console.WriteLine("Enter a temperature:");
float temp = float.Parse(Console.ReadLine());
Console.WriteLine($"The temperature is {temp} degrees.");
```

### int.Parse() vs Convert.ToInt32()

Both convert strings to integers, but they behave slightly differently:

```csharp
// These do the same thing for normal input:
int a = int.Parse("42");         // 42
int b = Convert.ToInt32("42");   // 42

// Difference with null:
// int.Parse(null) throws an error
// Convert.ToInt32(null) returns 0
```

For beginners, `int.Parse()` is the most common choice.

---

## The Input Flow

Every user-input interaction follows the same pattern:

```
1. Print a prompt (tell the user what to enter)
2. Read the input with Console.ReadLine()
3. Convert if needed (Parse to int or float)
4. Use the value
```

```csharp
// Step 1: Prompt
Console.WriteLine("How many potions do you want to buy?");

// Step 2: Read
string input = Console.ReadLine();

// Step 3: Convert
int quantity = int.Parse(input);

// Step 4: Use
int cost = quantity * 50;
Console.WriteLine($"That will be {cost} gold for {quantity} potions.");
```

---

## Practical Example: Character Creation System

Here is a complete character creation system that combines everything we have learned:

```csharp
Console.WriteLine("=== Character Creation System ===\n");

// Get character name (string - no conversion needed)
Console.WriteLine("Enter your character name:");
string charName = Console.ReadLine();

// Get class selection (need to convert to int)
Console.WriteLine("Choose a class (1=Warrior, 2=Mage, 3=Archer):");
int classChoice = int.Parse(Console.ReadLine());

// Set stats based on class
string className = "";
int hp = 0;
int mp = 0;
int attack = 0;

if (classChoice == 1)
{
    className = "Warrior";
    hp = 150;
    mp = 30;
    attack = 25;
}
else if (classChoice == 2)
{
    className = "Mage";
    hp = 80;
    mp = 150;
    attack = 35;
}
else
{
    className = "Archer";
    hp = 100;
    mp = 60;
    attack = 30;
}

// Display the character
Console.WriteLine($"\n=== Character Created ===");
Console.WriteLine($"Name:   {charName}");
Console.WriteLine($"Class:  {className}");
Console.WriteLine($"HP:     {hp}");
Console.WriteLine($"MP:     {mp}");
Console.WriteLine($"Attack: {attack}");
```

**Note:** This example uses `if/else` which we have not covered yet. For now, just understand that it chooses different stats based on the player's input. We will learn `if/else` in detail in Lesson 05.

---

## Important Notes About User Input

1. **The program pauses** at every `Console.ReadLine()` until the user presses Enter
2. **ReadLine always returns a string** - you must convert to `int` or `float` if you need a number
3. **Invalid input causes crashes** - if the user types "abc" and you try `int.Parse("abc")`, the program crashes. We will learn how to handle this later.
4. **ReadLine can return null** - in rare cases (like piped input), `Console.ReadLine()` can return null. For now, this is not a concern for interactive programs.

---

## Safe Input with TryParse

Earlier we mentioned that `int.Parse()` crashes when the user types something that is not a number. In real programs, you should always handle bad input gracefully. This is where `TryParse` comes in.

### The Problem with Parse

```csharp
Console.Write("Enter your level: ");
string input = Console.ReadLine();

// int.Parse crashes on invalid input
// int level = int.Parse(input);  // throws FormatException if input is "abc"
```

### The TryParse Solution

`TryParse` attempts to convert the string and returns `true` if it succeeds or `false` if it fails -- without crashing:

```csharp
Console.Write("Enter your level: ");
string input = Console.ReadLine();

// TryParse is safer -- returns true/false
if (int.TryParse(input, out int level))
{
    Console.WriteLine($"Your level is {level}");
}
else
{
    Console.WriteLine("That is not a valid number!");
}
```

**How it works:**
- `int.TryParse(input, out int level)` tries to convert `input` to an integer
- If the conversion succeeds, it stores the result in `level` and returns `true`
- If the conversion fails, `level` is set to `0` and it returns `false`
- The `out` keyword means TryParse creates and assigns the variable for you

### Loop Until Valid Input

A common pattern is to keep asking until the user gives a valid answer:

```csharp
// Loop until valid input
int age;
while (true)
{
    Console.Write("Enter age: ");
    if (int.TryParse(Console.ReadLine(), out age) && age > 0 && age < 150)
        break;
    Console.WriteLine("Invalid input. Try again.");
}
```

This loop will repeat the prompt until the user enters a valid integer between 1 and 149. The `&&` operators let you add extra validation beyond just "is it a number?"

### Other TryParse Methods

The same pattern works for other numeric types:

```csharp
// float.TryParse
if (float.TryParse(input, out float speed))
{
    Console.WriteLine($"Speed set to {speed}");
}

// double.TryParse
if (double.TryParse(input, out double distance))
{
    Console.WriteLine($"Distance: {distance}");
}
```

**Rule of thumb:** Use `int.Parse()` only when you are 100% sure the input is a valid number (e.g., it came from your own code, not from a user). Use `int.TryParse()` whenever the input comes from a user or an external source.

---

## Summary

| Concept             | Syntax                                      |
|---------------------|---------------------------------------------|
| Read text input     | `string name = Console.ReadLine();`         |
| Convert to int      | `int num = int.Parse(Console.ReadLine());`  |
| Convert to float    | `float f = float.Parse(Console.ReadLine());`|
| Alternative int     | `int num = Convert.ToInt32(input);`         |
| Safe int parse      | `int.TryParse(input, out int num)`          |
| Safe float parse    | `float.TryParse(input, out float num)`      |

---

## Next Steps

Run the demo in `project/` (it is an interactive character creation system), then try the exercises in `exercises.md`.
