// ==============================================
// Lesson 03: Operators - Tutorial Demo
// ==============================================
// This program demonstrates all concepts from the tutorial.
// Run it with: dotnet run

// --- Arithmetic Operators ---
Console.WriteLine("=== Arithmetic Operators ===\n");

int a = 20;
int b = 6;

Console.WriteLine($"{a} + {b} = {a + b}");   // 26
Console.WriteLine($"{a} - {b} = {a - b}");   // 14
Console.WriteLine($"{a} * {b} = {a * b}");   // 120
Console.WriteLine($"{a} / {b} = {a / b}");   // 3 (integer division!)
Console.WriteLine($"{a} % {b} = {a % b}");   // 2 (remainder)

// --- Integer Division vs Float Division ---
Console.WriteLine("\n=== Integer vs Float Division ===\n");

int intResult = 20 / 6;
Console.WriteLine($"Integer: 20 / 6 = {intResult}");       // 3

float floatResult = 20.0f / 6;
Console.WriteLine($"Float:   20.0f / 6 = {floatResult}");  // 3.333333

float castResult = (float)a / b;
Console.WriteLine($"Cast:    (float)20 / 6 = {castResult}"); // 3.333333

// --- Modulus Operator ---
Console.WriteLine("\n=== Modulus Operator (%) ===\n");

Console.WriteLine($"10 % 3 = {10 % 3}");   // 1
Console.WriteLine($"15 % 5 = {15 % 5}");   // 0
Console.WriteLine($"7 % 2 = {7 % 2}");     // 1

// Even/odd check
int number = 7;
Console.WriteLine($"\nIs {number} odd? Remainder when divided by 2: {number % 2}");

// --- Shorthand Operators ---
Console.WriteLine("\n=== Shorthand Operators ===\n");

int hp = 100;
Console.WriteLine($"Starting hp: {hp}");

hp += 20;
Console.WriteLine($"hp += 20  ->  {hp}");   // 120

hp -= 30;
Console.WriteLine($"hp -= 30  ->  {hp}");   // 90

hp *= 2;
Console.WriteLine($"hp *= 2   ->  {hp}");   // 180

hp /= 3;
Console.WriteLine($"hp /= 3   ->  {hp}");   // 60

// --- Increment and Decrement ---
Console.WriteLine("\n=== Increment / Decrement ===\n");

int count = 0;
Console.WriteLine($"count starts at: {count}");
count++;
Console.WriteLine($"count++  ->  {count}");   // 1
count++;
Console.WriteLine($"count++  ->  {count}");   // 2
count--;
Console.WriteLine($"count--  ->  {count}");   // 1

// --- Operator Precedence ---
Console.WriteLine("\n=== Operator Precedence ===\n");

int result1 = 2 + 3 * 4;
Console.WriteLine($"2 + 3 * 4     = {result1}");    // 14 (not 20)

int result2 = (2 + 3) * 4;
Console.WriteLine($"(2 + 3) * 4   = {result2}");    // 20

int result3 = 10 - 2 * 3 + 1;
Console.WriteLine($"10 - 2 * 3 + 1 = {result3}");   // 5

// --- Game Examples ---
Console.WriteLine("\n=== Game: Damage Calculation ===\n");

int attack = 50;
int defense = 20;
int damage = attack - defense;
Console.WriteLine($"Attack {attack} - Defense {defense} = {damage} damage");

int critDamage = damage * 2;
Console.WriteLine($"Critical hit! {critDamage} damage!");

Console.WriteLine("\n=== Game: EXP and Leveling ===\n");

int exp = 350;
int expPerLevel = 100;
int level = exp / expPerLevel;
int remainingExp = exp % expPerLevel;
Console.WriteLine($"Total EXP: {exp}");
Console.WriteLine($"Level: {level}, Remaining EXP: {remainingExp}/{expPerLevel}");

Console.WriteLine("\n=== Game: Currency Conversion ===\n");

int totalCopper = 1234;
int gold = totalCopper / 100;
int silver = (totalCopper % 100) / 10;
int copper = totalCopper % 10;
Console.WriteLine($"{totalCopper} copper = {gold} gold, {silver} silver, {copper} copper");

Console.WriteLine("\n=== Demo Complete ===");
