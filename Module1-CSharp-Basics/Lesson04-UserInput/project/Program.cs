// ==============================================
// Lesson 04: User Input - Tutorial Demo
// ==============================================
// This program is an interactive character creation system.
// Run it with: dotnet run
// You will need to type inputs and press Enter.

Console.WriteLine("========================================");
Console.WriteLine("      CHARACTER CREATION SYSTEM         ");
Console.WriteLine("========================================\n");

// --- Getting text input ---
Console.Write("Enter your character name: ");
string name = Console.ReadLine()!;

Console.WriteLine($"\nHello, {name}! Let's build your character.\n");

// --- Getting numeric input (int) ---
Console.Write("Choose a class (1=Warrior, 2=Mage, 3=Archer): ");
int classChoice = int.Parse(Console.ReadLine()!);

// Set stats based on class (uses if/else - preview of Lesson 05)
string className = "";
int baseHP = 0;
int baseMP = 0;
int baseAttack = 0;

if (classChoice == 1)
{
    className = "Warrior";
    baseHP = 150;
    baseMP = 30;
    baseAttack = 25;
}
else if (classChoice == 2)
{
    className = "Mage";
    baseHP = 80;
    baseMP = 150;
    baseAttack = 35;
}
else
{
    className = "Archer";
    baseHP = 100;
    baseMP = 60;
    baseAttack = 30;
}

Console.WriteLine($"\nYou chose: {className}\n");

// --- Getting numeric input (another int) ---
Console.Write("Enter starting level (1-10): ");
int level = int.Parse(Console.ReadLine()!);

// Calculate final stats based on level
int finalHP = baseHP + (level * 10);
int finalMP = baseMP + (level * 5);
int finalAttack = baseAttack + (level * 3);

// --- Getting float input ---
Console.Write("Enter luck multiplier (e.g., 1.5): ");
float luck = float.Parse(Console.ReadLine()!);
float critChance = 5.0f * luck;

// --- Display the final character ---
Console.WriteLine("\n========================================");
Console.WriteLine("         CHARACTER CREATED!             ");
Console.WriteLine("========================================");
Console.WriteLine($"  Name:        {name}");
Console.WriteLine($"  Class:       {className}");
Console.WriteLine($"  Level:       {level}");
Console.WriteLine($"  HP:          {finalHP}");
Console.WriteLine($"  MP:          {finalMP}");
Console.WriteLine($"  Attack:      {finalAttack}");
Console.WriteLine($"  Luck:        {luck}x");
Console.WriteLine($"  Crit Chance: {critChance:F1}%");
Console.WriteLine("========================================");
Console.WriteLine("\nYour adventure begins now! Good luck!");
