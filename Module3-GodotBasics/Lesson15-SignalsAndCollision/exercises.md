# Lesson 15: Exercises

## Exercise 1: Danger Zone

Add a danger zone to the scene. When the player enters the danger zone, they take
10 damage. The danger zone should be a red rectangle that stays in the scene (it
does not disappear like a pickup).

**Requirements:**
- Create a new Area2D named "DangerZone" with a CollisionShape2D and a red ColorRect
- When the player enters, call `TakeDamage(10)` on the player
- The damage should only apply once when entering (not continuously)
- Print the remaining health to the console

**Hints:**
- Use the `BodyEntered` signal on the Area2D
- Check if the body is a Player using `body is Player`
- Cast the body: `var player = (Player)body;`
- Call `player.TakeDamage(10);`

---

## Exercise 2: Health Pickup

Add a health pickup that heals the player by 25 HP when collected. The pickup
should disappear after being collected.

**Requirements:**
- Create a new Area2D named "HealthPickup" with a CollisionShape2D and a green ColorRect
- When the player enters, heal them by 25
- Health should not exceed 100 (max health)
- Remove the pickup after collection
- Print the new health to the console

**Hints:**
- This is very similar to the existing Pickup, but calls `Heal()` instead
- Add a `Heal(int amount)` method to the Player if it does not already exist
- Use `Mathf.Min(Health + amount, 100)` to cap health at 100

---

## Exercise 3: Health Changed Signal

Create a custom signal on the Player that fires whenever health changes. Connect
to this signal from the Main scene script and print a formatted message.

**Requirements:**
- Add a `[Signal]` delegate `HealthChangedEventHandler(int newHealth)` to Player
- Emit this signal in both `TakeDamage()` and `Heal()` methods
- Create a script on the Main node that connects to this signal
- When health changes, print: `"[Health Update] Player health: {newHealth}/100"`

**Hints:**
- Define the signal: `[Signal] public delegate void HealthChangedEventHandler(int newHealth);`
- Emit it: `EmitSignal(SignalName.HealthChanged, Health);`
- Connect from Main.cs: `player.Connect("HealthChanged", new Callable(this, nameof(OnHealthChanged)));`
