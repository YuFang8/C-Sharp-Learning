# Lesson 50 Exercises

## Exercise 1: Drag and Drop Items

**Difficulty:** Hard

**Description:** Implement drag-and-drop functionality for the inventory grid. The player should be able to click and drag an item from one slot to another.

**Requirements:**
- When the player presses the mouse button on a filled slot, start dragging
- Show the item color as a small rectangle following the cursor
- When the player releases the mouse button on another slot:
  - If the target slot is empty, move the item there
  - If the target slot has the same item type, stack them (up to max stack)
  - If the target slot has a different item, swap the two items
- If the player releases the mouse outside the inventory grid, cancel the drag
- Visual feedback: dim the source slot while dragging

**Hints:**
- Use `_Input` to track mouse position and button state, or use Godot's built-in `_GetDragData`, `_CanDropData`, and `_DropData` methods on `Control` nodes.
- Track the dragged slot index in a field and clear it when the drag ends.

---

## Exercise 2: Shop System

**Difficulty:** Hard

**Description:** Build a shop UI where the player can buy items from a merchant using gold coins from their inventory.

**Requirements:**
- Create a `ShopData` JSON format:
  ```json
  {
      "shop_name": "General Store",
      "items": [
          { "item_id": "health_potion", "price": 10 },
          { "item_id": "iron_sword", "price": 50 },
          { "item_id": "leather_armor", "price": 30 }
      ]
  }
  ```
- Shop UI displays available items with prices
- "Buy" button checks if player has enough gold coins and enough inventory space
- When buying: deduct gold coins and add the purchased item
- "Sell" button lets the player sell items for half their shop price
- Show the player's current gold total at the top of the shop UI
- Open the shop through dialogue: add a `"action": "open_shop:general_store"` action type

**Hints:**
- Count gold coins by iterating through inventory slots looking for the "gold_coin" item ID.
- To deduct gold, remove the appropriate quantity from gold coin stacks.
- Add a new action handler in `ExecuteAction` for the "open_shop:" prefix.

## Solutions

No pre-built solution files for these exercises. Use the techniques from the tutorial to implement them.
