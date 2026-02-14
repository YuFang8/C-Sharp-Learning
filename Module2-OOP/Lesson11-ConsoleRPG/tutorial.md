# Lesson 11: Console RPG -- Step-by-Step Build Guide

In this lesson, we combine everything from Lessons 9 and 10 to build a complete console RPG game. Each step explains not just WHAT to build, but WHY we make each design decision.

---

## Step 1: Design the Character Base Class

**Why**: Every entity in our game (player, enemies) shares common traits: name, HP, attack power, and the ability to take damage. By putting these in a base class, we avoid duplicating code and enable polymorphism (treating different character types uniformly).

```csharp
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
        return Attack + rand.Next(-3, 4);  // slight randomness
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        if (HP < 0) HP = 0;
    }

    public void ShowStatus()
    {
        int barLen = 20;
        int filled = (int)((float)HP / MaxHP * barLen);
        string bar = new string('#', filled) + new string('-', barLen - filled);
        Console.WriteLine($"{Name}: [{bar}] {HP}/{MaxHP}");
    }
}
```

**Design decisions**:
- `CalculateDamage()` is `virtual` so child classes can override it (e.g., enemies might have different damage formulas later)
- `TakeDamage()` clamps HP at 0 -- negative HP makes no sense
- `ShowStatus()` uses a visual health bar because it is more readable than just numbers

---

## Step 2: Create the Player Class

**Why**: The player is the main character. They need things that enemies don't: gold to buy items, potions to heal, a level/experience system to feel progression, and a detailed status display.

```csharp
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
}
```

**Why these starting values?**
- 100 HP: enough to survive a few fights, but not so much that danger feels absent
- 20 Attack: deals meaningful damage against early enemies
- 50 Gold: enough to buy one or two things, encouraging early shop use
- 3 Potions: a safety net for the first few encounters
- Level 1, 0 Exp: the starting point for growth

### Potion System

```csharp
public void UsePotion()
{
    if (Potions > 0)
    {
        Potions--;
        int heal = 30;
        HP += heal;
        if (HP > MaxHP) HP = MaxHP;
        Console.WriteLine($"Used potion! Restored {heal} HP. Potions left: {Potions}");
    }
    else
    {
        Console.WriteLine("No potions left!");
    }
}
```

**Why 30 HP heal?** It is about 30% of starting max HP -- significant enough to matter, but not so much that potions remove all challenge.

### Leveling System

```csharp
public void GainExp(int amount)
{
    Exp += amount;
    Console.WriteLine($"Gained {amount} experience!");

    while (Exp >= Level * 100)
    {
        Exp -= Level * 100;
        Level++;
        MaxHP += 20;
        HP = MaxHP;     // full heal on level up
        Attack += 5;
        Console.WriteLine($"LEVEL UP! Now level {Level}!");
    }
}
```

**Why `while` instead of `if`?** The player might gain enough EXP to level up multiple times at once. The `while` loop handles this edge case.

**Why Level * 100 EXP per level?** Each level requires more EXP than the last (100, 200, 300...), creating a natural difficulty curve.

**Why full heal on level up?** It is a reward that feels good and prevents the player from being stuck at low HP after a tough fight.

---

## Step 3: Create the Enemy Class

**Why**: Enemies need reward values (EXP and gold) that the player receives upon victory. They don't need potions, leveling, or a shop -- those are player-only concerns.

```csharp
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
```

**Why separate EXP and Gold rewards?** Different enemies should give different rewards. A slime gives little EXP but maybe some gold, while a boss gives tons of EXP.

### Enemy Generation

We want enemies that scale with the player's level:

```csharp
static Enemy GenerateEnemy()
{
    string[] names = { "Slime", "Goblin", "Wolf", "Skeleton", "Bat" };
    string name = names[random.Next(names.Length)];

    int hp = 30 + player.Level * 10 + random.Next(20);
    int attack = 5 + player.Level * 2 + random.Next(5);
    int exp = 20 + player.Level * 5;
    int gold = 10 + random.Next(20);

    return new Enemy(name, hp, attack, exp, gold);
}
```

**Why scale with player level?** Without scaling, the game becomes trivially easy after a few levels. The formulas add randomness (`random.Next`) so each encounter feels different.

---

## Step 4: Build the Battle System

**Why turn-based?** Console games cannot handle real-time input well. Turn-based combat gives the player time to think and makes the game easier to implement and debug.

```csharp
static void Battle(Enemy enemy)
{
    Console.WriteLine($"Encountered {enemy.Name}!\n");

    while (player.IsAlive && enemy.IsAlive)
    {
        // Show status
        player.ShowStatus();
        enemy.ShowStatus();

        // Player chooses action
        Console.WriteLine("\n1. Attack  2. Potion  3. Run");
        Console.Write("Choose: ");
        string action = Console.ReadLine();

        if (action == "1")
        {
            int damage = player.CalculateDamage();
            enemy.TakeDamage(damage);
            Console.WriteLine($"You attack {enemy.Name} for {damage} damage!");
        }
        else if (action == "2")
        {
            player.UsePotion();
        }
        else if (action == "3")
        {
            if (random.Next(100) < 50)
            {
                Console.WriteLine("Successfully escaped!");
                return;
            }
            else
            {
                Console.WriteLine("Failed to escape!");
            }
        }

        // Enemy attacks (if still alive)
        if (enemy.IsAlive)
        {
            int damage = enemy.CalculateDamage();
            player.TakeDamage(damage);
            Console.WriteLine($"{enemy.Name} attacks you for {damage} damage!");
        }
    }

    // Victory rewards
    if (!enemy.IsAlive)
    {
        Console.WriteLine($"\nDefeated {enemy.Name}!");
        player.Gold += enemy.GoldReward;
        player.GainExp(enemy.ExpReward);
        Console.WriteLine($"Got {enemy.GoldReward} gold!");
    }
}
```

**Design decisions**:
- **Player acts first**: gives a slight advantage to offset being outnumbered in the game world
- **50% flee chance**: running is not guaranteed -- there is a risk/reward tradeoff
- **Enemy attacks after player**: even if player used a potion, the enemy still gets a hit in, so potions are not free turns

---

## Step 5: Build the Exploration System

**Why**: Exploration creates variety. Not every outing should be a fight -- sometimes you find treasure, sometimes nothing happens. This unpredictability keeps the game interesting.

```csharp
static void Explore()
{
    Console.WriteLine("\nYou venture out to explore...\n");

    int eventType = random.Next(100);

    if (eventType < 60)
    {
        // 60% chance: encounter enemy
        Enemy enemy = GenerateEnemy();
        Battle(enemy);
    }
    else if (eventType < 80)
    {
        // 20% chance: find treasure
        int gold = random.Next(10, 31);
        player.Gold += gold;
        Console.WriteLine($"Found a treasure chest! Got {gold} gold!");
    }
    else
    {
        // 20% chance: nothing happens
        Console.WriteLine("A peaceful exploration. Nothing happened.");
    }
}
```

**Why these probabilities?** 60% combat keeps the game action-focused. 20% treasure rewards exploration even without fighting. 20% empty results make treasure feel more special when found.

---

## Step 6: Build the Shop System

**Why**: The shop gives gold a purpose. Without it, gold is just a number. The shop creates a meaningful choice: save for a big upgrade or buy potions for immediate survival.

```csharp
static void Shop()
{
    Console.WriteLine("\n===== Shop =====");
    Console.WriteLine($"Your gold: {player.Gold}");
    Console.WriteLine("1. Potion (30 gold) - Restores 30 HP");
    Console.WriteLine("2. Weapon Upgrade (100 gold) - Attack +5");
    Console.WriteLine("3. Go back");
    Console.Write("Choose: ");

    string choice = Console.ReadLine();

    if (choice == "1")
    {
        if (player.Gold >= 30)
        {
            player.Gold -= 30;
            player.Potions++;
            Console.WriteLine("Bought a potion!");
        }
        else
        {
            Console.WriteLine("Not enough gold!");
        }
    }
    else if (choice == "2")
    {
        if (player.Gold >= 100)
        {
            player.Gold -= 100;
            player.Attack += 5;
            Console.WriteLine("Weapon upgraded! Attack +5");
        }
        else
        {
            Console.WriteLine("Not enough gold!");
        }
    }
}
```

**Why these prices?**
- Potions at 30 gold: affordable from treasure finds, so the player always has access to healing
- Weapon upgrade at 100 gold: expensive enough to require multiple fights, making it feel earned

---

## Step 7: Build the Rest System

**Why**: Rest provides free healing, but less than a potion. It gives the player an option when out of potions and gold, preventing a soft-lock where they cannot recover.

```csharp
static void Rest()
{
    int heal = random.Next(20, 41);
    player.HP += heal;
    if (player.HP > player.MaxHP) player.HP = player.MaxHP;
    Console.WriteLine($"\nYou rested for a while. Restored {heal} HP!");
}
```

**Why random 20-40?** Resting should feel less reliable than potions (which always heal 30). The randomness adds a small gamble: sometimes you heal more, sometimes less.

---

## Step 8: Create the Main Game Loop

**Why**: The game loop is the heartbeat of the game. It repeatedly shows options, takes input, and executes the chosen action until the player quits or dies.

```csharp
static void Main()
{
    Console.WriteLine("================================");
    Console.WriteLine("     Simple RPG Adventure");
    Console.WriteLine("================================\n");

    Console.Write("Enter your character name: ");
    string name = Console.ReadLine();
    player = new Player(name);

    Console.WriteLine($"\nWelcome, {player.Name}! Your adventure begins!\n");

    while (isRunning && player.IsAlive)
    {
        ShowMainMenu();
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1": Explore(); break;
            case "2": Rest(); break;
            case "3": Shop(); break;
            case "4": player.ShowFullStatus(); break;
            case "5": isRunning = false; break;
            default: Console.WriteLine("Invalid choice!"); break;
        }
    }

    if (!player.IsAlive)
        Console.WriteLine("\nYou have been defeated... Game Over!");
    else
        Console.WriteLine("\nSee you next time, brave adventurer!");
}
```

**Why a `while` loop with two conditions?** The game should end if the player dies (not `IsAlive`) OR if they choose to quit (`isRunning = false`). Both conditions must be checked.

---

## Step 9: Add Health Bar Visualization

**Why**: Numbers alone ("HP: 47/100") are hard to read at a glance. A visual bar ("[#########-----------] 47/100") instantly communicates how much health remains.

```csharp
public void ShowStatus()
{
    int barLen = 20;
    int filled = (int)((float)HP / MaxHP * barLen);
    string bar = new string('#', filled) + new string('-', barLen - filled);
    Console.WriteLine($"{Name}: [{bar}] {HP}/{MaxHP}");
}
```

**How it works**:
1. Calculate what fraction of HP remains: `HP / MaxHP`
2. Multiply by bar length (20) to get how many `#` characters to show
3. Fill the rest with `-` characters
4. Display inside brackets with exact numbers

---

## Step 10: Polish and Testing

Before calling the game complete, test these scenarios:

1. **Normal combat**: fight a few enemies, make sure damage and HP work correctly
2. **Potion use**: use potions in and out of combat, verify HP does not exceed max
3. **Running out of potions**: try to use a potion when you have none
4. **Level up**: gain enough EXP to level up, verify stats increase and HP is restored
5. **Death**: let an enemy kill you, verify the game ends with a game-over message
6. **Shop**: buy potions and upgrades, verify gold decreases correctly
7. **Not enough gold**: try buying with insufficient gold
8. **Flee from battle**: try running, test both success and failure
9. **Rest**: rest at various HP levels, verify HP does not exceed max
10. **Quit**: choose quit from the menu, verify the game ends gracefully

**Debugging tips**:
- If HP goes negative, check that `TakeDamage` clamps at 0
- If enemies are too hard/easy, adjust the scaling formulas in `GenerateEnemy`
- If leveling feels too slow/fast, adjust the EXP required (`Level * 100`)

---

## Complete Game Architecture

Here is how all the pieces fit together:

```
Character (base class)
  |-- Player (leveling, potions, gold)
  |-- Enemy (rewards)

Game (static class with game logic)
  |-- Main() ........... entry point, game loop
  |-- ShowMainMenu() ... displays menu options
  |-- Explore() ........ random encounters/treasure
  |-- Battle() ......... turn-based combat
  |-- GenerateEnemy() .. creates scaled enemies
  |-- Rest() ........... heal outside combat
  |-- Shop() ........... buy potions/upgrades
```

The game flow:

```
Start -> Name Input -> Game Loop:
  |
  |-> Explore -> 60% Battle -> Win: rewards / Lose: game over
  |           -> 20% Treasure
  |           -> 20% Nothing
  |
  |-> Rest -> Heal HP
  |
  |-> Shop -> Buy potions or upgrades
  |
  |-> Status -> View all stats
  |
  |-> Quit -> End game
```

---

## What's Next?

After completing the base game, try the exercises to add:
- A magic system with MP, Fireball, and Heal spells
- An equipment system where you find and equip weapons
- A save/load system using file I/O

Each enhancement teaches a new C# concept while making the game more fun to play.
