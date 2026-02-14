# Lesson 06: Exercises -- Loops

---

## Exercise 6-1: Cumulative Sum

Calculate the sum of all numbers from 1 to 100 using a `for` loop.

**Requirements:**
- Use a `for` loop to add numbers 1 through 100
- Print the final result: `"The sum of 1 to 100 is: 5050"`

**Expected output:**
```
The sum of 1 to 100 is: 5050
```

---

## Exercise 6-2: Star Triangle

Print a right-angled triangle made of `*` characters with 5 rows.

**Requirements:**
- Use nested loops (outer loop for rows, inner loop for stars)
- Row 1 has 1 star, row 2 has 2 stars, and so on up to row 5

**Expected output:**
```
*
**
***
****
*****
```

---

## Exercise 6-3: Number Guessing Game

Create a number guessing game where the computer picks a random number and the player tries to guess it.

**Requirements:**
- The computer picks a random number between 1 and 100
- The player enters guesses until they find the correct number
- After each wrong guess, give a hint: `"Too high!"` or `"Too low!"`
- When guessed correctly, show the number of attempts
- Use a `while` loop

**Example output:**
```
=== Number Guessing Game ===
I am thinking of a number between 1 and 100.

Enter your guess: 50
Too high!

Enter your guess: 25
Too low!

Enter your guess: 37
Too low!

Enter your guess: 42
Correct! You got it in 4 attempts!
```

---

## Exercise 6-4: Battle Simulation

Simulate a turn-based battle between a player and an enemy using a `while` loop.

**Requirements:**
- Player: HP = 100, Attack = 15
- Enemy: HP = 80, Attack = 10
- Each round, both sides attack each other once (player attacks first)
- Print the round number and each attack with remaining HP
- If the enemy dies during the player's attack, the enemy does not attack back that round
- Loop until one side reaches 0 HP or below
- Announce the winner

**Example output:**
```
=== Battle Start ===

Round 1:
  You attack the enemy for 15 damage. Enemy HP: 65
  Enemy attacks you for 10 damage. Your HP: 90

Round 2:
  You attack the enemy for 15 damage. Enemy HP: 50
  Enemy attacks you for 10 damage. Your HP: 80

...

Round 6:
  You attack the enemy for 15 damage. Enemy HP: -10
  Enemy defeated!

=== You Win! ===
```
