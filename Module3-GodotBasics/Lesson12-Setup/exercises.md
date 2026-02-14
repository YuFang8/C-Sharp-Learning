# Lesson 12: Exercises

## Exercise 1: Verify Your Development Environment

**Difficulty:** Easy

**Description:**
Confirm that all required tools are installed and accessible from your terminal.
This exercise ensures your environment is ready before you start building projects.

**Requirements:**
1. Open Terminal and run `dotnet --version`. Verify it prints a version number (8.x or later).
2. Run `echo $DOTNET_ROOT` and confirm it prints a valid path (not empty).
3. Run `ls $DOTNET_ROOT/dotnet` and confirm it does not produce an error.
4. Launch Godot and verify the title bar includes "mono" or ".NET" in the version string.
5. Open VS Code and confirm the C# Dev Kit extension is installed (check the Extensions panel).

**Hints:**
- If `DOTNET_ROOT` is empty, revisit Section 12.1 and add the export line to `~/.zshrc`.
- If Godot does not show "mono" or ".NET", you may have installed the standard edition by mistake.
- You can check VS Code extensions from the terminal with `code --list-extensions | grep csdevkit`.

---

## Exercise 2: Create and Run a New Godot C# Project

**Difficulty:** Easy

**Description:**
Create a brand-new Godot project from scratch, attach a C# script, and verify
that C# compilation and execution work correctly.

**Requirements:**
1. Open the Godot Project Manager and create a new project called `SetupTest`.
2. Choose the **Compatibility** renderer.
3. Create a new scene with a **Node2D** root node. Save it as `res://scenes/Main.tscn`.
4. Attach a C# script to the root node. Save it as `res://scripts/Main.cs`.
5. Add `GD.Print("Setup verified!");` inside the `_Ready()` method.
6. Set `Main.tscn` as the main scene in Project Settings.
7. Press Play (F5) and confirm `Setup verified!` appears in the Output panel.

**Hints:**
- If the Build menu shows errors, make sure the `.csproj` file exists in the project root.
- If VS Code shows red squiggles, open the `.sln` file instead of the individual `.cs` file.
- Remember to save the scene before running.

---

## Exercise 3: Explore the Project Files

**Difficulty:** Easy

**Description:**
After creating the project in Exercise 2, examine the files that Godot generated
on disk. Understanding the project structure early will help you navigate
confidently in later lessons.

**Requirements:**
1. Open the project folder in Finder (or your file manager).
2. Identify and open `project.godot` in a text editor. Find the line that sets the project name.
3. Open the `.csproj` file. Confirm it targets `net8.0` and uses `Godot.NET.Sdk`.
4. Locate the `.godot/` directory. Note that this is a cache directory and should not be edited.
5. Write down the purpose of each file you found (project.godot, .csproj, .sln, .godot/).

**Hints:**
- The `project.godot` file is plain text in INI format.
- The `.csproj` file is XML. Look for the `<TargetFramework>` and `Sdk` attributes.
- The `.godot/` directory is hidden by default on macOS. Use `Cmd+Shift+.` in Finder to show hidden files.
