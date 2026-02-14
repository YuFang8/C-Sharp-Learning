using System;

// =============================================
// Lesson 09: Classes and Objects -- Demo
// Player and Enemy classes interacting
// =============================================

class Player
{
    // Private backing fields
    private int _hp;
    private int _maxHP;

    // Auto-properties
    public string Name { get; set; }
    public int Attack { get; set; }

    // Full property with validation
    public int MaxHP
    {
        get { return _maxHP; }
        set { _maxHP = value > 0 ? value : 1; }
    }

    public int HP
    {
        get { return _hp; }
        set
        {
            _hp = value;
            if (_hp < 0) _hp = 0;
            if (_hp > MaxHP) _hp = MaxHP;
        }
    }

    // Read-only computed property
    public bool IsAlive => HP > 0;

    // Constructor
    public Player(string name, int maxHP, int attack)
    {
        Name = name;
        MaxHP = maxHP;
        HP = maxHP;
        Attack = attack;
    }

    // Methods
    public void ShowStatus()
    {
        int barLength = 20;
        int filled = (int)((float)HP / MaxHP * barLength);
        string bar = new string('#', filled) + new string('-', barLength - filled);
        Console.WriteLine($"  {Name}: [{bar}] {HP}/{MaxHP}  ATK: {Attack}");
    }

    public void AttackEnemy(Enemy enemy)
    {
        Random rand = new Random();
        int damage = Attack + rand.Next(-3, 4);  // slight randomness
        if (damage < 1) damage = 1;

        Console.WriteLine($"  {Name} attacks {enemy.Name} for {damage} damage!");
        enemy.TakeDamage(damage);
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        if (!IsAlive)
        {
            Console.WriteLine($"  {Name} has been defeated!");
        }
    }
}

class Enemy
{
    private int _hp;

    public string Name { get; set; }
    public int MaxHP { get; set; }
    public int Attack { get; set; }

    public int HP
    {
        get { return _hp; }
        set
        {
            _hp = value;
            if (_hp < 0) _hp = 0;
        }
    }

    public bool IsAlive => HP > 0;

    public Enemy(string name, int maxHP, int attack)
    {
        Name = name;
        MaxHP = maxHP;
        HP = maxHP;
        Attack = attack;
    }

    public void ShowStatus()
    {
        int barLength = 20;
        int filled = MaxHP > 0 ? (int)((float)HP / MaxHP * barLength) : 0;
        string bar = new string('#', filled) + new string('-', barLength - filled);
        Console.WriteLine($"  {Name}: [{bar}] {HP}/{MaxHP}  ATK: {Attack}");
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        Console.WriteLine($"  {Name} takes {damage} damage! HP: {HP}/{MaxHP}");
        if (!IsAlive)
        {
            Console.WriteLine($"  {Name} has been defeated!");
        }
    }

    public void AttackPlayer(Player player)
    {
        Random rand = new Random();
        int damage = Attack + rand.Next(-2, 3);
        if (damage < 1) damage = 1;

        Console.WriteLine($"  {Name} attacks {player.Name} for {damage} damage!");
        player.TakeDamage(damage);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("  Lesson 09: Classes and Objects -- Demo");
        Console.WriteLine("==========================================\n");

        // --- Creating Objects ---
        Console.WriteLine("--- Creating Characters ---\n");

        Player hero = new Player("Hero", 100, 25);
        Player sidekick = new Player("Sidekick", 80, 18);
        Enemy slime = new Enemy("Slime", 40, 8);
        Enemy goblin = new Enemy("Goblin", 70, 14);

        Console.WriteLine("Party:");
        hero.ShowStatus();
        sidekick.ShowStatus();

        Console.WriteLine("\nEnemies:");
        slime.ShowStatus();
        goblin.ShowStatus();

        // --- Battle Simulation ---
        Console.WriteLine("\n--- Battle Begins! ---\n");

        Console.WriteLine("Round 1:");
        hero.AttackEnemy(slime);
        sidekick.AttackEnemy(goblin);
        slime.AttackPlayer(hero);
        goblin.AttackPlayer(sidekick);
        Console.WriteLine();

        Console.WriteLine("Status after Round 1:");
        hero.ShowStatus();
        sidekick.ShowStatus();
        slime.ShowStatus();
        goblin.ShowStatus();
        Console.WriteLine();

        Console.WriteLine("Round 2:");
        hero.AttackEnemy(slime);
        sidekick.AttackEnemy(goblin);

        if (slime.IsAlive)
        {
            slime.AttackPlayer(hero);
        }
        if (goblin.IsAlive)
        {
            goblin.AttackPlayer(sidekick);
        }
        Console.WriteLine();

        Console.WriteLine("Status after Round 2:");
        hero.ShowStatus();
        sidekick.ShowStatus();
        slime.ShowStatus();
        goblin.ShowStatus();
        Console.WriteLine();

        // --- Continue until all enemies defeated ---
        int round = 3;
        while ((slime.IsAlive || goblin.IsAlive) && (hero.IsAlive || sidekick.IsAlive))
        {
            Console.WriteLine($"Round {round}:");

            if (hero.IsAlive && slime.IsAlive)
            {
                hero.AttackEnemy(slime);
            }
            else if (hero.IsAlive && goblin.IsAlive)
            {
                hero.AttackEnemy(goblin);
            }

            if (sidekick.IsAlive && goblin.IsAlive)
            {
                sidekick.AttackEnemy(goblin);
            }
            else if (sidekick.IsAlive && slime.IsAlive)
            {
                sidekick.AttackEnemy(slime);
            }

            if (slime.IsAlive)
            {
                slime.AttackPlayer(hero.IsAlive ? hero : sidekick);
            }
            if (goblin.IsAlive)
            {
                goblin.AttackPlayer(sidekick.IsAlive ? sidekick : hero);
            }

            Console.WriteLine();
            round++;
        }

        // --- Results ---
        Console.WriteLine("--- Battle Results ---\n");
        hero.ShowStatus();
        sidekick.ShowStatus();
        slime.ShowStatus();
        goblin.ShowStatus();

        Console.WriteLine();
        if (hero.IsAlive || sidekick.IsAlive)
        {
            Console.WriteLine("Victory! All enemies have been defeated!");
        }
        else
        {
            Console.WriteLine("Defeat... The party has fallen.");
        }

        // --- Demonstrate Property Validation ---
        Console.WriteLine("\n--- Property Validation Demo ---\n");

        Player testPlayer = new Player("Test", 50, 10);
        Console.WriteLine($"Initial HP: {testPlayer.HP}/{testPlayer.MaxHP}");

        testPlayer.HP = -100;
        Console.WriteLine($"After setting HP to -100: {testPlayer.HP} (clamped to 0)");

        testPlayer.HP = 9999;
        Console.WriteLine($"After setting HP to 9999: {testPlayer.HP} (clamped to MaxHP)");

        Console.WriteLine($"IsAlive when HP=0: set HP to 0...");
        testPlayer.HP = 0;
        Console.WriteLine($"  HP: {testPlayer.HP}, IsAlive: {testPlayer.IsAlive}");

        testPlayer.HP = 1;
        Console.WriteLine($"  HP: {testPlayer.HP}, IsAlive: {testPlayer.IsAlive}");
    }
}
