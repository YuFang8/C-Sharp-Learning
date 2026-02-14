# Lesson 10: Inheritance

## What is Inheritance?

Inheritance is like a family tree. A **parent class** (also called base class) defines shared traits, and **child classes** (also called derived classes) inherit those traits while adding their own unique features.

Real-world analogy:
- **Vehicle** (parent): has speed, fuel, can move
  - **Car** (child): inherits all vehicle traits + has trunk, number of doors
  - **Motorcycle** (child): inherits all vehicle traits + has lean angle, saddlebags

In games:
- **Character** (parent): has Name, HP, Attack, can TakeDamage
  - **Warrior** (child): inherits everything + has Armor, ShieldBash skill
  - **Mage** (child): inherits everything + has MP, Fireball skill
  - **Archer** (child): inherits everything + has CritRate, PowerShot skill

The key benefit: you write shared code **once** in the parent, and every child automatically gets it.

---

## Base Class and Derived Class Syntax

Use a colon (`:`) to indicate that a class inherits from another:

```csharp
// Base class (parent)
class Character
{
    public string Name { get; set; }
    public int HP { get; set; }
    public int Attack { get; set; }

    public Character(string name, int hp, int attack)
    {
        Name = name;
        HP = hp;
        Attack = attack;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"[{Name}] HP:{HP} ATK:{Attack}");
    }
}

// Derived class (child) -- inherits from Character
class Warrior : Character
{
    public int Armor { get; set; }

    public Warrior(string name) : base(name, 150, 20)
    {
        Armor = 10;
    }
}
```

The Warrior class automatically has `Name`, `HP`, `Attack`, `ShowInfo()`, and the constructor logic from Character -- **without rewriting any of it**. Plus it adds its own `Armor` property.

---

## The `base` Keyword

When a child class is created, it needs to call the parent's constructor first. The `base` keyword does this:

```csharp
class Warrior : Character
{
    public int Armor { get; set; }

    // "base(name, 150, 20)" calls Character's constructor
    // passing the name we received, plus fixed HP=150 and Attack=20
    public Warrior(string name) : base(name, 150, 20)
    {
        Armor = 10;  // then set Warrior-specific properties
    }
}
```

Think of it as: "First, set me up as a Character. Then, add the Warrior-specific stuff."

You can also use `base` to call parent methods from within an override:

```csharp
public override void ShowInfo()
{
    base.ShowInfo();  // call the parent's ShowInfo first
    Console.WriteLine($"  Armor: {Armor}");  // then add extra info
}
```

---

## `virtual` and `override` Methods

Sometimes a child class needs to **change** how an inherited method works. This is done with `virtual` and `override`.

**Step 1**: Mark the parent method as `virtual` (meaning "children are allowed to change this"):

```csharp
class Character
{
    public virtual void ShowInfo()
    {
        Console.WriteLine($"[{Name}] HP:{HP} ATK:{Attack}");
    }

    public virtual void AttackTarget(Character target)
    {
        Console.WriteLine($"{Name} attacks {target.Name} for {Attack} damage!");
        target.HP -= Attack;
    }
}
```

**Step 2**: In the child class, use `override` to provide a new version:

```csharp
class Warrior : Character
{
    public int Armor { get; set; }

    public Warrior(string name) : base(name, 150, 20)
    {
        Armor = 10;
    }

    // Override: change how ShowInfo works for Warriors
    public override void ShowInfo()
    {
        Console.WriteLine($"[Warrior] {Name} - HP:{HP} ATK:{Attack} Armor:{Armor}");
    }
}

class Mage : Character
{
    public int MP { get; set; }

    public Mage(string name) : base(name, 80, 35)
    {
        MP = 100;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Mage] {Name} - HP:{HP} ATK:{Attack} MP:{MP}");
    }
}
```

Now each class displays its info differently, even though they all share the same method name.

---

## Why Use Inheritance?

### 1. Code Reuse

Without inheritance, you'd copy-paste the same Name, HP, Attack, TakeDamage code into every class. With inheritance, you write it once.

### 2. Polymorphism

You can treat different child classes as the same parent type:

```csharp
// A list that can hold ANY type of Character
List<Character> party = new List<Character>();
party.Add(new Warrior("Arthur"));
party.Add(new Mage("Merlin"));
party.Add(new Archer("Robin"));

// Call ShowInfo on each -- each one runs its own override
foreach (Character member in party)
{
    member.ShowInfo();  // Warrior shows armor, Mage shows MP, etc.
}
```

This is extremely powerful: the code doesn't need to know what specific type each character is. It just calls `ShowInfo()`, and the correct version runs automatically.

### 3. Easy Extension

Need a new character type? Just add a new child class. The rest of the code continues working:

```csharp
class Healer : Character
{
    public int MP { get; set; }

    public Healer(string name) : base(name, 90, 15)
    {
        MP = 120;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Healer] {Name} - HP:{HP} ATK:{Attack} MP:{MP}");
    }

    public void HealTarget(Character target)
    {
        // Healer-specific method
    }
}
```

---

## The `protected` Access Modifier

In Lesson 09, we learned about `public` and `private`. Now `protected` becomes important:

```csharp
class Character
{
    public string Name { get; set; }       // anyone can access
    private string _secretId;              // ONLY Character can access
    protected int BaseAttack;              // Character AND child classes can access
}

class Warrior : Character
{
    public void PowerStrike()
    {
        // OK -- protected is accessible in child classes
        int damage = BaseAttack * 2;

        // ERROR -- private is NOT accessible, even in child classes
        // Console.WriteLine(_secretId);
    }
}
```

**When to use protected**: When child classes need access to something, but the outside world should not.

---

## Abstract Classes

Sometimes a base class should never be instantiated on its own -- it only exists as a blueprint that **forces** child classes to implement certain methods. That is what `abstract` does.

```csharp
// Abstract class -- cannot be instantiated directly
public abstract class Enemy
{
    public string Name { get; set; }
    public int Health { get; set; }

    // Abstract method -- MUST be implemented by child classes
    public abstract void Attack(Player target);

    // Regular method -- inherited as-is
    public void TakeDamage(int amount)
    {
        Health -= amount;
        Console.WriteLine($"{Name} takes {amount} damage! HP: {Health}");
    }
}

public class Goblin : Enemy
{
    // MUST implement Attack -- compiler error if missing
    public override void Attack(Player target)
    {
        Console.WriteLine($"{Name} slashes with a dagger!");
    }
}

public class Dragon : Enemy
{
    public override void Attack(Player target)
    {
        Console.WriteLine($"{Name} breathes fire!");
    }
}

// Enemy e = new Enemy();  // ERROR: cannot create instance of abstract class
Enemy goblin = new Goblin { Name = "Goblin", Health = 30 };
goblin.Attack(player);  // "Goblin slashes with a dagger!"
```

### When to Use Abstract vs Virtual

- **abstract**: The base class has **no default implementation**. Every child class **must** provide its own version. You cannot create an instance of an abstract class.
- **virtual**: The base class provides a **default implementation** that children **may** override if they want to.

Use `abstract` when every child class must behave differently for a particular method. Use `virtual` when a sensible default exists but children might want to customize it.

---

## Interfaces

An **interface** defines a contract -- a set of members that a class **must** implement. Unlike inheritance (where a class "is a" type), an interface says a class "can do" something.

### Defining and Implementing Interfaces

```csharp
// Interface -- a contract that classes must follow
public interface IDamageable
{
    int Health { get; set; }
    void TakeDamage(int amount);
    bool IsAlive { get; }
}

public interface ILootable
{
    List<string> GetLoot();
}

// A class can implement multiple interfaces
public class Chest : IDamageable, ILootable
{
    public int Health { get; set; } = 20;
    public bool IsAlive => Health > 0;

    public void TakeDamage(int amount)
    {
        Health -= amount;
    }

    public List<string> GetLoot()
    {
        return new List<string> { "Gold", "Potion" };
    }
}

// Both Player and Crate can be damaged
public class Crate : IDamageable
{
    public int Health { get; set; } = 10;
    public bool IsAlive => Health > 0;

    public void TakeDamage(int amount) { Health -= amount; }
}
```

### Using Interfaces with Polymorphism

Interfaces are powerful because any class that implements the interface can be used interchangeably:

```csharp
// Anything that implements IDamageable can be damaged
static void DealDamageToAll(List<IDamageable> targets, int damage)
{
    foreach (var target in targets)
    {
        target.TakeDamage(damage);
    }
}

// Works with any IDamageable
List<IDamageable> targets = new()
{
    new Chest(),
    new Crate(),
    new Goblin { Name = "Goblin", Health = 30 }
};
DealDamageToAll(targets, 5);
```

### Key Points

- **Interface** = a "can do" contract. A Chest "can be damaged" (IDamageable) and "can be looted" (ILootable).
- **Inheritance** = an "is a" relationship. A Warrior "is a" Character.
- A class can only inherit from **one** class, but it can implement **many** interfaces.
- **Naming convention**: Interface names start with `I` (IDamageable, ILootable, ISaveable).
- Interfaces are heavily used in Godot patterns and frameworks like the state machine from Module 9.

---

## Game Example: Full Character Hierarchy

Here is the complete hierarchy we build in this lesson:

```
Character (base)
  |-- Warrior (high HP, has Armor, ShieldBash)
  |-- Mage (high Attack, has MP, Fireball)
  |-- Archer (balanced, has CritRate, PowerShot)
```

```csharp
class Character
{
    public string Name { get; set; }
    public int HP { get; set; }
    public int Attack { get; set; }

    public Character(string name, int hp, int attack)
    {
        Name = name;
        HP = hp;
        Attack = attack;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"[{Name}] HP:{HP} ATK:{Attack}");
    }

    public virtual void AttackTarget(Character target)
    {
        Console.WriteLine($"{Name} attacks {target.Name}, dealing {Attack} damage!");
        target.HP -= Attack;
    }
}

class Warrior : Character
{
    public int Armor { get; set; }

    public Warrior(string name) : base(name, 150, 20)
    {
        Armor = 10;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Warrior] {Name} - HP:{HP} ATK:{Attack} Armor:{Armor}");
    }

    public void ShieldBash(Character target)
    {
        int damage = Attack + Armor;
        Console.WriteLine($"{Name} uses Shield Bash! Deals {damage} damage!");
        target.HP -= damage;
    }
}

class Mage : Character
{
    public int MP { get; set; }

    public Mage(string name) : base(name, 80, 35)
    {
        MP = 100;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Mage] {Name} - HP:{HP} ATK:{Attack} MP:{MP}");
    }

    public void Fireball(Character target)
    {
        if (MP >= 20)
        {
            MP -= 20;
            int damage = Attack * 2;
            Console.WriteLine($"{Name} casts Fireball! Deals {damage} damage!");
            target.HP -= damage;
        }
        else
        {
            Console.WriteLine("Not enough mana!");
        }
    }
}

class Archer : Character
{
    public int CritRate { get; set; }

    public Archer(string name) : base(name, 100, 28)
    {
        CritRate = 30;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Archer] {Name} - HP:{HP} ATK:{Attack} Crit:{CritRate}%");
    }

    public void PowerShot(Character target)
    {
        Random rand = new Random();
        int damage = Attack;
        bool isCrit = rand.Next(100) < CritRate;

        if (isCrit)
        {
            damage *= 2;
            Console.WriteLine($"CRITICAL! {Name} fires a Power Shot! {damage} damage!");
        }
        else
        {
            Console.WriteLine($"{Name} fires a Power Shot! {damage} damage!");
        }

        target.HP -= damage;
    }
}
```

---

## Summary

| Concept         | What It Does                                             |
|-----------------|----------------------------------------------------------|
| Inheritance     | Child class gets all members of parent class             |
| `: BaseClass`   | Syntax to inherit from a base class                      |
| `base(...)`     | Calls the parent's constructor                           |
| `virtual`       | Marks a method as overridable by children                |
| `override`      | Replaces the parent's virtual method with a new one      |
| `abstract class`| Base class that cannot be instantiated directly          |
| `abstract method`| Method with no body that children must implement        |
| `interface`     | Contract defining members a class must implement         |
| `protected`     | Accessible by the class and its children, but not outside|
| Polymorphism    | Treat different child types through the parent type      |

**Next up**: Lesson 11 -- Console RPG, where we combine everything into a complete game.
