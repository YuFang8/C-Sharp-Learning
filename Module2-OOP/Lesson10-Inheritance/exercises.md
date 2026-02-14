# Lesson 10: Exercises -- Inheritance

---

## Exercise 1: Vehicle Hierarchy

Create a `Vehicle` base class and two derived classes: `Car` and `Motorcycle`.

**Vehicle (base class):**
- Properties: `Name` (string), `Speed` (int), `Fuel` (int)
- Constructor: takes `name`, `speed`, `fuel`
- Method: `virtual void Move()` -- prints "{Name} is moving at {Speed} km/h" and reduces Fuel by 10
- Method: `void ShowInfo()` -- prints name, speed, and fuel
- Method: `void Refuel(int amount)` -- adds fuel (cap at 100)

**Car (derived from Vehicle):**
- Additional property: `Passengers` (int)
- Constructor: takes `name` and `passengers`, calls base with speed=120, fuel=100
- Override `Move()`: calls base.Move(), then prints "Car is carrying {Passengers} passengers"

**Motorcycle (derived from Vehicle):**
- Additional property: `HasSidecar` (bool)
- Constructor: takes `name` and `hasSidecar`, calls base with speed=150, fuel=60
- Override `Move()`: if HasSidecar, speed is reduced by 30; print accordingly

**Test:**
```
Car sedan = new Car("Family Sedan", 4);
Motorcycle harley = new Motorcycle("Harley", true);

sedan.Move();       // Family Sedan is moving at 120 km/h (fuel used)
                    // Car is carrying 4 passengers

harley.Move();      // Harley is moving at 120 km/h (150-30 for sidecar)
```

---

## Exercise 2: Item Hierarchy

Create an `Item` base class with three derived classes: `WeaponItem`, `ArmorItem`, and `Consumable`.

**Item (base class):**
- Properties: `Name` (string), `Value` (int, gold value)
- Constructor: takes `name` and `value`
- Method: `virtual void ShowDetails()` -- prints name and value
- Method: `virtual string Use()` -- returns "Used {Name}"

**WeaponItem (derived from Item):**
- Additional property: `Damage` (int)
- Constructor: takes `name`, `value`, `damage`
- Override `ShowDetails()`: shows name, value, and damage
- Override `Use()`: returns "Equipped {Name} (+{Damage} ATK)"

**ArmorItem (derived from Item):**
- Additional property: `Defense` (int)
- Constructor: takes `name`, `value`, `defense`
- Override `ShowDetails()`: shows name, value, and defense
- Override `Use()`: returns "Equipped {Name} (+{Defense} DEF)"

**Consumable (derived from Item):**
- Additional properties: `HealAmount` (int), `Quantity` (int)
- Constructor: takes `name`, `value`, `healAmount`, `quantity`
- Override `ShowDetails()`: shows name, value, heal amount, and quantity
- Override `Use()`: if Quantity > 0, reduce by 1 and return "Used {Name}, healed {HealAmount} HP ({Quantity} left)". Otherwise return "No {Name} left!"

**Test with polymorphism:**
```
List<Item> inventory = new List<Item>();
inventory.Add(new WeaponItem("Iron Sword", 50, 25));
inventory.Add(new ArmorItem("Leather Armor", 40, 15));
inventory.Add(new Consumable("Health Potion", 20, 30, 3));

foreach (Item item in inventory)
{
    item.ShowDetails();
    Console.WriteLine(item.Use());
}
```

---

## Exercise 3: Character Party vs Boss

Extend the Character hierarchy from the tutorial with a `Healer` class, then simulate a 4-person party fighting a boss.

**Healer (derived from Character):**
- Additional property: `MP` (int, starts at 100)
- Constructor: takes `name`, calls base with hp=90, attack=12
- Override `ShowInfo()`: includes MP
- New method: `void HealTarget(Character target)` -- costs 25 MP, heals target for 35 HP (cap at starting HP). If not enough MP, print "Not enough mana to heal!"

**Boss enemy:**
- Just a Character with high stats (e.g., "Dragon", HP: 300, Attack: 25)

**Battle simulation:**
1. Create a party: Warrior("Arthur"), Mage("Merlin"), Archer("Robin"), Healer("Clara")
2. Create a boss: Character("Dragon", 300, 25)
3. Run a turn-based battle loop:
   - Each party member uses their special ability on the boss (or heals the lowest HP ally)
   - Boss attacks a random party member each turn
   - Battle ends when boss HP <= 0 or all party members defeated
4. Print results after each round

**Expected output style:**
```
=== Round 1 ===
Arthur uses Shield Bash on Dragon! 30 damage!
Merlin casts Fireball on Dragon! 70 damage!
Robin fires Power Shot at Dragon! 28 damage! (or 56 if crit)
Clara heals Arthur for 35 HP!
Dragon attacks Merlin for 25 damage!

Dragon HP: 172/300
Party Status:
  [Warrior] Arthur - HP:150 ATK:20 Armor:10
  [Mage] Merlin - HP:55 ATK:35 MP:80
  ...
```

---

## Bonus Challenge

Add a second boss phase: when Dragon HP reaches 0, it transforms into "Elder Dragon" with 200 HP and 35 ATK. The party must defeat both forms to win.
