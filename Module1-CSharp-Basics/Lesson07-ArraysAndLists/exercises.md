# Lesson 07: Exercises -- Arrays and Lists

---

## Exercise 7-1: Grade Statistics

Analyze an array of student scores.

**Requirements:**
- Create an `int` array with these 5 scores: `85, 92, 78, 96, 64`
- Calculate and print:
  - Total (sum of all scores)
  - Average (total / number of scores)
  - Highest score
  - Lowest score
- Use a loop to perform the calculations (do not hardcode the results)

**Expected output:**
```
=== Grade Statistics ===
Scores: 85, 92, 78, 96, 64

Total:   415
Average: 83.0
Highest: 96
Lowest:  64
```

---

## Exercise 7-2: Enemy Manager

Create a simple enemy management system using a `List<string>`.

**Requirements:**
- Start with a list containing: `"Slime"`, `"Goblin"`, `"Wolf"`
- Display all enemies with their index
- Add `"Dragon"` and `"Skeleton"` to the list
- Display the updated list
- Remove `"Goblin"` from the list
- Display the final list
- Print the total number of enemies remaining

**Expected output:**
```
=== Enemy Manager ===

Initial enemies:
  1. Slime
  2. Goblin
  3. Wolf

Adding Dragon and Skeleton...

Updated enemies:
  1. Slime
  2. Goblin
  3. Wolf
  4. Dragon
  5. Skeleton

Removing Goblin...

Final enemies:
  1. Slime
  2. Wolf
  3. Dragon
  4. Skeleton

Total enemies: 4
```

---

## Exercise 7-3: Simple Card Deck

Create a deck of cards, shuffle it, and draw the top 5 cards.

**Requirements:**
- Create a `List<string>` with at least 15 cards (you can use simple names like `"Ace of Spades"`, `"2 of Hearts"`, etc.)
- Shuffle the deck by swapping random elements (loop through the list and swap each card with a random position)
- Draw the top 5 cards (remove them from the list and display them)
- Show how many cards remain in the deck

**Example output** (will vary due to shuffle):
```
=== Card Game ===

Shuffling deck...

Drawing 5 cards:
  1. Queen of Hearts
  2. 7 of Clubs
  3. Ace of Spades
  4. 3 of Diamonds
  5. 10 of Hearts

Cards remaining in deck: 10
```

---

## Exercise 7-4: Shopping Cart

Create an interactive shopping cart with named items and prices.

**Requirements:**
- Use two parallel lists: `List<string>` for item names and `List<double>` for prices
- Provide a menu:
  1. Add item (ask for name and price)
  2. View cart (show all items with prices)
  3. Remove item (by name)
  4. Checkout (show total price)
  5. Exit
- When viewing the cart, show each item with its price and a running total
- When removing, remove from both the name and price lists

**Example interaction:**
```
=== Shopping Cart ===

1. Add item
2. View cart
3. Remove item
4. Checkout
5. Exit
Choose: 1
Item name: Sword
Item price: 150.00
Added: Sword ($150.00)

Choose: 1
Item name: Shield
Item price: 80.50
Added: Shield ($80.50)

Choose: 2

--- Your Cart ---
  1. Sword      $150.00
  2. Shield     $80.50

Choose: 4
Total: $230.50
Thank you for your purchase!
```
