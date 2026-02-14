# Lesson 09: Exercises -- Classes and Objects

---

## Exercise 1: Weapon Class

Create a `Weapon` class with the following specifications:

**Properties:**
- `Name` (string) -- the weapon's name
- `Damage` (int) -- how much damage it deals
- `Durability` (int) -- current durability (starts at MaxDurability)
- `MaxDurability` (int) -- maximum durability

**Validation:**
- Durability cannot go below 0
- Durability cannot exceed MaxDurability

**Constructor:**
- Takes `name`, `damage`, and `maxDurability` as parameters
- Sets Durability to MaxDurability initially

**Methods:**
- `Attack()` -- prints the weapon name and damage, then reduces Durability by 1. If Durability is 0, print "Weapon is broken!" and deal no damage.
- `Repair()` -- restores Durability to MaxDurability. Print "Weapon repaired!"
- `ShowInfo()` -- prints all weapon details: name, damage, durability/maxDurability

**Test your class:**
```
Weapon sword = new Weapon("Iron Sword", 25, 5);
sword.ShowInfo();      // Iron Sword - Damage: 25, Durability: 5/5
sword.Attack();        // Iron Sword strikes for 25 damage! Durability: 4/5
sword.Attack();        // (repeat until broken)
sword.Repair();        // Weapon repaired!
sword.ShowInfo();      // Iron Sword - Damage: 25, Durability: 5/5
```

---

## Exercise 2: Potion Class

Create a `Potion` class with the following specifications:

**Properties:**
- `Name` (string) -- the potion's name
- `HealAmount` (int) -- how much HP it restores per use
- `Price` (int) -- how much it costs
- `Quantity` (int) -- how many you have

**Validation:**
- Quantity cannot go below 0

**Constructor:**
- Takes `name`, `healAmount`, `price`, and `quantity` as parameters

**Methods:**
- `Use()` -- if Quantity > 0, reduce Quantity by 1, print how much it heals, and return the HealAmount. If Quantity is 0, print "No potions left!" and return 0.
- `ShowInfo()` -- prints potion details: name, heal amount, price, quantity remaining

**Test your class:**
```
Potion healthPotion = new Potion("Health Potion", 30, 25, 3);
healthPotion.ShowInfo();    // Health Potion - Heals: 30, Price: 25, Qty: 3

int heal = healthPotion.Use();   // Used Health Potion! Restored 30 HP. Remaining: 2
Console.WriteLine($"Healed for: {heal}");

// Use all potions, then try to use when empty
```

---

## Exercise 3: Monster Class

Create a `Monster` class with the following specifications:

**Properties:**
- `Name` (string, auto-property)
- `HP` (int, full property with validation -- cannot go below 0)
- `MaxHP` (int, auto-property)
- `Attack` (int, auto-property)
- `IsAlive` (bool, read-only computed property -- true when HP > 0)

**Constructor:**
- Takes `name`, `maxHP`, and `attack` as parameters
- Validates that maxHP is at least 1 (if less, set to 1)
- Sets HP to MaxHP

**Methods:**
- `TakeDamage(int damage)` -- reduces HP by damage amount. Print how much damage was taken and remaining HP. If monster dies, print a death message.
- `ShowStatus()` -- prints a health bar visualization:
  ```
  Goblin: [########----] 40/60
  ```

**Test your class:**
```
Monster goblin = new Monster("Goblin", 60, 12);
goblin.ShowStatus();            // Goblin: [####################] 60/60

goblin.TakeDamage(20);         // Goblin takes 20 damage! HP: 40/60
goblin.ShowStatus();            // Goblin: [#############-------] 40/60

goblin.TakeDamage(50);         // Goblin takes 50 damage! HP: 0/60
                                // Goblin has been slain!
Console.WriteLine(goblin.IsAlive);  // False
```

---

## Bonus Challenge

Create a small battle simulation where a `Weapon` is used to fight a `Monster`, and `Potion` is used to heal between fights. Track the weapon's durability and potion count as the battle progresses.
