# Lesson 48 Exercises

## Exercise 1: Dialogue Tree Validator

**Difficulty:** Medium

**Description:** Write a C# class `DialogueValidator` that checks a dialogue data structure for common errors before the game runs.

**Requirements:**
- Method signature: `public static List<string> Validate(DialogueData data)`
- Check that a "start" node exists
- Check that every `next` reference points to a valid node ID or "end"
- Check that every choice `next` reference points to a valid node ID or "end"
- Check that no node is unreachable (not referenced by any other node's `next` or choice)
- Return a list of error/warning strings describing each issue found
- Return an empty list if the dialogue is valid

**Example output:**
```
"Error: No 'start' node found."
"Error: Node 'buy_menu' references non-existent node 'buy_items'."
"Warning: Node 'secret_ending' is unreachable."
```

**Hints:**
- Use a `HashSet<string>` to track which nodes are referenced by other nodes.
- Always add "start" to the referenced set since it is the implicit entry point.
- Iterate through all nodes checking both `Next` fields and choice `Next` fields.

---

## Exercise 2: Dialogue Condition System

**Difficulty:** Hard

**Description:** Extend the dialogue system to support **conditions** on choices. A choice should only appear if its condition is met.

**Requirements:**
- Add a `condition` field to the dialogue JSON choice format:
  ```json
  {
      "text": "I have the key.",
      "next": "unlock_door",
      "condition": "has_item:iron_key"
  }
  ```
- Implement a `ConditionChecker` class that evaluates conditions:
  - `has_item:<item_id>` -- true if the player has the item in inventory
  - `not_has_item:<item_id>` -- true if the player does NOT have the item
- When displaying choices, filter out choices whose conditions are not met
- If all choices are filtered out, treat the node as having no choices (just a `next` line)

**Hints:**
- Parse the condition string by splitting on the colon character.
- The `ConditionChecker` will need a reference to the inventory system (covered in Lesson 49).

---

## Exercise 3: Conversation Memory

**Difficulty:** Hard

**Description:** Implement a system where NPCs remember previous conversations and offer different dialogue based on how many times you have talked to them.

**Requirements:**
- Track how many times the player has talked to each NPC (by dialogue ID)
- Support multiple dialogue files per NPC: `merchant_first.json`, `merchant_repeat.json`
- First interaction uses `_first.json`, subsequent interactions use `_repeat.json`
- Add a `visit_count` condition type: `"condition": "visit_count:merchant:>2"` means this choice only appears if you have talked to the merchant more than 2 times
- Persist conversation memory between scenes (store in the DialogueManager singleton)

**Hints:**
- Use a `Dictionary<string, int>` in the DialogueManager to track visit counts.
- Increment the count each time `StartDialogue` is called for a given ID.

## Solutions

Solution files are provided in the `solutions/` directory:
- `Exercise1_DialogueValidator.cs` -- Dialogue tree validation
