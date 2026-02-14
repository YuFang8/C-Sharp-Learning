# Lesson 13: Exercises

## Exercise 1: Build a Scene Tree

**Difficulty:** Easy

**Description:**
Practice creating and organizing nodes by building a specific scene tree from
scratch. This exercise reinforces the parent-child hierarchy covered in the
tutorial.

**Requirements:**
1. Create a new scene with a **Node2D** root node named `World`.
2. Add a **StaticBody2D** child named `Ground`.
3. Inside `Ground`, add a **CollisionShape2D** and a **ColorRect**.
4. Add another child to `World`: an **Area2D** named `PickupZone`.
5. Inside `PickupZone`, add a **CollisionShape2D** and a **ColorRect**.
6. Save the scene as `res://scenes/World.tscn`.

Your final scene tree should look like this:
```
World (Node2D)
  +-- Ground (StaticBody2D)
  |     +-- CollisionShape2D
  |     +-- ColorRect
  +-- PickupZone (Area2D)
        +-- CollisionShape2D
        +-- ColorRect
```

**Hints:**
- Right-click a node in the Scene panel and select "Add Child Node" to add children.
- You can rename a node by double-clicking its name in the Scene panel.
- Assign a RectangleShape2D resource to each CollisionShape2D in the Inspector.

---

## Exercise 2: Customize the Editor Layout

**Difficulty:** Easy

**Description:**
Familiarize yourself with the Godot editor by rearranging panels and exploring
the docking system. Understanding the editor layout will speed up your workflow
in future lessons.

**Requirements:**
1. Open a project in Godot and identify all five main panels: Scene, Viewport, Inspector, FileSystem, and Output.
2. Drag the FileSystem panel from the bottom-left to the right side, docked below the Inspector.
3. Switch between the 2D, 3D, and Script tabs at the top of the Viewport.
4. Open **Editor > Editor Settings** and change at least one setting (for example, change the editor font size under Interface > Editor > Main Font Size).
5. Reset the layout back to the default by going to **Editor > Editor Layout > Default**.

**Hints:**
- Panels can be dragged by their title bar to different dock positions.
- If a panel disappears, you can re-enable it from the View menu or reset the layout.
- The default editor font size is 14.

---

## Exercise 3: Explore Node Properties and Input Map

**Difficulty:** Easy

**Description:**
Practice inspecting node properties in the Inspector panel and set up custom
input actions using the Input Map. Both skills are essential for every Godot
project you will build.

**Requirements:**
1. Create a new scene with a **Node2D** root. Add a **ColorRect** child.
2. Select the ColorRect and use the Inspector to:
   - Set its **Position** to (100, 100)
   - Set its **Size** to (200, 150)
   - Change its **Color** to any non-white color
3. Open **Project > Project Settings > Input Map**.
4. Add the following custom input actions with the specified key bindings:
   - `move_left` bound to the **A** key
   - `move_right` bound to the **D** key
   - `move_up` bound to the **W** key
   - `move_down` bound to the **S** key
5. Close Project Settings and verify the actions appear by reopening the Input Map tab.

**Hints:**
- To change the ColorRect color, look for the "Color" property in the Inspector.
- Position and Size are under the "Layout" or "Transform" section in the Inspector.
- In the Input Map, type the action name in the text field at the top and click Add, then click the "+" button to assign a key.
