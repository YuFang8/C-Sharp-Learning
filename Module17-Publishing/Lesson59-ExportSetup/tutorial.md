# Lesson 59: Export Setup

## Learning Objectives
- Install export templates in Godot 4.6 and understand version matching requirements
- Create and configure export presets for macOS, Windows, and Linux
- Understand why C# does NOT support web export in Godot 4.6
- Set up app icons and splash screens for a polished game
- Configure code signing and notarization for macOS
- Troubleshoot common export issues with C# projects

## Content

### Export Templates

Before you can export your game, you need to install **export templates**. These are pre-compiled Godot binaries for each target platform that your game's data gets bundled with.

#### Installing Export Templates

1. Open Godot 4.6.
2. Go to **Editor > Manage Export Templates**.
3. Click **Download and Install**. This downloads templates for your exact Godot version.
4. Wait for the download to complete. Templates are typically 500-800 MB.
5. Once installed, you will see "Installed" next to your version number.

**Important:** Export templates must match your exact Godot version. If you are using Godot 4.6.0, you need the 4.6.0 templates. Using 4.6.1 templates with a 4.6.0 editor will fail.

#### C# Specifics

When exporting a C# project, Godot bundles the .NET runtime with your game. This means:

- Exported games are larger than GDScript equivalents (typically 30-80 MB more).
- The .NET 8.0 runtime must be included in the export.
- You do not need to install .NET on the target machine -- it is self-contained.

---

### Export Presets

Export presets define how your game is packaged for a specific platform.

#### Creating an Export Preset

1. Go to **Project > Export** (or press the export button in the toolbar).
2. Click **Add...** and choose a platform (Windows Desktop, macOS, Linux).
3. Configure the preset settings.

#### Common Preset Settings

Each preset has these sections:

**Resources:**
- Which files to include or exclude from the export.
- By default, all resources in the project are included.
- You can exclude folders (like `test/` or `docs/`) using filters.

**Features:**
- Platform-specific features and capabilities.

**Options:**
- Architecture (x86_64, ARM64, etc.).
- Debug or Release mode.
- Custom build flags.

---

### Exporting for macOS

#### App Bundle Structure

macOS applications are "app bundles" -- a directory with the `.app` extension that contains the executable, resources, and metadata.

```
MyGame.app/
  Contents/
    MacOS/
      MyGame          (the executable)
    Resources/
      MyGame.icns     (app icon)
    Info.plist        (metadata)
    Frameworks/       (.NET runtime)
```

#### macOS Export Configuration

1. In the Export dialog, add a **macOS** preset.
2. Configure:
   - **Application > Product Name**: Your game's display name.
   - **Application > Bundle Identifier**: Reverse-domain format (e.g., `com.yourstudio.mygame`).
   - **Application > Short Version**: Version string (e.g., `1.0.0`).
   - **Application > Icon**: Path to a `.icns` file (or `.png` that Godot converts).
   - **Architectures**: Select `x86_64 + arm64` for universal binary (runs natively on both Intel and Apple Silicon Macs).
3. Click **Export Project** and choose a save location.
4. Choose either `.zip` (most common for distribution) or `.dmg` (disk image).

#### Code Signing

For macOS, unsigned apps trigger Gatekeeper warnings ("this app is from an unidentified developer"). To sign your app:

1. **Apple Developer Account**: You need an Apple Developer account ($99/year).
2. **Developer ID Certificate**: Create a "Developer ID Application" certificate in your Apple Developer portal.
3. **Notarization**: After signing, you should notarize the app with Apple. This tells macOS the app has been checked for malware.

In the Godot export dialog:
- **Codesign > Enable**: Check this to enable code signing.
- **Codesign > Identity**: Your signing identity (certificate name).
- **Notarization > Enable**: Check this to notarize during export.
- **Notarization > Apple ID**: Your Apple ID email.
- **Notarization > Password**: An app-specific password from appleid.apple.com.

**If you are just prototyping or distributing to friends,** you can skip code signing. Users can bypass Gatekeeper by right-clicking the app and selecting "Open."

#### Creating a DMG

A `.dmg` (Disk Image) is the standard macOS distribution format:

1. Export your game as a `.app` bundle.
2. Open **Disk Utility** on your Mac.
3. Go to **File > New Image > Image from Folder**.
4. Select the folder containing your `.app`.
5. Choose a name and save location.
6. The resulting `.dmg` can be uploaded to itch.io or your website.

Alternatively, Godot can export directly as a `.dmg` if you select that format in the export dialog.

---

### Exporting for Windows

#### Windows Export Configuration

1. Add a **Windows Desktop** preset in the Export dialog.
2. Configure:
   - **Application > Product Name**: Your game name.
   - **Application > File Version**: Version string.
   - **Application > Icon**: Path to a `.ico` file.
   - **Binary Format > Embed PCK**: Keep this enabled (bundles resources into the exe).
   - **Binary Format > Architecture**: `x86_64` for 64-bit Windows.
3. Click **Export Project** and save as `.exe`.

#### Cross-Compiling from macOS

You can export Windows builds from macOS. Godot handles cross-compilation for the game data. However, for the .NET runtime, you need the Windows export templates (which are downloaded with the standard template set).

#### Windows-Specific Notes

- **.ico file requirement:** Windows icons must be `.ico` format. You can convert a `.png` to `.ico` using online tools or ImageMagick:
  ```bash
  magick convert icon.png -define icon:auto-resize=256,128,64,48,32,16 icon.ico
  ```
- **Antivirus false positives:** Some antivirus software flags unsigned executables. Code signing with a Windows certificate (from a Certificate Authority) prevents this.
- **Visual C++ Redistributable:** Not needed -- the .NET runtime is self-contained.

---

### Exporting for Linux

#### Linux Export Configuration

1. Add a **Linux** preset in the Export dialog.
2. Configure:
   - **Binary Format > Architecture**: `x86_64` for most Linux distributions.
   - **Binary Format > Embed PCK**: Enable this.
3. Click **Export Project** and save.

#### Linux Distribution Notes

- Export produces a binary and a `.pck` file (if PCK is not embedded).
- Linux users may need to set the executable permission: `chmod +x MyGame.x86_64`.
- Consider distributing as a `.tar.gz` archive or an AppImage.
- Test on at least one Linux distribution if possible. Ubuntu is the most common target.

---

### Web Export -- NOT Supported for C#

**This is important:** As of Godot 4.6, **C# projects cannot be exported to the web (HTML5/WebAssembly)**. This is a known limitation.

The reason is that the .NET runtime does not fully support WebAssembly in the way Godot needs it. GDScript projects can export to web, but C# projects cannot.

If you need web export:
- Consider writing your game in GDScript instead.
- Wait for future Godot versions that may add C# web support.
- Some developers maintain a GDScript version of their game specifically for web builds.

This is one of the trade-offs of choosing C# over GDScript in Godot.

---

### App Icon Setup

#### Creating an Icon

Your game needs icons in multiple formats:
- **.png**: For Godot's project settings and Linux.
- **.ico**: For Windows executables.
- **.icns**: For macOS app bundles.

**Minimum sizes:**
- Windows: 256x256 (with 16, 32, 48, 64, 128, 256 variants embedded in the .ico).
- macOS: 1024x1024 (Godot converts a .png to .icns automatically).
- Linux: 256x256 png.

#### Setting the Icon in Godot

1. Go to **Project > Project Settings > Application > Config**.
2. Set **Icon** to your `.png` file (e.g., `res://icon.png`).
3. For Windows, set the `.ico` file in the Windows export preset under **Application > Icon**.
4. For macOS, set the `.icns` file (or `.png`) in the macOS export preset under **Application > Icon**.

#### Creating a Simple Icon (for prototyping)

If you do not have an artist, you can create a simple icon:

1. Open any image editor (GIMP, Photoshop, or even MS Paint).
2. Create a 256x256 canvas.
3. Draw a simple representation of your game (a sword, a character, a shape).
4. Export as `.png`.
5. Convert to `.ico` for Windows.

---

### Splash Screen

Godot has a built-in boot splash screen that appears when the game starts.

#### Configuring the Splash Screen

1. Go to **Project > Project Settings > Application > Boot Splash**.
2. Set **Image**: Your splash image (recommended: 1920x1080 or your game's resolution).
3. **Background Color**: The color shown behind the image.
4. **Fullsize**: If enabled, the image stretches to fill the window.
5. **Use Filter**: Enable for smooth scaling.
6. **Show Image**: If unchecked, only the background color shows.

#### Custom Splash with a Scene

For a more polished splash (animated logo, fade-in/out), create a dedicated splash scene:

```csharp
public partial class SplashScreen : Control
{
    private float _timer = 0;
    private float _displayTime = 2.5f;
    private float _fadeTime = 0.5f;
    private ColorRect _overlay;

    public override void _Ready()
    {
        _overlay = GetNode<ColorRect>("FadeOverlay");
        _overlay.Color = new Color(0, 0, 0, 1); // Start black
    }

    public override void _Process(double delta)
    {
        _timer += (float)delta;

        if (_timer < _fadeTime)
        {
            // Fade in
            float alpha = 1.0f - (_timer / _fadeTime);
            _overlay.Color = new Color(0, 0, 0, alpha);
        }
        else if (_timer > _displayTime - _fadeTime)
        {
            // Fade out
            float fadeProgress = (_timer - (_displayTime - _fadeTime)) / _fadeTime;
            _overlay.Color = new Color(0, 0, 0, Mathf.Min(fadeProgress, 1.0f));
        }

        if (_timer >= _displayTime)
        {
            GetTree().ChangeSceneToFile("res://scenes/TitleScreen.tscn");
        }
    }
}
```

---

### Versioning Your Game

Use **Semantic Versioning** (SemVer): `MAJOR.MINOR.PATCH`

- **MAJOR**: Breaking changes, major new features (1.0.0 to 2.0.0).
- **MINOR**: New features, backward-compatible (1.0.0 to 1.1.0).
- **PATCH**: Bug fixes (1.0.0 to 1.0.1).

#### Implementing Version Display

```csharp
public partial class VersionLabel : Label
{
    // Set this in Project Settings or a constants file
    public const string GameVersion = "1.0.0";

    public override void _Ready()
    {
        Text = "v" + GameVersion;
    }
}
```

#### Changelog

Keep a `CHANGELOG.md` or display it in-game:

```
## v1.1.0 - Feb 12, 2026
- Added new enemy type: Ghost
- Fixed crash when opening inventory with full stack
- Improved dungeon generation algorithm

## v1.0.0 - Jan 15, 2026
- Initial release
```

---

### Common Export Issues and Troubleshooting

#### Issue: "Export template not found"

**Cause:** Export templates are not installed or do not match your Godot version.
**Fix:** Go to **Editor > Manage Export Templates** and install the correct version.

#### Issue: C# build fails during export

**Cause:** Build errors in your C# code, or the .NET SDK is not installed.
**Fix:**
1. Make sure your project builds successfully in the editor first (**Build > Build Project**).
2. Verify the .NET 8.0 SDK is installed: run `dotnet --version` in a terminal.
3. Check for any C# errors in the Output panel.

#### Issue: Game runs in editor but crashes on export

**Cause:** Usually a missing resource or hardcoded editor path.
**Fix:**
1. Use `res://` paths for all resources, never absolute file paths.
2. Make sure all referenced scenes and resources are included in the export.
3. Check for `#if TOOLS` blocks that might exclude necessary code.

#### Issue: macOS app is "damaged" or cannot be opened

**Cause:** Gatekeeper blocking an unsigned app.
**Fix:** Users can right-click the app, select **Open**, and confirm. Or run:
```bash
xattr -cr /path/to/MyGame.app
```

#### Issue: Windows Defender blocks the game

**Cause:** Unsigned executable.
**Fix:** Code sign with a Windows certificate, or instruct users to allow the app through Windows Defender.

#### Issue: Exported game is extremely large

**Cause:** The .NET runtime is bundled (expected for C# projects).
**Fix:**
1. This is normal. C# exports include ~30-80 MB for the runtime.
2. Make sure you are not including unnecessary files (editor-only assets, test files).
3. Use the **Resources** tab in the export preset to exclude folders.

#### Issue: Game resolution is wrong on export

**Cause:** Display settings not configured properly.
**Fix:** Check **Project > Project Settings > Display > Window** for viewport size and stretch mode.

---

### Creating an Installer

#### Windows Installer

For a professional Windows distribution, create an installer using **Inno Setup** (free):

1. Download [Inno Setup](https://jrsoftware.org/isinfo.php).
2. Run the Inno Setup Script Wizard.
3. Point it to your exported game folder.
4. Configure install location, Start Menu shortcuts, desktop icon.
5. Compile to produce a `.exe` installer.

Example Inno Setup script:

```ini
[Setup]
AppName=My Game
AppVersion=1.0.0
DefaultDirName={autopf}\MyGame
DefaultGroupName=MyGame
OutputDir=installer_output
OutputBaseFilename=MyGame_Setup

[Files]
Source: "export\windows\*"; DestDir: "{app}"; Flags: recursesubdirs

[Icons]
Name: "{group}\My Game"; Filename: "{app}\MyGame.exe"
Name: "{autodesktop}\My Game"; Filename: "{app}\MyGame.exe"
```

#### macOS Installer

macOS games are typically distributed as `.dmg` files (covered above) or directly as `.zip` archives containing the `.app` bundle. A formal `.pkg` installer is rarely needed for games.

#### Linux Distribution

Common approaches:
- **`.tar.gz` archive**: Simple, works everywhere. Include a `README.txt` with instructions.
- **AppImage**: Self-contained executable. Use [linuxdeploy](https://github.com/linuxdeploy/linuxdeploy) to create one.
- **Flatpak/Snap**: For distribution through Linux app stores (more complex setup).

## Summary
- Export templates must match your exact Godot version and are required for any export.
- Export presets configure platform-specific settings such as icon, architecture, and bundle ID.
- macOS exports produce `.app` bundles that may need code signing and notarization.
- Windows exports produce `.exe` files that may trigger antivirus warnings if unsigned.
- Linux exports produce binaries that users must mark as executable.
- C# does NOT support web export in Godot 4.6 -- this is a known limitation.
- Versioning with SemVer keeps your releases organized.
- Icons and splash screens give your game a professional appearance.
- Common export issues usually involve template mismatches, build errors, or resource paths.
- Installers (Inno Setup for Windows, DMG for macOS) add a professional distribution layer.

## Next Steps
In the next lesson, you will learn how to publish your exported game to distribution platforms like itch.io and Steam, including game page creation, marketing basics, and post-launch support.
