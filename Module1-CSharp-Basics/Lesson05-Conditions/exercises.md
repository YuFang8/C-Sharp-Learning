# Lesson 05: Exercises -- Conditions (if/else)

---

## Exercise 5-1: Login Validation

Write a program that asks the user to enter a username and a password.

**Requirements:**
- The correct username is `"admin"`
- The correct password is `"123456"`
- If both are correct, print `"Login successful! Welcome, admin."`
- If the username is wrong, print `"Invalid username."`
- If the username is correct but the password is wrong, print `"Incorrect password."`

**Example output:**
```
Enter username: admin
Enter password: 123456
Login successful! Welcome, admin.
```

```
Enter username: admin
Enter password: wrong
Incorrect password.
```

---

## Exercise 5-2: Shop Purchase

A player wants to buy an item from a shop.

**Requirements:**
- Player starts with `100` gold
- The item costs `50` gold
- Ask the player if they want to buy the item (y/n)
- If they choose yes AND have enough gold, deduct the price and print the remaining gold
- If they do not have enough gold, print `"Not enough gold!"`
- If they choose no, print `"Maybe next time."`
- After the first purchase, ask again (they can try to buy a second time to test the "not enough gold" path)

**Example output:**
```
You have 100 gold.
Iron Sword costs 50 gold. Buy? (y/n): y
Purchase successful! Remaining gold: 50

You have 50 gold.
Iron Sword costs 50 gold. Buy? (y/n): y
Purchase successful! Remaining gold: 0

You have 0 gold.
Iron Sword costs 50 gold. Buy? (y/n): y
Not enough gold!
```

---

## Exercise 5-3: Level Gate

A dungeon gate requires the player to meet two conditions to enter.

**Requirements:**
- Ask the player to input their level (integer)
- Ask the player if they have a key (1 = yes, 0 = no)
- The gate requires: level >= 10 AND has a key
- If both conditions are met: `"The gate opens! You may enter the dungeon."`
- If level is too low (regardless of key): `"You must be at least level 10."`
- If level is sufficient but no key: `"You need a key to open this gate."`

**Example output:**
```
Enter your level: 15
Do you have a key? (1=yes, 0=no): 1
The gate opens! You may enter the dungeon.
```

```
Enter your level: 8
Do you have a key? (1=yes, 0=no): 1
You must be at least level 10.
```

---

## Exercise 5-4: Grade Rating System

Write a score rating system that converts a numeric score to a letter grade.

**Requirements:**
- Ask the user to input a score (0-100)
- First, validate the input: if the score is less than 0 or greater than 100, print `"Invalid score."`
- Convert using this scale:
  - 90-100: `S`
  - 80-89: `A`
  - 70-79: `B`
  - 60-69: `C`
  - Below 60: `F`
- Print the grade and a short message
- **Bonus:** Use a `switch` statement with score / 10 to solve this

**Example output:**
```
Enter your score (0-100): 87
Grade: A - Excellent!
```

```
Enter your score (0-100): 55
Grade: F - Failed. Try harder next time.
```

```
Enter your score (0-100): 105
Invalid score.
```
