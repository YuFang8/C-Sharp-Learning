// Lesson 06 Demo: Loops
// =====================
// This demo shows a countdown timer and a gacha pull system.

Random random = new Random();

// --- Countdown Timer ---
Console.WriteLine("=== Game Starting ===\n");

for (int i = 5; i >= 1; i--)
{
    Console.WriteLine($"  {i}...");
}
Console.WriteLine("  GO!\n");

// --- Enemy Spawn Wave ---
Console.WriteLine("=== Enemy Wave ===\n");

string[] enemyTypes = { "Slime", "Goblin", "Wolf", "Skeleton", "Bat" };

for (int i = 0; i < enemyTypes.Length; i++)
{
    Console.WriteLine($"  Enemy #{i + 1}: {enemyTypes[i]} appeared!");
}

// --- Gacha Pull System ---
Console.WriteLine("\n=== 10-Pull Gacha ===\n");

int legendaryCount = 0;
int epicCount = 0;
int rareCount = 0;
int commonCount = 0;

for (int i = 1; i <= 10; i++)
{
    int luck = random.Next(1, 101);  // 1 to 100

    if (luck > 95)
    {
        Console.WriteLine($"  Pull {i,2}: [***] Legendary!");
        legendaryCount++;
    }
    else if (luck > 80)
    {
        Console.WriteLine($"  Pull {i,2}: [** ] Epic");
        epicCount++;
    }
    else if (luck > 50)
    {
        Console.WriteLine($"  Pull {i,2}: [*  ] Rare");
        rareCount++;
    }
    else
    {
        Console.WriteLine($"  Pull {i,2}: [   ] Common");
        commonCount++;
    }
}

Console.WriteLine($"\n  Summary: {legendaryCount} Legendary, {epicCount} Epic, {rareCount} Rare, {commonCount} Common");

// --- Star Pattern with Nested Loops ---
Console.WriteLine("\n=== Star Patterns ===\n");

Console.WriteLine("Right triangle:");
for (int row = 1; row <= 5; row++)
{
    for (int col = 1; col <= row; col++)
    {
        Console.Write("* ");
    }
    Console.WriteLine();
}

Console.WriteLine("\nPyramid:");
for (int row = 1; row <= 5; row++)
{
    // Print leading spaces
    for (int space = 1; space <= 5 - row; space++)
    {
        Console.Write(" ");
    }
    // Print stars
    for (int star = 1; star <= 2 * row - 1; star++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

// --- while Loop: HP Drain ---
Console.WriteLine("\n=== HP Drain Demo (while loop) ===\n");

int hp = 100;
int tick = 0;

while (hp > 0)
{
    tick++;
    int poisonDamage = random.Next(10, 26);  // 10-25 poison damage
    hp -= poisonDamage;
    if (hp < 0) hp = 0;
    Console.WriteLine($"  Tick {tick}: Poison deals {poisonDamage} damage. HP: {hp}");
}
Console.WriteLine("  Player has been defeated by poison!");

// --- break and continue Demo ---
Console.WriteLine("\n=== Loot Search (break demo) ===\n");

string[] chests = { "Empty", "Empty", "Gold", "Empty", "Legendary Sword", "Empty" };

for (int i = 0; i < chests.Length; i++)
{
    Console.WriteLine($"  Opening chest {i + 1}...");

    if (chests[i] == "Empty")
    {
        Console.WriteLine("    Nothing here.");
        continue;  // skip to next chest
    }

    Console.WriteLine($"    Found: {chests[i]}!");

    if (chests[i] == "Legendary Sword")
    {
        Console.WriteLine("    Legendary item found! Stop searching.");
        break;  // stop opening chests
    }
}

Console.WriteLine("\n=== Demo Complete ===");
