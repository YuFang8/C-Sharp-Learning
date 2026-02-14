# Lesson 09: Classes and Objects

## What is a Class?

A **class** is a blueprint for creating objects. Think of it like an architectural blueprint for a house: the blueprint itself is not a house, but it describes exactly how to build one. You can build many houses from the same blueprint, and each house is its own independent thing.

In programming, a class defines:
- **What data** something holds (fields/properties)
- **What behavior** something has (methods)

```csharp
// This is a blueprint (class) -- it doesn't create anything yet
class Player
{
    public string Name;
    public int HP;
    public int Attack;
}
```

## What is an Object?

An **object** is an **instance** created from a class. When you use the `new` keyword, you build one specific thing from the blueprint.

```csharp
// Create two DIFFERENT players from the same blueprint
Player player1 = new Player();
player1.Name = "Hero";
player1.HP = 100;

Player player2 = new Player();
player2.Name = "Sidekick";
player2.HP = 80;

// player1 and player2 are separate objects -- changing one does NOT affect the other
```

Key insight: A class is defined once, but you can create as many objects from it as you want. Each object has its own copy of the data.

---

## Fields and Properties

### Fields (Simple but Limited)

Fields are variables declared directly inside a class:

```csharp
class Player
{
    public string Name;   // field
    public int HP;        // field
}
```

Fields work, but they have a problem: anyone can set them to anything, including invalid values like `HP = -999`.

### Properties (Recommended)

Properties give you control over how data is read and written.

**Auto-properties** -- the simplest form, behaves like a field but follows C# conventions:

```csharp
class Player
{
    public string Name { get; set; }   // auto-property
    public int Attack { get; set; }    // auto-property
}
```

**Full properties** -- when you need validation or custom logic:

```csharp
class Player
{
    private int _hp;       // private backing field
    private int _maxHP;

    public int MaxHP
    {
        get { return _maxHP; }
        set { _maxHP = value > 0 ? value : 1; }  // can't be zero or negative
    }

    public int HP
    {
        get { return _hp; }
        set
        {
            _hp = value;
            if (_hp < 0) _hp = 0;           // can't go below 0
            if (_hp > MaxHP) _hp = MaxHP;    // can't exceed max
        }
    }
}
```

**Read-only properties** -- computed values that can't be set:

```csharp
public bool IsAlive => HP > 0;   // expression-bodied property
```

---

## Methods Inside Classes

Methods define what an object can **do**. They can access the object's own fields and properties:

```csharp
class Player
{
    public string Name { get; set; }
    public int HP { get; set; }
    public int Attack { get; set; }

    public void Introduce()
    {
        Console.WriteLine($"I am {Name}, HP: {HP}, Attack: {Attack}");
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        Console.WriteLine($"{Name} took {damage} damage! HP: {HP}");

        if (HP <= 0)
        {
            Console.WriteLine($"{Name} has been defeated!");
        }
    }
}
```

---

## Constructors

A **constructor** is a special method that runs automatically when you create an object with `new`. Its job is to set up the object's initial state.

### Default Constructor (No Parameters)

If you don't write any constructor, C# provides a default one that does nothing. You can also write your own:

```csharp
class Player
{
    public string Name { get; set; }
    public int HP { get; set; }

    // Default constructor
    public Player()
    {
        Name = "Unknown";
        HP = 100;
    }
}

// Usage:
Player p = new Player();  // Name = "Unknown", HP = 100
```

### Parameterized Constructor

Accepts arguments so you can customize each object at creation time:

```csharp
class Enemy
{
    public string Name { get; set; }
    public int HP { get; set; }
    public int Attack { get; set; }

    // Parameterized constructor
    public Enemy(string name, int hp, int attack)
    {
        Name = name;
        HP = hp;
        Attack = attack;
        Console.WriteLine($"Enemy {Name} appeared!");
    }
}

// Usage:
Enemy slime = new Enemy("Slime", 50, 10);
Enemy goblin = new Enemy("Goblin", 80, 15);
```

---

## The `this` Keyword

`this` refers to the **current object**. It is useful when parameter names match property/field names:

```csharp
class Player
{
    public string Name { get; set; }
    public int HP { get; set; }

    public Player(string name, int hp)
    {
        this.Name = name;   // "this.Name" is the property, "name" is the parameter
        this.HP = hp;
    }
}
```

You can also use `this` to pass the current object to another method:

```csharp
public void RegisterSelf(GameManager manager)
{
    manager.AddPlayer(this);  // pass THIS player object
}
```

---

## Access Modifiers

Access modifiers control **who can see** a field, property, or method.

| Modifier    | Who Can Access It                              |
|-------------|------------------------------------------------|
| `public`    | Anyone, from anywhere                          |
| `private`   | Only code inside the same class                |
| `protected` | The class itself and any class that inherits it |

```csharp
class Player
{
    public string Name { get; set; }      // anyone can read/write
    private int _secretCode;              // only Player class can access
    protected int BaseAttack;             // Player and child classes can access

    public void ShowSecret()
    {
        Console.WriteLine(_secretCode);   // OK -- we are inside Player
    }
}

// Outside the class:
Player p = new Player();
p.Name = "Hero";           // OK -- public
// p._secretCode = 42;     // ERROR -- private
// p.BaseAttack = 10;      // ERROR -- protected (we are not a child class)
```

**Rule of thumb**: Make everything `private` by default. Only make things `public` if the outside world needs them. Use `protected` when child classes need access (more on this in Lesson 10).

---

## The `static` Keyword

So far, every field and method we have written belongs to a specific **instance** (object). But sometimes you want something that belongs to the **class itself**, shared across all instances. That is what `static` does.

### Static Fields and Methods

```csharp
public class GameConfig
{
    // Static field -- shared across ALL instances
    public static int MaxEnemies = 50;
    public static string GameVersion = "1.0.0";

    // Static method -- called on the class, not an instance
    public static int RollDice(int sides)
    {
        Random rng = new Random();
        return rng.Next(1, sides + 1);
    }
}

// Using static members -- no instance needed
Console.WriteLine(GameConfig.MaxEnemies);       // 50
Console.WriteLine(GameConfig.GameVersion);       // "1.0.0"
int roll = GameConfig.RollDice(6);              // 1-6
```

Notice you call static members on the **class name** (`GameConfig.MaxEnemies`), not on an instance.

### Static vs Instance Members

A single class can have both static and instance members:

```csharp
public class Player
{
    // Instance field -- unique per player
    public string Name;
    public int Health;

    // Static field -- shared across all players
    public static int TotalPlayers = 0;

    public Player(string name)
    {
        Name = name;
        Health = 100;
        TotalPlayers++;
    }
}

Player p1 = new Player("Alice");
Player p2 = new Player("Bob");
Console.WriteLine(Player.TotalPlayers);  // 2
```

Each Player object has its own `Name` and `Health`, but `TotalPlayers` is shared -- there is only one copy, and it belongs to the Player class itself.

### Key Points

- **static** = belongs to the class. Access it via the class name: `ClassName.Member`
- **instance** = belongs to each object. Access it via the object: `object.Member`
- Many built-in methods you already use are static: `Console.WriteLine`, `Math.Max`, `int.Parse`
- In Godot, autoload singletons serve a similar purpose -- they provide global access to shared data and methods

---

## Game Example: Player and Enemy Classes

Here is a complete example showing how classes work together in a game context:

```csharp
class Player
{
    // Private backing field
    private int _hp;

    // Public properties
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
            if (_hp > MaxHP) _hp = MaxHP;
        }
    }

    public bool IsAlive => HP > 0;

    // Constructor
    public Player(string name, int maxHP, int attack)
    {
        Name = name;
        MaxHP = maxHP;
        HP = maxHP;
        Attack = attack;
    }

    public void AttackEnemy(Enemy enemy)
    {
        Console.WriteLine($"{Name} attacks {enemy.Name} for {Attack} damage!");
        enemy.TakeDamage(Attack);
    }

    public void ShowStatus()
    {
        Console.WriteLine($"[Player] {Name} - HP: {HP}/{MaxHP} ATK: {Attack}");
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

    public void TakeDamage(int damage)
    {
        HP -= damage;
        Console.WriteLine($"{Name} takes {damage} damage! HP: {HP}/{MaxHP}");
    }

    public void AttackPlayer(Player player)
    {
        Console.WriteLine($"{Name} attacks {player.Name} for {Attack} damage!");
        player.HP -= Attack;
    }
}
```

Usage:

```csharp
Player hero = new Player("Hero", 100, 25);
Enemy slime = new Enemy("Slime", 50, 8);

hero.ShowStatus();

hero.AttackEnemy(slime);   // Hero attacks Slime for 25 damage!
slime.AttackPlayer(hero);  // Slime attacks Hero for 8 damage!

Console.WriteLine($"Slime alive? {slime.IsAlive}");
Console.WriteLine($"Hero alive? {hero.IsAlive}");
```

---

## Summary

| Concept       | What It Does                                          |
|---------------|-------------------------------------------------------|
| Class         | Blueprint that defines data + behavior                |
| Object        | A specific instance created from a class              |
| Field         | Variable inside a class (simple, no protection)       |
| Property      | Field with controlled access (get/set)                |
| Method        | Function inside a class (defines behavior)            |
| Constructor   | Runs when object is created with `new`                |
| `this`        | Refers to the current object                          |
| `static`      | Belongs to the class itself, not to any instance      |
| `public`      | Accessible from anywhere                              |
| `private`     | Accessible only within the class                      |
| `protected`   | Accessible within the class and child classes         |

**Next up**: Lesson 10 -- Inheritance, where we learn how to create specialized classes from existing ones.
