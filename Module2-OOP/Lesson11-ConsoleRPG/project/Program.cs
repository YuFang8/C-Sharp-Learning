using System;
using System.Collections.Generic;

// =============================================
// Lesson 11: Console RPG -- Base Game
// A complete turn-based RPG adventure
// =============================================

// ===== Character Base Class =====
class Character
{
    public string Name { get; set; }
    public int HP { get; set; }
    public int MaxHP { get; set; }
    public int Attack { get; set; }

    public bool IsAlive => HP > 0;

    public Character(string name, int maxHP, int attack)
    {
        Name = name;
        MaxHP = maxHP;
        HP = maxHP;
        Attack = attack;
    }

    public virtual int CalculateDamage()
    {
        Random rand = new Random();
        int damage = Attack + rand.Next(-3, 4);
        return damage < 1 ? 1 : damage;
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        if (HP < 0) HP = 0;
    }

    public void ShowStatus()
    {
        int barLen = 20;
        int filled = MaxHP > 0 ? (int)((float)HP / MaxHP * barLen) : 0;
        string bar = new string('#', filled) + new string('-', barLen - filled);
        Console.WriteLine($"  {Name}: [{bar}] {HP}/{MaxHP}");
    }
}

// ===== Player Class =====
class Player : Character
{
    public int Gold { get; set; }
    public int Potions { get; set; }
    public int Level { get; set; }
    public int Exp { get; set; }

    public Player(string name) : base(name, 100, 20)
    {
        Gold = 50;
        Potions = 3;
        Level = 1;
        Exp = 0;
    }

    public void UsePotion()
    {
        if (Potions > 0)
        {
            Potions--;
            int heal = 30;
            HP += heal;
            if (HP > MaxHP) HP = MaxHP;
            Console.WriteLine($"  Used potion! Restored {heal} HP. Potions left: {Potions}");
        }
        else
        {
            Console.WriteLine("  No potions left!");
        }
    }

    public void GainExp(int amount)
    {
        Exp += amount;
        Console.WriteLine($"  Gained {amount} experience!");

        while (Exp >= Level * 100)
        {
            Exp -= Level * 100;
            Level++;
            MaxHP += 20;
            HP = MaxHP;
            Attack += 5;
            Console.WriteLine();
            Console.WriteLine("  ****************************************");
            Console.WriteLine($"  *  LEVEL UP! You are now level {Level}!  ");
            Console.WriteLine($"  *  HP: {MaxHP} (+20)  Attack: {Attack} (+5)");
            Console.WriteLine("  ****************************************");
        }
    }

    public void ShowFullStatus()
    {
        Console.WriteLine();
        Console.WriteLine($"  ===== {Name} =====");
        Console.WriteLine($"  Level: {Level}    Exp: {Exp}/{Level * 100}");
        ShowStatus();
        Console.WriteLine($"  Attack: {Attack}    Gold: {Gold}    Potions: {Potions}");
    }
}

// ===== Enemy Class =====
class Enemy : Character
{
    public int ExpReward { get; set; }
    public int GoldReward { get; set; }

    public Enemy(string name, int hp, int attack, int exp, int gold)
        : base(name, hp, attack)
    {
        ExpReward = exp;
        GoldReward = gold;
    }
}

// ===== Main Game =====
class Game
{
    static Player player;
    static Random random = new Random();
    static bool isRunning = true;

    static string[] enemyNames = { "Slime", "Goblin", "Wolf", "Skeleton", "Bat", "Spider", "Rat" };

    static void Main()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("       SIMPLE RPG ADVENTURE");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("  A text-based RPG where you explore,");
        Console.WriteLine("  fight monsters, and grow stronger!");
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine();

        Console.Write("  Enter your character name: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            name = "Hero";
        }

        player = new Player(name);

        Console.WriteLine();
        Console.WriteLine($"  Welcome, brave {player.Name}!");
        Console.WriteLine("  Your adventure begins...");
        Console.WriteLine();

        // Main game loop
        while (isRunning && player.IsAlive)
        {
            ShowMainMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Explore();
                    break;
                case "2":
                    Rest();
                    break;
                case "3":
                    Shop();
                    break;
                case "4":
                    player.ShowFullStatus();
                    break;
                case "5":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("  Invalid choice! Please enter 1-5.");
                    break;
            }
        }

        // Game over
        Console.WriteLine();
        Console.WriteLine("========================================");
        if (!player.IsAlive)
        {
            Console.WriteLine("  You have been defeated... Game Over!");
            Console.WriteLine($"  Final Level: {player.Level}");
            Console.WriteLine($"  Gold Collected: {player.Gold}");
        }
        else
        {
            Console.WriteLine("  Thanks for playing!");
            Console.WriteLine($"  Final Stats: Level {player.Level}, {player.Gold} gold");
        }
        Console.WriteLine("========================================");
    }

    static void ShowMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("  ====================");
        Console.WriteLine("  1. Explore");
        Console.WriteLine("  2. Rest");
        Console.WriteLine("  3. Shop");
        Console.WriteLine("  4. View Status");
        Console.WriteLine("  5. Quit Game");
        Console.WriteLine("  ====================");
        Console.Write("  Choose: ");
    }

    // --- Exploration ---
    static void Explore()
    {
        Console.WriteLine();
        Console.WriteLine("  You venture out into the wilderness...");
        Console.WriteLine();

        int eventType = random.Next(100);

        if (eventType < 60)
        {
            // 60% chance: enemy encounter
            Enemy enemy = GenerateEnemy();
            Battle(enemy);
        }
        else if (eventType < 80)
        {
            // 20% chance: treasure
            int gold = random.Next(10, 31);
            player.Gold += gold;
            Console.WriteLine($"  You found a treasure chest! Got {gold} gold!");
        }
        else if (eventType < 90)
        {
            // 10% chance: found a potion
            player.Potions++;
            Console.WriteLine("  You found a potion on the ground! Potions +1");
        }
        else
        {
            // 10% chance: nothing
            Console.WriteLine("  A peaceful walk. Nothing happened.");
        }
    }

    static Enemy GenerateEnemy()
    {
        string name = enemyNames[random.Next(enemyNames.Length)];
        int hp = 30 + player.Level * 10 + random.Next(20);
        int attack = 5 + player.Level * 2 + random.Next(5);
        int exp = 20 + player.Level * 5;
        int gold = 10 + random.Next(20);

        return new Enemy(name, hp, attack, exp, gold);
    }

    // --- Battle System ---
    static void Battle(Enemy enemy)
    {
        Console.WriteLine($"  A wild {enemy.Name} appears!");
        Console.WriteLine($"  {enemy.Name} - HP: {enemy.HP}, ATK: {enemy.Attack}");
        Console.WriteLine();

        while (player.IsAlive && enemy.IsAlive)
        {
            // Show status bars
            player.ShowStatus();
            enemy.ShowStatus();
            Console.WriteLine();

            // Player action
            Console.WriteLine("  1. Attack  2. Potion  3. Run");
            Console.Write("  Choose: ");
            string action = Console.ReadLine();
            Console.WriteLine();

            switch (action)
            {
                case "1":
                    // Player attacks
                    int playerDamage = player.CalculateDamage();
                    enemy.TakeDamage(playerDamage);
                    Console.WriteLine($"  You attack {enemy.Name} for {playerDamage} damage!");
                    break;

                case "2":
                    // Use potion
                    player.UsePotion();
                    break;

                case "3":
                    // Try to flee
                    if (random.Next(100) < 50)
                    {
                        Console.WriteLine("  You successfully escaped!");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("  Failed to escape!");
                    }
                    break;

                default:
                    Console.WriteLine("  Invalid choice! You hesitate...");
                    break;
            }

            // Enemy attacks (if still alive)
            if (enemy.IsAlive)
            {
                int enemyDamage = enemy.CalculateDamage();
                player.TakeDamage(enemyDamage);
                Console.WriteLine($"  {enemy.Name} attacks you for {enemyDamage} damage!");
            }

            Console.WriteLine();
        }

        // Battle result
        if (!enemy.IsAlive)
        {
            Console.WriteLine($"  You defeated the {enemy.Name}!");
            player.Gold += enemy.GoldReward;
            Console.WriteLine($"  Got {enemy.GoldReward} gold!");
            player.GainExp(enemy.ExpReward);
        }
    }

    // --- Rest ---
    static void Rest()
    {
        int heal = random.Next(20, 41);
        player.HP += heal;
        if (player.HP > player.MaxHP) player.HP = player.MaxHP;
        Console.WriteLine();
        Console.WriteLine($"  You rest by a campfire. Restored {heal} HP.");
        Console.WriteLine($"  HP: {player.HP}/{player.MaxHP}");
    }

    // --- Shop ---
    static void Shop()
    {
        bool inShop = true;

        while (inShop)
        {
            Console.WriteLine();
            Console.WriteLine("  ===== SHOP =====");
            Console.WriteLine($"  Your gold: {player.Gold}");
            Console.WriteLine();
            Console.WriteLine("  1. Health Potion    - 30 gold  (Restores 30 HP)");
            Console.WriteLine("  2. Weapon Upgrade   - 100 gold (Attack +5)");
            Console.WriteLine("  3. Armor Upgrade    - 80 gold  (Max HP +20)");
            Console.WriteLine("  4. Leave Shop");
            Console.Write("  Choose: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    if (player.Gold >= 30)
                    {
                        player.Gold -= 30;
                        player.Potions++;
                        Console.WriteLine("  Bought a Health Potion! Potions: " + player.Potions);
                    }
                    else
                    {
                        Console.WriteLine("  Not enough gold!");
                    }
                    break;

                case "2":
                    if (player.Gold >= 100)
                    {
                        player.Gold -= 100;
                        player.Attack += 5;
                        Console.WriteLine($"  Weapon upgraded! Attack: {player.Attack}");
                    }
                    else
                    {
                        Console.WriteLine("  Not enough gold!");
                    }
                    break;

                case "3":
                    if (player.Gold >= 80)
                    {
                        player.Gold -= 80;
                        player.MaxHP += 20;
                        player.HP += 20;
                        if (player.HP > player.MaxHP) player.HP = player.MaxHP;
                        Console.WriteLine($"  Armor upgraded! Max HP: {player.MaxHP}");
                    }
                    else
                    {
                        Console.WriteLine("  Not enough gold!");
                    }
                    break;

                case "4":
                    inShop = false;
                    Console.WriteLine("  You leave the shop.");
                    break;

                default:
                    Console.WriteLine("  Invalid choice!");
                    break;
            }
        }
    }
}
