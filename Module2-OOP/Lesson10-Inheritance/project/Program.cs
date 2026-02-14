using System;
using System.Collections.Generic;

// =============================================
// Lesson 10: Inheritance -- Demo
// Full Character Class Hierarchy Battle
// =============================================

// ===== Base Class =====
class Character
{
    public string Name { get; set; }
    public int HP { get; set; }
    public int MaxHP { get; set; }
    public int Attack { get; set; }

    public bool IsAlive => HP > 0;

    public Character(string name, int hp, int attack)
    {
        Name = name;
        HP = hp;
        MaxHP = hp;
        Attack = attack;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"  [{Name}] HP:{HP}/{MaxHP} ATK:{Attack}");
    }

    public virtual void AttackTarget(Character target)
    {
        Random rand = new Random();
        int damage = Attack + rand.Next(-2, 3);
        if (damage < 1) damage = 1;

        Console.WriteLine($"  {Name} attacks {target.Name} for {damage} damage!");
        target.HP -= damage;
        if (target.HP < 0) target.HP = 0;
    }

    public void ShowHealthBar()
    {
        int barLen = 20;
        int filled = MaxHP > 0 ? (int)((float)HP / MaxHP * barLen) : 0;
        string bar = new string('#', filled) + new string('-', barLen - filled);
        Console.WriteLine($"  {Name}: [{bar}] {HP}/{MaxHP}");
    }
}

// ===== Warrior =====
class Warrior : Character
{
    public int Armor { get; set; }

    public Warrior(string name) : base(name, 150, 20)
    {
        Armor = 10;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"  [Warrior] {Name} - HP:{HP}/{MaxHP} ATK:{Attack} Armor:{Armor}");
    }

    public void ShieldBash(Character target)
    {
        int damage = Attack + Armor;
        Console.WriteLine($"  {Name} uses Shield Bash on {target.Name}! {damage} damage!");
        target.HP -= damage;
        if (target.HP < 0) target.HP = 0;
    }
}

// ===== Mage =====
class Mage : Character
{
    public int MP { get; set; }
    public int MaxMP { get; set; }

    public Mage(string name) : base(name, 80, 35)
    {
        MP = 100;
        MaxMP = 100;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"  [Mage] {Name} - HP:{HP}/{MaxHP} ATK:{Attack} MP:{MP}/{MaxMP}");
    }

    public void Fireball(Character target)
    {
        if (MP >= 20)
        {
            MP -= 20;
            int damage = Attack * 2;
            Console.WriteLine($"  {Name} casts Fireball on {target.Name}! {damage} damage!");
            target.HP -= damage;
            if (target.HP < 0) target.HP = 0;
        }
        else
        {
            Console.WriteLine($"  {Name} is out of mana! Basic attack instead.");
            AttackTarget(target);
        }
    }
}

// ===== Archer =====
class Archer : Character
{
    public int CritRate { get; set; }
    private Random _rand = new Random();

    public Archer(string name) : base(name, 100, 28)
    {
        CritRate = 30;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"  [Archer] {Name} - HP:{HP}/{MaxHP} ATK:{Attack} Crit:{CritRate}%");
    }

    public void PowerShot(Character target)
    {
        int damage = Attack;
        bool isCrit = _rand.Next(100) < CritRate;

        if (isCrit)
        {
            damage *= 2;
            Console.WriteLine($"  CRITICAL! {Name} fires Power Shot at {target.Name}! {damage} damage!");
        }
        else
        {
            Console.WriteLine($"  {Name} fires Power Shot at {target.Name}! {damage} damage!");
        }

        target.HP -= damage;
        if (target.HP < 0) target.HP = 0;
    }
}

// ===== Healer =====
class Healer : Character
{
    public int MP { get; set; }
    public int MaxMP { get; set; }

    public Healer(string name) : base(name, 90, 12)
    {
        MP = 100;
        MaxMP = 100;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"  [Healer] {Name} - HP:{HP}/{MaxHP} ATK:{Attack} MP:{MP}/{MaxMP}");
    }

    public void HealTarget(Character target)
    {
        if (MP >= 25)
        {
            MP -= 25;
            int healAmount = 35;
            target.HP += healAmount;
            if (target.HP > target.MaxHP) target.HP = target.MaxHP;
            Console.WriteLine($"  {Name} heals {target.Name} for {healAmount} HP! (HP: {target.HP}/{target.MaxHP})");
        }
        else
        {
            Console.WriteLine($"  {Name} is out of mana! Cannot heal.");
        }
    }
}

// ===== Main Program =====
class Program
{
    static Random random = new Random();

    static void Main()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("  Lesson 10: Inheritance -- Battle Demo");
        Console.WriteLine("==========================================\n");

        // Create party
        Warrior warrior = new Warrior("Arthur");
        Mage mage = new Mage("Merlin");
        Archer archer = new Archer("Robin");
        Healer healer = new Healer("Clara");

        List<Character> party = new List<Character> { warrior, mage, archer, healer };

        // Create boss
        Character boss = new Character("Dragon", 300, 25);

        // Show initial status
        Console.WriteLine("=== Your Party ===");
        foreach (Character member in party)
        {
            member.ShowInfo();
        }
        Console.WriteLine("\n=== The Enemy ===");
        boss.ShowInfo();
        Console.WriteLine();

        // Battle loop
        int round = 1;
        bool partyAlive = true;

        while (boss.IsAlive && partyAlive)
        {
            Console.WriteLine($"--- Round {round} ---\n");

            // === Party Turn ===

            // Warrior uses Shield Bash
            if (warrior.IsAlive)
            {
                warrior.ShieldBash(boss);
            }

            // Mage uses Fireball
            if (mage.IsAlive)
            {
                mage.Fireball(boss);
            }

            // Archer uses Power Shot
            if (archer.IsAlive)
            {
                archer.PowerShot(boss);
            }

            // Healer: heal the most hurt ally, or attack boss
            if (healer.IsAlive)
            {
                Character mostHurt = null;
                foreach (Character member in party)
                {
                    if (member.IsAlive && member.HP < member.MaxHP)
                    {
                        if (mostHurt == null || member.HP < mostHurt.HP)
                        {
                            mostHurt = member;
                        }
                    }
                }

                if (mostHurt != null && mostHurt.HP < mostHurt.MaxHP * 0.6)
                {
                    healer.HealTarget(mostHurt);
                }
                else
                {
                    healer.AttackTarget(boss);
                }
            }

            Console.WriteLine();

            // Check if boss is defeated
            if (!boss.IsAlive)
            {
                break;
            }

            // === Boss Turn ===
            List<Character> aliveMembers = new List<Character>();
            foreach (Character member in party)
            {
                if (member.IsAlive) aliveMembers.Add(member);
            }

            if (aliveMembers.Count == 0)
            {
                partyAlive = false;
                break;
            }

            // Boss attacks a random party member
            Character bossTarget = aliveMembers[random.Next(aliveMembers.Count)];
            boss.AttackTarget(bossTarget);

            if (!bossTarget.IsAlive)
            {
                Console.WriteLine($"  >>> {bossTarget.Name} has fallen! <<<");
            }

            // Show status at end of round
            Console.WriteLine();
            Console.Write("  Boss: ");
            boss.ShowHealthBar();
            Console.WriteLine("  Party:");
            foreach (Character member in party)
            {
                if (member.IsAlive)
                {
                    member.ShowHealthBar();
                }
                else
                {
                    Console.WriteLine($"  {member.Name}: [DEFEATED]");
                }
            }
            Console.WriteLine();

            // Check if party is wiped out
            partyAlive = false;
            foreach (Character member in party)
            {
                if (member.IsAlive) { partyAlive = true; break; }
            }

            round++;
        }

        // === Battle Results ===
        Console.WriteLine("==========================================");
        Console.WriteLine("         BATTLE RESULTS");
        Console.WriteLine("==========================================\n");

        if (!boss.IsAlive)
        {
            Console.WriteLine("VICTORY! The Dragon has been slain!\n");
            Console.WriteLine($"The battle lasted {round} rounds.\n");
            Console.WriteLine("Survivors:");
            foreach (Character member in party)
            {
                if (member.IsAlive)
                {
                    member.ShowInfo();
                }
                else
                {
                    Console.WriteLine($"  [FALLEN] {member.Name}");
                }
            }
        }
        else
        {
            Console.WriteLine("DEFEAT... The party has been wiped out.\n");
            Console.WriteLine($"The Dragon still has {boss.HP}/{boss.MaxHP} HP remaining.");
        }
    }
}
