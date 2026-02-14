# Lesson 02: Exercises

Complete each exercise by writing a C# program. Test your solutions by modifying the `project/Program.cs` file or creating a new console project.

---

## Exercise 2-1: Game Character Profile

Create a game character using all four data types and print a formatted character sheet.

**Requirements:**
- Create variables for: name (`string`), level (`int`), health (`int`), attackPower (`float`), isVIP (`bool`)
- Print a formatted character sheet using string interpolation

**Expected output (example):**
```
=== Character Profile ===
Name:         Shadow Knight
Level:        15
Health:       250
Attack Power: 42.5
VIP Status:   True
=========================
```

---

## Exercise 2-2: Damage Simulation

Simulate a battle sequence where a character takes damage and heals.

**Requirements:**
- Start with HP = 100
- Step 1: Take 25 damage. Print the current HP.
- Step 2: Take 30 damage. Print the current HP.
- Step 3: Drink a healing potion that restores 40 HP. Print the current HP.
- Step 4: Print the total damage taken and total healing received.

**Expected output:**
```
=== Battle Log ===
Starting HP: 100
Took 25 damage! HP: 75
Took 30 damage! HP: 45
Healed 40 HP! HP: 85
--- Summary ---
Total damage taken: 55
Total healing received: 40
Final HP: 85
```

---

## Exercise 2-3: Shop Item

Create a shop item with its details and calculate purchase information.

**Requirements:**
- Create variables: itemName (`string`), price (`float`), quantity (`int`), isOnSale (`bool`)
- If the item is on sale, the discount is 20% (multiply price by 0.8)
- Calculate the total cost for the given quantity
- Print all item info and the total cost

**Expected output (example):**
```
=== Shop Item ===
Item:      Health Potion
Price:     $12.50
Quantity:  3
On Sale:   True
--- Calculation ---
Original total: $37.50
Sale discount:  20%
Final total:    $30.00
```

**Hint:** For this exercise, you can manually calculate the sale price (you do not need `if` statements yet). Just create a separate variable for the discounted price: `float salePrice = price * 0.8f;`

---

## Checking Your Answers

Compare your solutions with `solutions/Program.cs` in this lesson folder.
