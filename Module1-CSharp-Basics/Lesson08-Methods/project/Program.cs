// Lesson 08 Demo: Methods (Functions)
// ====================================
// This demo shows game utility methods in action.

Random rng = new Random();

// -----------------------------------------------
// Method Definitions
// -----------------------------------------------

// Display a health bar
void ShowHealthBar(string name, int current, int max)
{
    int barLength = 20;
    int filled = (int)((float)current / max * barLength);
    if (filled < 0) filled = 0;

    string bar = new string('#', filled) + new string('-', barLength - filled);
    Console.WriteLine($"  {name,-10}: [{bar}] {current}/{max}");
}

// Calculate random damage with variance
int RandomDamage(int baseAttack, int variance)
{
    return baseAttack + rng.Next(-variance, variance + 1);
}

// Check if a drop occurs
bool TryGetDrop(int dropRate)
{
    return rng.Next(100) < dropRate;
}

// Determine loot quality
string GetLootQuality()
{
    int roll = rng.Next(100);
    if (roll > 95) return "Legendary";
    if (roll > 80) return "Epic";
    if (roll > 60) return "Rare";
    if (roll > 30) return "Uncommon";
    return "Common";
}

// Print a separator line
void PrintSeparator()
{
    Console.WriteLine(new string('-', 40));
}

// Perform an attack and return remaining HP
int PerformAttack(string attackerName, int baseAttack, int variance,
                   string targetName, int targetHP, int targetMaxHP)
{
    int damage = RandomDamage(baseAttack, variance);
    bool isCrit = rng.Next(100) < 15;  // 15% crit rate

    if (isCrit)
    {
        damage = (int)(damage * 1.5);
        Console.WriteLine($"  ** {attackerName} lands a CRITICAL HIT on {targetName} for {damage} damage! **");
    }
    else
    {
        Console.WriteLine($"  {attackerName} attacks {targetName} for {damage} damage.");
    }

    int remainingHP = targetHP - damage;
    if (remainingHP < 0) remainingHP = 0;

    return remainingHP;
}

// -----------------------------------------------
// Demo: Game Utility Methods
// -----------------------------------------------
Console.WriteLine("=== Game Utility Methods Demo ===\n");

// --- Health Bar Demo ---
Console.WriteLine("--- Health Bars ---\n");
ShowHealthBar("Player", 100, 100);
ShowHealthBar("Player", 75, 100);
ShowHealthBar("Player", 50, 100);
ShowHealthBar("Player", 25, 100);
ShowHealthBar("Player", 5, 100);

// --- Random Damage Demo ---
Console.WriteLine("\n--- Random Damage (base: 20, variance: 5) ---\n");
for (int i = 1; i <= 5; i++)
{
    int dmg = RandomDamage(20, 5);
    Console.WriteLine($"  Hit {i}: {dmg} damage");
}

// --- Drop Chance Demo ---
Console.WriteLine("\n--- Loot Drops (30% drop rate, 10 attempts) ---\n");
int dropCount = 0;
for (int i = 1; i <= 10; i++)
{
    if (TryGetDrop(30))
    {
        string quality = GetLootQuality();
        Console.WriteLine($"  Attempt {i,2}: Dropped a {quality} item!");
        dropCount++;
    }
    else
    {
        Console.WriteLine($"  Attempt {i,2}: No drop.");
    }
}
Console.WriteLine($"\n  Total drops: {dropCount}/10");

// -----------------------------------------------
// Demo: Mini Battle Using Methods
// -----------------------------------------------
PrintSeparator();
Console.WriteLine("\n=== Mini Battle Demo ===\n");

string playerName = "Hero";
int playerHP = 100;
int playerMaxHP = 100;
int playerBaseAttack = 18;
int playerVariance = 5;

string enemyName = "Dark Knight";
int enemyHP = 120;
int enemyMaxHP = 120;
int enemyBaseAttack = 12;
int enemyVariance = 4;

Console.WriteLine("Battle begins!\n");
ShowHealthBar(playerName, playerHP, playerMaxHP);
ShowHealthBar(enemyName, enemyHP, enemyMaxHP);

int round = 0;

while (playerHP > 0 && enemyHP > 0)
{
    round++;
    Console.WriteLine($"\n--- Round {round} ---");

    // Player attacks
    enemyHP = PerformAttack(playerName, playerBaseAttack, playerVariance,
                            enemyName, enemyHP, enemyMaxHP);

    if (enemyHP <= 0)
    {
        Console.WriteLine($"\n  {enemyName} has been defeated!");
        break;
    }

    // Enemy attacks
    playerHP = PerformAttack(enemyName, enemyBaseAttack, enemyVariance,
                             playerName, playerHP, playerMaxHP);

    if (playerHP <= 0)
    {
        Console.WriteLine($"\n  {playerName} has fallen!");
        break;
    }

    // Show health bars
    Console.WriteLine();
    ShowHealthBar(playerName, playerHP, playerMaxHP);
    ShowHealthBar(enemyName, enemyHP, enemyMaxHP);
}

// --- Battle Result ---
Console.WriteLine("\n--- Battle Result ---\n");

if (playerHP > 0)
{
    Console.WriteLine($"  Victory! {playerName} wins with {playerHP}/{playerMaxHP} HP remaining.");

    // Check for loot drop
    Console.WriteLine();
    if (TryGetDrop(50))
    {
        string quality = GetLootQuality();
        Console.WriteLine($"  {enemyName} dropped a {quality} item!");
    }
    else
    {
        Console.WriteLine($"  {enemyName} dropped nothing.");
    }
}
else
{
    Console.WriteLine($"  Defeat! {enemyName} wins. Game Over.");
}

Console.WriteLine("\n=== Demo Complete ===");
