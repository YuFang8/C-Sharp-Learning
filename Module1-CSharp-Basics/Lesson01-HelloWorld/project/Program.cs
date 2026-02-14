// ==============================================
// Lesson 01: Hello World - Tutorial Demo
// ==============================================
// This program demonstrates all concepts from the tutorial.
// Run it with: dotnet run

// --- Basic Output ---
Console.WriteLine("Hello, World!");
Console.WriteLine("Welcome to C# programming!");

// --- Console.Write vs Console.WriteLine ---
Console.Write("\nConsole.Write: ");
Console.Write("These ");
Console.Write("are ");
Console.Write("on ");
Console.Write("one ");
Console.WriteLine("line.");  // WriteLine at the end to finish the line

Console.WriteLine("Console.WriteLine: Each call");
Console.WriteLine("gets its own line.");

// --- Escape Characters ---
Console.WriteLine("\n--- Escape Characters ---");
Console.WriteLine("New line example:\nThis is line 1\nThis is line 2\nThis is line 3");
Console.WriteLine("\nTab example:\nName:\tAlice\nAge:\t25\nCity:\tNew York");
Console.WriteLine("\nQuotes example: She said \"Hello!\"");
Console.WriteLine("Backslash example: C:\\Users\\Documents\\Games");

// --- Using Comments ---
// This is a single-line comment. The computer ignores it.

/* This is a multi-line comment.
   It can span multiple lines.
   Very useful for longer explanations. */

Console.WriteLine("\n--- Putting It All Together ---");
Console.WriteLine("================================");
Console.WriteLine("  Welcome to My First Program!  ");
Console.WriteLine("================================");
Console.WriteLine("Today we learned:");
Console.WriteLine("  1. Console.WriteLine()");
Console.WriteLine("  2. Console.Write()");
Console.WriteLine("  3. Escape characters (\\n, \\t, \\\", \\\\)");
Console.WriteLine("  4. Comments (// and /* */)");
Console.WriteLine("================================");
