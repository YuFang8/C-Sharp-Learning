# Lesson 12: Installation & Configuration

## Overview

This lesson walks you through installing everything you need to develop Godot games
with C#. By the end, you will have Godot 4.6 .NET, the .NET SDK, and VS Code fully
configured and ready for C# game development.

---

## 12.1 Install the .NET SDK

Godot 4.6 targets **.NET 8** (Long-Term Support). You need the .NET SDK installed on
your Mac to compile C# scripts.

### Option A: Homebrew (Recommended)

```bash
# Install .NET SDK
brew install dotnet

# Verify the installation
dotnet --version
# Expected output: 8.0.x or 10.0.x (both work)
```

If you install .NET 10 via Homebrew, that is perfectly fine. The .NET 10 SDK can
target and build `net8.0` projects without conflicts.

### Option B: Manual Install

1. Visit https://dotnet.microsoft.com/download
2. Download the macOS installer for .NET 8 SDK
3. Run the `.pkg` installer
4. Open Terminal and verify: `dotnet --version`

### Configure Your Shell (Important)

After installing, add the .NET root path to your shell profile so Godot can find it.

For **zsh** (default on modern macOS), add this line to `~/.zshrc`:

```bash
export DOTNET_ROOT="/opt/homebrew/opt/dotnet/libexec"
```

Then reload your shell:

```bash
source ~/.zshrc
```

If you installed .NET manually (not via Homebrew), the path is typically:

```bash
export DOTNET_ROOT="/usr/local/share/dotnet"
```

You can verify the path is correct by running:

```bash
ls $DOTNET_ROOT/dotnet
```

If it prints the path without error, you are set.

---

## 12.2 Install Godot 4.6 .NET Edition

The latest stable version is **Godot 4.6** (released January 26, 2026).

**CRITICAL**: You must install the **.NET version** of Godot, not the standard version.
The standard version only supports GDScript and cannot run C# code at all.

### Option A: Homebrew (Recommended)

```bash
# Install Godot .NET version
brew install --cask godot-mono

# Launch Godot to verify
open -a "Godot_mono"
```

### Option B: Manual Download

1. Visit https://godotengine.org/download
2. Click the download button
3. Look for the **.NET** variant (it will say "Godot Engine - .NET" or similar)
4. Download the macOS version
5. Extract the ZIP file
6. Drag the Godot app to your Applications folder
7. Right-click the app and select "Open" the first time (to bypass Gatekeeper)

### How to Tell If You Have the Right Version

When you launch Godot, the window title bar should say something like
"Godot Engine v4.6.stable.mono". The word "mono" or ".NET" indicates you have the
correct version.

If you open the Project Manager and try to create a project, you should see C# listed
as an available scripting language option.

---

## 12.3 Install and Configure VS Code

VS Code is the recommended external editor for writing C# scripts in Godot.

### Step 1: Install VS Code

If you do not already have it:

```bash
brew install --cask visual-studio-code
```

Or download from https://code.visualstudio.com/

### Step 2: Install Required Extensions

Open VS Code and install these extensions:

| Extension | Publisher | Purpose |
|-----------|-----------|---------|
| **C# Dev Kit** | Microsoft | Full C# language support, IntelliSense, debugging |
| **C#** | Microsoft | Core C# language support (installed with Dev Kit) |

To install from the command line:

```bash
code --install-extension ms-dotnettools.csdevkit
```

### Step 3: Configure Godot to Use VS Code

1. Open Godot
2. Go to **Editor > Editor Settings**
3. In the search bar, type **"External Editor"**
4. Set **Exec Path** to your VS Code binary:
   - macOS typical path: `/Applications/Visual Studio Code.app/Contents/Resources/app/bin/code`
5. Set **Exec Flags** to: `{project} --goto {file}:{line}:{col}`

Now when you double-click a `.cs` file in Godot's FileSystem panel, it will open
directly in VS Code at the correct line.

---

## 12.4 Create Your First Project

### Step 1: Open the Project Manager

Launch Godot. You will see the Project Manager, which lists all your Godot projects.

### Step 2: Create a New Project

1. Click **"New Project"**
2. **Project Name**: Enter `MyFirstGame`
3. **Project Path**: Choose a folder (for example, `~/Desktop/GodotProjects/`)
4. **Renderer**: Select **Compatibility**
   - Compatibility is recommended for 2D games. It uses OpenGL and works on the
     widest range of hardware.
   - "Forward+" is for advanced 3D. "Mobile" is for mobile-optimized 3D.
5. Click **"Create & Edit"**

### What Gets Created

After clicking Create & Edit, Godot generates a project folder with these files:

```
MyFirstGame/
  project.godot         <- Project settings file
  MyFirstGame.csproj    <- C# project file for .NET builds
  MyFirstGame.sln       <- .NET solution file
  .godot/               <- Godot cache (auto-generated, do not edit)
```

### Understanding project.godot

The `project.godot` file is a text-based configuration file that stores all your
project settings. You rarely edit it by hand, but it is useful to know its structure:

```ini
config_version=5

[application]
config/name="MyFirstGame"
run/main_scene="res://scenes/Main.tscn"
config/features=PackedStringArray("4.6", "C#", "Forward Plus")

[dotnet]
project/assembly_name="MyFirstGame"
```

### Understanding the .csproj File

The `.csproj` file tells .NET how to build your project:

```xml
<Project Sdk="Godot.NET.Sdk/4.6.0">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <EnableDynamicLoading>true</EnableDynamicLoading>
  </PropertyGroup>
</Project>
```

Key points:
- `Godot.NET.Sdk/4.6.0` is a special SDK that knows how to compile Godot C# scripts
- `net8.0` means it targets .NET 8
- `EnableDynamicLoading` is required for Godot's hot-reload system

---

## 12.5 Verify C# Works

After creating your first project, verify that C# scripting is functional.

### Step 1: Create a Test Scene

1. In the Godot editor, click **Scene > New Scene** (or use the "+" tab)
2. Click **"Other Node"** and select **Node2D** as the root node
3. Press `Ctrl+S` (or `Cmd+S` on Mac) to save the scene
4. Save it as `res://scenes/Main.tscn` (create the `scenes` folder if needed)

### Step 2: Attach a C# Script

1. Select the root Node2D in the Scene panel
2. Right-click it and select **"Attach Script"**
3. In the dialog:
   - Language: **C#**
   - Path: `res://scripts/Main.cs` (create the `scripts` folder if needed)
4. Click **"Create"**

### Step 3: Verify It Compiles

VS Code should open with a file like this:

```csharp
using Godot;

public partial class Main : Node2D
{
    public override void _Ready()
    {
    }

    public override void _Process(double delta)
    {
    }
}
```

Add a print statement inside `_Ready()`:

```csharp
public override void _Ready()
{
    GD.Print("Hello from C#!");
}
```

### Step 4: Build and Run

1. Go back to Godot
2. Set this scene as the main scene:
   - **Project > Project Settings > Application > Run > Main Scene**
   - Select `res://scenes/Main.tscn`
3. Click the **Play** button (or press `F5`)
4. Check the **Output** panel at the bottom of the Godot editor
5. You should see: `Hello from C#!`

If you see that message, congratulations -- C# scripting is fully working.

---

## 12.6 macOS Troubleshooting

### "Godot can't be opened because it is from an unidentified developer"

Go to **System Settings > Privacy & Security** and click **"Allow Anyway"** next to
the Godot entry. Then try opening Godot again.

### "dotnet not found" Error in Godot

This means Godot cannot find the .NET SDK. Make sure you have set `DOTNET_ROOT` in
your shell profile (see Section 12.1).

You can also set it in Godot directly:
1. Go to **Editor > Editor Settings**
2. Search for "dotnet"
3. Set the **Dotnet CLI Path** to your dotnet binary location

### Build Errors When Attaching a C# Script

- Make sure you downloaded the **.NET** version of Godot (not the standard version)
- Make sure the .NET SDK is installed: run `dotnet --version` in Terminal
- Try clicking **Build > Rebuild Project** in Godot's top menu

### VS Code Shows Red Squiggles Under Godot Types

- Make sure the C# Dev Kit extension is installed
- Open the `.sln` file in VS Code (not just the `.cs` file)
- Wait for the solution to load (you will see a status in the bottom bar)

---

## 12.7 Godot 4.6 Notable Features for 2D

Here are features in Godot 4.6 that are particularly relevant for 2D C# development:

| Feature | Description |
|---------|-------------|
| **TileMapLayer** | Replaces old TileMap node (reworked in 4.4+). Each layer is its own node. |
| **Rotatable scene tiles** | Rotate tiles in 90-degree increments on tilemaps |
| **C# localization** | `Tr()` and `TrN()` calls are auto-collected for translation |
| **Unified dock system** | Bottom panels are now draggable docks for better layout customization |
| **New default theme** | Fresh editor visual appearance |

---

## 12.8 Known Limitations (Godot 4.6 + C#)

| Limitation | Details |
|------------|---------|
| **No web export** | C# web export is NOT supported. GDScript only for web builds. |
| **Desktop export** | Windows, macOS, and Linux exports work fully with C# |
| **Mobile export** | Android and iOS exports work with C# |
| **Hot reload** | C# hot reload works but can be unreliable with structural changes. Restart may be needed. |

---

## Summary

After completing this lesson, you should have:

1. .NET SDK installed and accessible from Terminal
2. Godot 4.6 .NET edition installed
3. VS Code configured with C# Dev Kit extension
4. Godot configured to use VS Code as external editor
5. A test project that successfully prints "Hello from C#!" to the output

You are now ready to learn about the Godot editor interface and core concepts in
Lesson 13.
