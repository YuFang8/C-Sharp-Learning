# Lesson 46 Exercises

## Exercise 1: A* with Weighted Terrain

**Difficulty:** Hard

**Description:** Extend the A* implementation from the tutorial to support weighted terrain. Instead of cells being simply walkable or blocked, each cell has a movement cost.

**Requirements:**
- Replace the `bool[,]` grid with an `int[,]` grid where:
  - 0 = impassable
  - 1 = normal terrain (cost 10 for cardinal, 14 for diagonal)
  - 2 = rough terrain (cost 20 for cardinal, 28 for diagonal)
  - 3 = swamp (cost 30 for cardinal, 42 for diagonal)
- The pathfinder should find the cheapest path, not just the shortest
- Demonstrate with a grid where the shortest path goes through swamp but a longer path through normal terrain is actually cheaper

**What You Will Learn:**
- Weighted graph traversal
- Cost-based pathfinding decisions
- How terrain types affect route planning

---

## Exercise 2: Steering Behavior -- Evade

**Difficulty:** Medium

**Description:** Implement an **Evade** steering behavior. Unlike Flee (which moves away from the threat's current position), Evade predicts where the threat will be in the future and flees from that predicted position.

**Requirements:**
- Method signature: `public Vector2 Evade(Vector2 threatPosition, Vector2 threatVelocity)`
- Calculate prediction time based on distance to threat
- Predict the future position of the threat
- Flee from the predicted position instead of the current position
- The further away the threat, the less prediction time needed

**Formula:**
```
predictionTime = distanceToThreat / MaxSpeed
futurePosition = threatPosition + threatVelocity * predictionTime
steering = Flee(futurePosition)
```

**What You Will Learn:**
- Predictive AI behavior
- Velocity-based position estimation
- Building complex behaviors from simple components
