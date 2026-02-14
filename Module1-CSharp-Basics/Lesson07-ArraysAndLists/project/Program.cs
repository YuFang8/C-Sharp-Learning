// Lesson 07 Demo: Arrays and Lists
// ==================================
// This demo shows an interactive inventory system.

// --- Array Basics ---
Console.WriteLine("=== Array Basics ===\n");

string[] weapons = { "Wood Sword", "Iron Sword", "Holy Sword", "Dark Sword" };

Console.WriteLine("Available weapons:");
for (int i = 0; i < weapons.Length; i++)
{
    Console.WriteLine($"  [{i}] {weapons[i]}");
}
Console.WriteLine($"Total: {weapons.Length} weapons\n");

// --- foreach Demo ---
int[] playerStats = { 100, 50, 30, 20, 10 };
string[] statNames = { "HP", "MP", "ATK", "DEF", "SPD" };

Console.WriteLine("=== Player Stats ===\n");
for (int i = 0; i < statNames.Length; i++)
{
    Console.WriteLine($"  {statNames[i],-5}: {playerStats[i]}");
}

// --- List-based Interactive Inventory ---
Console.WriteLine("\n=== Interactive Inventory System ===\n");

List<string> inventory = new List<string>();
List<int> quantities = new List<int>();

// Pre-load some items
inventory.Add("Health Potion");
quantities.Add(3);
inventory.Add("Iron Sword");
quantities.Add(1);
inventory.Add("Leather Armor");
quantities.Add(1);
inventory.Add("Torch");
quantities.Add(5);

bool running = true;

while (running)
{
    Console.WriteLine("\n--- Inventory Menu ---");
    Console.WriteLine("  1. View inventory");
    Console.WriteLine("  2. Add item");
    Console.WriteLine("  3. Use item");
    Console.WriteLine("  4. Drop item");
    Console.WriteLine("  5. Sort inventory");
    Console.WriteLine("  6. Exit");
    Console.Write("Choose (1-6): ");

    string choice = Console.ReadLine()!;

    switch (choice)
    {
        case "1":  // View inventory
            if (inventory.Count == 0)
            {
                Console.WriteLine("\n  Your inventory is empty.");
            }
            else
            {
                Console.WriteLine($"\n  --- Backpack ({inventory.Count} items) ---");
                for (int i = 0; i < inventory.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {inventory[i]} x{quantities[i]}");
                }
            }
            break;

        case "2":  // Add item
            Console.Write("  Item name: ");
            string newItem = Console.ReadLine()!;
            Console.Write("  Quantity: ");
            int qty = int.Parse(Console.ReadLine()!);

            // Check if item already exists
            int existingIndex = inventory.IndexOf(newItem);
            if (existingIndex >= 0)
            {
                quantities[existingIndex] += qty;
                Console.WriteLine($"  Updated: {newItem} (now x{quantities[existingIndex]})");
            }
            else
            {
                inventory.Add(newItem);
                quantities.Add(qty);
                Console.WriteLine($"  Added: {newItem} x{qty}");
            }
            break;

        case "3":  // Use item
            if (inventory.Count == 0)
            {
                Console.WriteLine("  Nothing to use!");
                break;
            }
            Console.Write("  Enter item name to use: ");
            string useItem = Console.ReadLine()!;
            int useIndex = inventory.IndexOf(useItem);
            if (useIndex >= 0)
            {
                quantities[useIndex]--;
                Console.WriteLine($"  Used: {useItem}!");
                if (quantities[useIndex] <= 0)
                {
                    inventory.RemoveAt(useIndex);
                    quantities.RemoveAt(useIndex);
                    Console.WriteLine($"  {useItem} has been used up and removed from inventory.");
                }
                else
                {
                    Console.WriteLine($"  Remaining: {useItem} x{quantities[useIndex]}");
                }
            }
            else
            {
                Console.WriteLine("  Item not found!");
            }
            break;

        case "4":  // Drop item
            if (inventory.Count == 0)
            {
                Console.WriteLine("  Nothing to drop!");
                break;
            }
            Console.Write("  Enter item name to drop: ");
            string dropItem = Console.ReadLine()!;
            int dropIndex = inventory.IndexOf(dropItem);
            if (dropIndex >= 0)
            {
                Console.WriteLine($"  Dropped: {inventory[dropIndex]} x{quantities[dropIndex]}");
                inventory.RemoveAt(dropIndex);
                quantities.RemoveAt(dropIndex);
            }
            else
            {
                Console.WriteLine("  Item not found!");
            }
            break;

        case "5":  // Sort inventory
            if (inventory.Count <= 1)
            {
                Console.WriteLine("  Nothing to sort.");
                break;
            }
            // Simple bubble sort on both lists together
            for (int i = 0; i < inventory.Count - 1; i++)
            {
                for (int j = 0; j < inventory.Count - 1 - i; j++)
                {
                    if (string.Compare(inventory[j], inventory[j + 1]) > 0)
                    {
                        // Swap names
                        string tempName = inventory[j];
                        inventory[j] = inventory[j + 1];
                        inventory[j + 1] = tempName;

                        // Swap quantities
                        int tempQty = quantities[j];
                        quantities[j] = quantities[j + 1];
                        quantities[j + 1] = tempQty;
                    }
                }
            }
            Console.WriteLine("  Inventory sorted alphabetically!");
            break;

        case "6":  // Exit
            running = false;
            Console.WriteLine("\n  Closing inventory. Goodbye!");
            break;

        default:
            Console.WriteLine("  Invalid choice. Try again.");
            break;
    }
}

Console.WriteLine("\n=== Demo Complete ===");
