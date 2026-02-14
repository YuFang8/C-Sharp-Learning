# Lesson 01: Hello World

## What is Programming?

Programming is writing instructions for a computer to follow. Just like a recipe tells a chef what to do step by step, a program tells a computer what to do step by step.

**What is C#?**

C# (pronounced "C sharp") is a programming language created by Microsoft. It is widely used for:
- Game development (Unity and Godot game engines)
- Desktop applications
- Web applications
- Mobile apps

C# is a great first language because it is readable, well-structured, and has excellent documentation.

---

## Your First Program: Console.WriteLine()

The most basic thing a program can do is display text on the screen. In C#, we use `Console.WriteLine()` to print a line of text:

```csharp
Console.WriteLine("Hello, World!");
```

**How it works:**
- `Console` refers to the terminal/command-line window
- `.WriteLine()` is a command that prints text and moves to the next line
- The text inside the double quotes `" "` is what gets printed
- Every statement ends with a semicolon `;`

There is also `Console.Write()` (without "Line") which prints text but does NOT move to the next line:

```csharp
Console.Write("Hello, ");
Console.Write("World!");
// Output: Hello, World!   (all on one line)
```

Compare with `Console.WriteLine()`:

```csharp
Console.WriteLine("Hello, ");
Console.WriteLine("World!");
// Output:
// Hello,
// World!
```

---

## Creating and Running a .NET Console Project

To create a new console project:

```bash
dotnet new console -n MyProject
cd MyProject
dotnet run
```

This creates a folder with a `.csproj` file and a `Program.cs` file. The `Program.cs` file is where you write your code.

To build without running:

```bash
dotnet build
```

To run your program:

```bash
dotnet run
```

---

## String Basics

A **string** is a piece of text. In C#, strings are enclosed in double quotes:

```csharp
Console.WriteLine("This is a string");
Console.WriteLine("Numbers in quotes are also strings: 123");
```

### Escape Characters

Sometimes you need special characters in your strings. Use a backslash `\` followed by a character:

| Escape Sequence | Meaning        | Example Output    |
|-----------------|----------------|-------------------|
| `\n`            | New line       | Line1 (newline) Line2 |
| `\t`            | Tab            | Name    Age       |
| `\\`            | Backslash      | C:\Users          |
| `\"`            | Double quote   | He said "hello"   |

```csharp
Console.WriteLine("Line 1\nLine 2\nLine 3");
// Output:
// Line 1
// Line 2
// Line 3

Console.WriteLine("Name:\tAlice\nAge:\t25");
// Output:
// Name:   Alice
// Age:    25

Console.WriteLine("She said \"Hello!\"");
// Output: She said "Hello!"

Console.WriteLine("File path: C:\\Users\\Documents");
// Output: File path: C:\Users\Documents
```

---

## Comments

Comments are notes in your code that the computer ignores. They help you (and others) understand what the code does.

### Single-line comments: `//`

```csharp
// This is a comment - the computer ignores this line
Console.WriteLine("Hello!");  // You can also put comments at the end of a line
```

### Multi-line comments: `/* */`

```csharp
/* This is a multi-line comment.
   It can span several lines.
   Everything between the markers is ignored. */
Console.WriteLine("Hello!");
```

### When to Use Comments

- Explain **why** you wrote something, not what it does
- Mark sections of your code
- Temporarily disable code for testing

```csharp
// Calculate damage after armor reduction
int finalDamage = baseDamage - armorValue;

// Console.WriteLine("Debug: " + finalDamage);  // Temporarily disabled
```

---

## Summary

| Concept               | Syntax                          |
|-----------------------|---------------------------------|
| Print with newline    | `Console.WriteLine("text");`    |
| Print without newline | `Console.Write("text");`        |
| New line in string    | `\n`                            |
| Tab in string         | `\t`                            |
| Single-line comment   | `// comment`                    |
| Multi-line comment    | `/* comment */`                 |

---

## Next Steps

Try running the project in the `project/` folder, then attempt the exercises in `exercises.md`. Check your answers against `solutions/Program.cs` when you are done.
