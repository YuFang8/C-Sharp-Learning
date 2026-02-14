# Lesson 07: Arrays and Lists

## Introduction

So far, we have stored single values in variables: one number, one string, one boolean. But what if you need to store 10 enemy names? 100 scores? A player's entire inventory? That is where arrays and lists come in.

- **Array:** A fixed-size collection of elements of the same type
- **List:** A dynamic-size collection that can grow and shrink

---

## 7.1 Arrays

### Declaration and Initialization

There are two ways to create an array:

```csharp
// Method 1: Declare size, then assign values
int[] scores = new int[5];
scores[0] = 90;
scores[1] = 85;
scores[2] = 78;
scores[3] = 92;
scores[4] = 88;

// Method 2: Initialize directly with values
string[] weapons = { "Wood Sword", "Iron Sword", "Holy Sword", "Dark Sword" };
```

### Accessing Elements by Index

Array indices start at **0**, not 1:

```csharp
string[] weapons = { "Wood Sword", "Iron Sword", "Holy Sword", "Dark Sword" };

Console.WriteLine(weapons[0]);  // Wood Sword (first element)
Console.WriteLine(weapons[1]);  // Iron Sword (second element)
Console.WriteLine(weapons[3]);  // Dark Sword (last element)
```

**Warning:** Accessing an index that does not exist (like `weapons[4]` in a 4-element array) causes an `IndexOutOfRangeException` error.

### Array Length

Use `.Length` to get the number of elements:

```csharp
Console.WriteLine($"Weapon count: {weapons.Length}");  // 4
```

---

## 7.2 Traversing Arrays

### Using a for Loop

Use this when you need the index (position number):

```csharp
string[] items = { "Potion", "Key", "Map", "Gold" };

for (int i = 0; i < items.Length; i++)
{
    Console.WriteLine($"{i + 1}. {items[i]}");
}
// Output:
// 1. Potion
// 2. Key
// 3. Map
// 4. Gold
```

### Using a foreach Loop

Use this when you just need each element and do not care about the index:

```csharp
foreach (string item in items)
{
    Console.WriteLine($"- {item}");
}
// Output:
// - Potion
// - Key
// - Map
// - Gold
```

`foreach` is cleaner and less error-prone when you do not need the index. Use `for` when you need the index or want to modify elements.

---

## 7.3 List<T> -- Dynamic Lists

Arrays have a fixed size. If you need to add and remove elements dynamically, use `List<T>`:

### Creating a List

```csharp
List<string> inventory = new List<string>();
```

### Common Operations

```csharp
// Add items
inventory.Add("Potion");
inventory.Add("Sword");
inventory.Add("Shield");
inventory.Add("Potion");  // duplicates are allowed

// Check count
Console.WriteLine($"Item count: {inventory.Count}");  // 4

// Access by index (just like arrays)
Console.WriteLine(inventory[0]);  // Potion
Console.WriteLine(inventory[1]);  // Sword

// Check if an item exists
if (inventory.Contains("Sword"))
{
    Console.WriteLine("You have a weapon to fight!");
}

// Remove by value (removes FIRST match only)
inventory.Remove("Potion");
// List is now: Sword, Shield, Potion

// Remove by index
inventory.RemoveAt(0);
// List is now: Shield, Potion

// Clear all items
inventory.Clear();
// List is now empty
```

### Traversing a List

Works exactly like arrays:

```csharp
List<string> backpack = new List<string> { "Potion", "Sword", "Shield" };

// for loop
for (int i = 0; i < backpack.Count; i++)
{
    Console.WriteLine($"{i + 1}. {backpack[i]}");
}

// foreach loop
foreach (string item in backpack)
{
    Console.WriteLine($"- {item}");
}
```

**Note:** For Lists, use `.Count` instead of `.Length`.

---

## 7.4 Dictionary<TKey, TValue> -- Key-Value Pairs

Sometimes you need to look up a value by a name or key, not by an index number. A `Dictionary<TKey, TValue>` stores **key-value pairs**, where each key maps to exactly one value.

### Creating and Using a Dictionary

```csharp
// Dictionary stores key-value pairs
Dictionary<string, int> inventory = new Dictionary<string, int>();

// Add items
inventory["Sword"] = 1;
inventory["Potion"] = 5;
inventory["Arrow"] = 20;

// Access by key
Console.WriteLine(inventory["Potion"]);  // 5

// Check if key exists
if (inventory.ContainsKey("Shield"))
{
    Console.WriteLine("You have a shield!");
}
else
{
    Console.WriteLine("No shield found.");
}

// Safer access with TryGetValue
if (inventory.TryGetValue("Sword", out int count))
{
    Console.WriteLine($"You have {count} sword(s)");
}

// Loop through all entries
foreach (var kvp in inventory)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}

// Remove an entry
inventory.Remove("Arrow");

// Count entries
Console.WriteLine($"Unique items: {inventory.Count}");
```

### Game Examples

```csharp
// Enemy stats lookup
Dictionary<string, int> enemyHP = new()
{
    { "Slime", 30 },
    { "Goblin", 50 },
    { "Dragon", 500 }
};

// Score tracking
Dictionary<string, int> highScores = new()
{
    { "Alice", 9500 },
    { "Bob", 8200 },
    { "Carol", 7800 }
};

// Item prices
Dictionary<string, int> shop = new()
{
    { "Health Potion", 50 },
    { "Mana Potion", 75 },
    { "Iron Sword", 200 }
};
```

### When to Use Dictionary vs List

- Use a **Dictionary** when you need to look something up by name or key (e.g., "What is the price of Iron Sword?")
- Use a **List** when you have an ordered collection and access items by position (e.g., "What is the third item in my inventory?")

**Note:** The `new()` shorthand (used in the game examples above) works when the type is clear from the variable declaration on the left side. It is equivalent to writing `new Dictionary<string, int>()`.

---

## 7.5 Array vs List vs Dictionary: When to Use Which

| Feature          | Array              | List<T>             | Dictionary<TKey, TValue>   |
|------------------|--------------------|---------------------|----------------------------|
| Size             | Fixed at creation  | Can grow and shrink | Can grow and shrink        |
| Add elements     | Not possible       | `.Add(item)`        | `dict[key] = value`       |
| Remove elements  | Not possible       | `.Remove(item)`     | `.Remove(key)`            |
| Access           | By index           | By index            | By key                     |
| Performance      | Slightly faster    | Slightly slower     | Fast key lookup            |
| Length/Count      | `.Length`          | `.Count`            | `.Count`                  |
| Best for         | Fixed data         | Dynamic data        | Key-value lookups          |

**Rule of thumb:**
- Use **arrays** when the size is known and will not change (days of the week, a fixed set of options)
- Use **lists** when you need to add or remove items (inventory, enemy list, high scores)
- Use **dictionaries** when you need to look up values by a unique key (item prices, enemy stats, player scores)

---

## 7.6 Game Example: Interactive Inventory System

Here is a complete example that combines everything:

```csharp
List<string> backpack = new List<string>();
bool isRunning = true;

Console.WriteLine("=== Inventory Management System ===");

while (isRunning)
{
    Console.WriteLine("\n1. View inventory");
    Console.WriteLine("2. Add item");
    Console.WriteLine("3. Remove item");
    Console.WriteLine("4. Search item");
    Console.WriteLine("5. Exit");
    Console.Write("Choose: ");

    string choice = Console.ReadLine()!;

    switch (choice)
    {
        case "1":
            if (backpack.Count == 0)
            {
                Console.WriteLine("Inventory is empty!");
            }
            else
            {
                Console.WriteLine("\n--- Inventory ---");
                for (int i = 0; i < backpack.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {backpack[i]}");
                }
            }
            break;

        case "2":
            Console.Write("Enter item name: ");
            string newItem = Console.ReadLine()!;
            backpack.Add(newItem);
            Console.WriteLine($"Added: {newItem}");
            break;

        case "3":
            Console.Write("Enter item to remove: ");
            string removeItem = Console.ReadLine()!;
            if (backpack.Contains(removeItem))
            {
                backpack.Remove(removeItem);
                Console.WriteLine($"Removed: {removeItem}");
            }
            else
            {
                Console.WriteLine("Item not found!");
            }
            break;

        case "4":
            Console.Write("Enter item to search: ");
            string searchItem = Console.ReadLine()!;
            if (backpack.Contains(searchItem))
            {
                Console.WriteLine($"Found: {searchItem} is in your inventory!");
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
            break;

        case "5":
            isRunning = false;
            Console.WriteLine("Goodbye!");
            break;

        default:
            Console.WriteLine("Invalid choice!");
            break;
    }
}
```

---

## Summary

| Concept                | Syntax                                              |
|------------------------|-----------------------------------------------------|
| Declare array          | `int[] arr = new int[5];`                           |
| Initialize array       | `string[] arr = { "a", "b", "c" };`                |
| Access element         | `arr[0]`, `arr[1]`, etc.                            |
| Array length           | `arr.Length`                                         |
| Create List            | `List<string> list = new List<string>();`           |
| Add to List            | `list.Add("item");`                                  |
| Remove from List       | `list.Remove("item");`                               |
| List count             | `list.Count`                                         |
| Check if exists        | `list.Contains("item")`                              |
| Create Dictionary      | `Dictionary<string, int> dict = new();`             |
| Add/set by key         | `dict["key"] = value;`                               |
| Access by key          | `dict["key"]`                                        |
| Check key exists       | `dict.ContainsKey("key")`                            |
| Safe access            | `dict.TryGetValue("key", out int val)`              |
| Remove by key          | `dict.Remove("key")`                                 |
| Dictionary count       | `dict.Count`                                         |
| for loop traversal     | `for (int i = 0; i < arr.Length; i++)`              |
| foreach traversal      | `foreach (var item in arr)`                         |

---

## Next Steps

Try running the project in the `project/` folder, then attempt the exercises in `exercises.md`. Check your answers against `solutions/Program.cs` when you are done.
