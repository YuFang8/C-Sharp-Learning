# Lesson 49 Exercises

## Exercise 1: Item Crafting System

**Difficulty:** Medium

**Description:** Create a simple crafting system where the player can combine items from their inventory.

**Requirements:**
- Define a `CraftingRecipe` class:
  ```csharp
  public class CraftingRecipe
  {
      public string ResultItemId;
      public int ResultQuantity;
      public Dictionary<string, int> Ingredients; // itemId -> quantity needed
  }
  ```
- Create a `CraftingManager` with at least 3 recipes:
  - 2 Iron Ore + 1 Coal -> 1 Iron Sword
  - 3 Herbs -> 1 Health Potion
  - 1 Iron Sword + 1 Magic Ring -> 1 Enchanted Sword
- Method `CanCraft(CraftingRecipe recipe)` checks if the player has all ingredients
- Method `Craft(CraftingRecipe recipe)` removes ingredients and adds the result
- Write a simple crafting UI with a list of available recipes and a "Craft" button

**Hints:**
- You will need to add new items (Iron Ore, Coal, Herbs, Enchanted Sword) to the ItemDatabase.
- To check ingredient availability, iterate through the inventory slots and count matching items.

---

## Exercise 2: Save and Load Inventory

**Difficulty:** Medium

**Description:** Implement save/load functionality for the inventory using JSON files.

**Requirements:**
- Method `SaveInventory(string filePath)` serializes the inventory to JSON:
  ```json
  {
      "slots": [
          { "item_id": "health_potion", "quantity": 3 },
          { "item_id": null, "quantity": 0 },
          ...
      ],
      "weapon": { "item_id": "iron_sword", "quantity": 1 },
      "armor": { "item_id": null, "quantity": 0 },
      "accessory": { "item_id": "magic_ring", "quantity": 1 }
  }
  ```
- Method `LoadInventory(string filePath)` restores the inventory from JSON
- Use `FileAccess` for file I/O and Godot's `Json` class for parsing
- Handle errors gracefully (missing file, corrupted data, unknown item IDs)
- Save file path: `user://save_inventory.json`

**Hints:**
- Serialize each slot as a dictionary with `item_id` and `quantity`.
- When loading, look up items from the ItemDatabase by ID.
- Always validate that the loaded item ID exists before assigning it.

---

## Exercise 3: Item Rarity System

**Difficulty:** Medium

**Description:** Add a rarity system to items with visual feedback in the inventory UI.

**Requirements:**
- Define an `ItemRarity` enum: Common, Uncommon, Rare, Epic, Legendary
- Add a `Rarity` property to `ItemData`
- Each rarity has a border color:
  - Common: Gray (0.5, 0.5, 0.5)
  - Uncommon: Green (0.2, 0.8, 0.2)
  - Rare: Blue (0.2, 0.4, 1.0)
  - Epic: Purple (0.6, 0.2, 0.9)
  - Legendary: Gold (1.0, 0.8, 0.1)
- Draw a colored border around inventory slots based on the item's rarity
- Show the rarity name in the tooltip with the matching color
- Sort function: add a "Sort by Rarity" button that rearranges inventory items from highest rarity to lowest

**Hints:**
- Create a `RarityItemData` subclass of `ItemData` with the additional `Rarity` property.
- Use a custom `IComparer<InventorySlot>` for the sort function.

## Solutions

Solution files are provided in the `solutions/` directory:
- `Exercise2_InventorySave.cs` -- Save/load inventory
- `Exercise3_ItemRarity.cs` -- Item rarity system
