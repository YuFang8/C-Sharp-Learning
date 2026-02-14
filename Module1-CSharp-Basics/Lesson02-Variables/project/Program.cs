// ==============================================
// Lesson 02: Variables & Data Types - Tutorial Demo
// ==============================================
// This program demonstrates all concepts from the tutorial.
// Run it with: dotnet run

// --- The Four Essential Data Types ---
Console.WriteLine("=== Data Types Demo ===\n");

// 1. int - Whole numbers
int health = 100;
int coins = 50;
int level = 1;
Console.WriteLine($"Health: {health}, Coins: {coins}, Level: {level}");

// 2. float - Decimal numbers (note the 'f' suffix)
float speed = 5.5f;
float positionX = 100.0f;
float critChance = 0.25f;
Console.WriteLine($"Speed: {speed}, Position X: {positionX}, Crit Chance: {critChance}");

// 3. string - Text (in double quotes)
string playerName = "Hero";
string dialogue = "Welcome to the game world!";
Console.WriteLine($"Player: {playerName}");
Console.WriteLine($"NPC says: {dialogue}");

// 4. bool - True or false
bool isAlive = true;
bool hasKey = false;
Console.WriteLine($"Is Alive: {isAlive}, Has Key: {hasKey}");

// --- Variable Naming Examples ---
Console.WriteLine("\n=== Variable Naming ===\n");

int playerHealth = 100;    // camelCase (recommended)
int enemyCount = 5;        // descriptive name
int score2 = 0;            // can contain numbers

Console.WriteLine($"playerHealth = {playerHealth}");
Console.WriteLine($"enemyCount = {enemyCount}");
Console.WriteLine($"score2 = {score2}");

// --- String Interpolation ---
Console.WriteLine("\n=== String Interpolation ===\n");

string name = "Player One";
int hp = 100;
int attack = 25;
int gold = 500;

// Method 1: String concatenation (old way)
Console.WriteLine("Character: " + name + ", HP: " + hp);

// Method 2: String interpolation (recommended!)
Console.WriteLine($"Character: {name}");
Console.WriteLine($"HP: {hp}, Attack: {attack}, Gold: {gold}");
Console.WriteLine($"{name}'s attack power is {attack}, owns {gold} gold");

// Expressions inside braces
Console.WriteLine($"Double gold would be {gold * 2}");

// --- Modifying Variables ---
Console.WriteLine("\n=== Modifying Variables ===\n");

int currentHP = 100;
Console.WriteLine($"Starting HP: {currentHP}");

currentHP = 80;              // Direct assignment
Console.WriteLine($"After taking damage: {currentHP}");

currentHP = currentHP - 30;  // Subtract 30 more
Console.WriteLine($"Hit again: {currentHP}");

currentHP = currentHP + 20;  // Drink a potion
Console.WriteLine($"After potion: {currentHP}");

// --- Type Conversion ---
Console.WriteLine("\n=== Type Conversion ===\n");

// int to float
int wholeNumber = 42;
float asFloat = (float)wholeNumber;
Console.WriteLine($"int {wholeNumber} -> float {asFloat}");

// float to int (truncates, does not round)
float price = 19.99f;
int truncated = (int)price;
Console.WriteLine($"float {price} -> int {truncated} (truncated, not rounded)");

// Number to string
int score = 100;
string scoreText = score.ToString();
Console.WriteLine($"int {score} -> string \"{scoreText}\"");

Console.WriteLine("\n=== Demo Complete ===");
