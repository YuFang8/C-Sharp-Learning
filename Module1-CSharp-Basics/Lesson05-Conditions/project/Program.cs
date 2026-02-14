// Lesson 05 Demo: Conditions (if/else)
// =====================================
// This demo shows a battle scenario with crit chance and score rating.

Random random = new Random();

// --- Battle Setup ---
Console.WriteLine("=== Battle Demo ===\n");

int playerAttack = 50;
int playerDefense = 30;
int enemyAttack = 40;
int enemyDefense = 10;
int enemyHP = 100;
int playerHP = 100;

// --- Player's Turn ---
Console.WriteLine("--- Your Turn ---");

int damage = playerAttack - enemyDefense;
bool isCrit = random.Next(100) < 20;  // 20% crit rate

if (isCrit)
{
    damage *= 2;
    Console.WriteLine("** CRITICAL HIT! **");
}

if (damage < 0) damage = 0;

enemyHP -= damage;
Console.WriteLine($"You dealt {damage} damage to the enemy!");
Console.WriteLine($"Enemy HP: {enemyHP}");

// --- Enemy's Turn ---
Console.WriteLine("\n--- Enemy's Turn ---");

int enemyDamage = enemyAttack - playerDefense;
bool enemyCrit = random.Next(100) < 10;  // 10% crit rate

if (enemyCrit)
{
    enemyDamage *= 2;
    Console.WriteLine("** Enemy lands a CRITICAL HIT! **");
}

if (enemyDamage < 0) enemyDamage = 0;

playerHP -= enemyDamage;
Console.WriteLine($"Enemy dealt {enemyDamage} damage to you!");
Console.WriteLine($"Your HP: {playerHP}");

// --- Battle Result ---
Console.WriteLine("\n--- Battle Result ---");

if (enemyHP <= 0 && playerHP <= 0)
{
    Console.WriteLine("Double KO! Both fighters are down!");
}
else if (enemyHP <= 0)
{
    Console.WriteLine("Enemy defeated! You win!");
}
else if (playerHP <= 0)
{
    Console.WriteLine("You have been defeated... Game Over.");
}
else
{
    Console.WriteLine("Both fighters are still standing. The battle continues...");
}

// --- Score Rating ---
Console.WriteLine("\n=== Performance Rating ===\n");

int totalDamage = damage;
int score = 0;

// Calculate a performance score based on damage dealt and HP remaining
score += totalDamage;          // Points for damage dealt
score += playerHP / 2;        // Bonus for HP remaining
if (isCrit) score += 20;      // Bonus for landing a crit

Console.WriteLine($"Damage dealt: {totalDamage}");
Console.WriteLine($"HP remaining: {playerHP}");
Console.WriteLine($"Performance score: {score}");

if (score >= 100)
{
    Console.WriteLine("Rating: S - Outstanding!");
}
else if (score >= 80)
{
    Console.WriteLine("Rating: A - Excellent!");
}
else if (score >= 60)
{
    Console.WriteLine("Rating: B - Good");
}
else if (score >= 40)
{
    Console.WriteLine("Rating: C - Average");
}
else
{
    Console.WriteLine("Rating: F - Needs improvement");
}

// --- Switch Demo: Battle Command ---
Console.WriteLine("\n=== Battle Command (switch demo) ===\n");

Console.WriteLine("Choose your action:");
Console.WriteLine("1. Attack");
Console.WriteLine("2. Defend");
Console.WriteLine("3. Heal");
Console.WriteLine("4. Run");
Console.Write("Enter choice (1-4): ");

string choice = Console.ReadLine()!;

switch (choice)
{
    case "1":
        Console.WriteLine("You swing your sword and strike the enemy!");
        break;
    case "2":
        Console.WriteLine("You raise your shield and brace for impact!");
        break;
    case "3":
        Console.WriteLine("You drink a healing potion and recover 30 HP!");
        break;
    case "4":
        Console.WriteLine("You turn and flee from the battle!");
        break;
    default:
        Console.WriteLine("Invalid choice! You hesitate and lose your turn.");
        break;
}

Console.WriteLine("\n=== Demo Complete ===");
