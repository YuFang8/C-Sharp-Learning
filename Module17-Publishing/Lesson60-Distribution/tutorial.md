# Lesson 60: Distribution

## Learning Objectives
- Publish a game to itch.io with a complete, professional game page
- Understand the Steam publishing process and Steamworks setup
- Create effective game pages with screenshots, descriptions, and trailers
- Use butler (itch.io CLI) for automated build uploads
- Integrate Steamworks SDK features (achievements, cloud saves) at a high level
- Apply marketing best practices for indie game distribution

## Content

### Publishing to itch.io

[itch.io](https://itch.io) is the most accessible platform for indie game distribution. It is free to publish, supports pay-what-you-want pricing, and has a large indie community.

#### Step-by-Step itch.io Publishing

##### 1. Create an Account

Go to [itch.io](https://itch.io) and register. Choose a username carefully -- it becomes your URL (`yourusername.itch.io`).

##### 2. Create a New Project

1. Click your profile icon and select **Dashboard**.
2. Click **Create new project**.
3. Fill in the details:

| Field | Recommendation |
|-------|---------------|
| **Title** | Your game's name |
| **Project URL** | Auto-generated from title, customize if needed |
| **Kind of project** | Game |
| **Classification** | Game |
| **Release status** | Released (or In Development for early access) |
| **Pricing** | Free, Paid, or "No payments" |
| **Uploads** | Upload your exported builds (see below) |
| **Description** | Write a compelling description (see Game Page Best Practices) |
| **Genre** | Select the most fitting genre |
| **Tags** | Add relevant tags (e.g., "2D", "Roguelike", "Godot") |

##### 3. Upload Your Builds

1. Export your game for each target platform.
2. **Zip each build** (one zip per platform).
3. Upload each zip file.
4. **Mark each upload with the correct platform** (Windows, macOS, Linux). This is critical -- itch.io uses these labels to show the correct download to each user.

##### 4. Create a Game Page

- Add **cover image**: 630x500 pixels recommended.
- Add **screenshots**: At least 3-5 screenshots showing gameplay.
- Write a **description** that explains what your game is and how to play it.
- Add a **trailer** if you have one (YouTube or Vimeo link).

##### 5. Publish

Click **Save** and then **Publish**. Your game is now live.

#### Using butler (itch.io CLI)

For automating uploads, use [butler](https://itch.io/docs/butler/), itch.io's command-line tool:

```bash
# Install butler
# Download from: https://itch.io/docs/butler/

# Login
butler login

# Push a build
butler push MyGame-Windows.zip yourusername/mygame:windows
butler push MyGame-macOS.zip yourusername/mygame:mac
butler push MyGame-Linux.zip yourusername/mygame:linux
```

Butler supports incremental uploads -- only changed files are uploaded after the first push. This makes updating your game fast.

---

### Steam Publishing Overview

Steam is the largest PC game marketplace. Publishing on Steam is more involved than itch.io.

#### Steamworks Setup

1. **Pay the $100 app fee** per game at [partner.steamgames.com](https://partner.steamgames.com).
2. **Set up your Steamworks account** with tax and banking information.
3. **Create your app** in the Steamworks dashboard.
4. **Configure store page**: Add description, screenshots, system requirements, tags.
5. **Upload builds** using SteamPipe (Steamworks' content delivery system).
6. **Submit for review**: Steam reviews your store page before it goes live.

#### Steamworks SDK Integration (Optional)

If you want Steam achievements, cloud saves, or other Steam features:

1. Download the Steamworks SDK.
2. Use a C# wrapper like [GodotSteam](https://godotsteam.com/) or [Steamworks.NET](https://steamworks.github.io/).
3. Initialize Steam in your game's entry point.

```csharp
// Example with GodotSteam (simplified)
public override void _Ready()
{
    var initResult = Steam.SteamInit();
    if (initResult.Status != SteamInitStatus.Ok)
    {
        GD.PrintErr("Steam failed to initialize.");
    }
}
```

**Note:** Steamworks integration is optional. You can publish a game on Steam without integrating the SDK. The SDK adds achievements, overlay, cloud saves, and other features.

#### Steam Store Page Tips

- **Capsule images**: Steam requires specific image sizes (header capsule: 460x215, main capsule: 616x353).
- **Description**: First paragraph is critical -- Steam shows it in search results.
- **Tags**: Choose tags that match your game. Tags drive discovery on Steam.
- **System requirements**: Be honest. Test on minimum spec hardware if possible.
- **Release date**: You can set a "Coming Soon" page before your game is ready.

---

### Game Page Best Practices

Whether on itch.io, Steam, or your own website, your game's presentation matters.

#### Screenshots

- Capture screenshots during actual gameplay (not the editor).
- Show variety: different levels, enemies, UI elements, key moments.
- Resolution: Match your game's resolution or higher.
- In Godot: **Editor > Editor Settings > Interface > Screen Capture** lets you take screenshots, or use your OS's screenshot tool while the game runs.
- Do NOT include the Godot editor in screenshots.

#### Game Description

A good description answers:
1. **What is the game?** (Genre, theme, premise)
2. **What do you do?** (Core gameplay loop)
3. **What makes it special?** (Unique features, selling points)

Example:
> **Dungeon Descent** is a turn-based 2D roguelike where you explore procedurally generated dungeons, battle monsters, and collect loot. Each run is unique -- permadeath means every decision matters. Descend through 20 floors, defeat four boss types, and uncover the mystery of the dungeon.

#### Trailer Tips

- Keep it under 90 seconds.
- Show gameplay immediately -- do not start with a long logo animation.
- Use game audio, not licensed music (licensing issues).
- Record at a consistent frame rate (60 fps preferred).
- Tools: OBS Studio (free) for recording, DaVinci Resolve (free) for editing.

---

### Post-Launch Support

#### Gathering Feedback

- Monitor itch.io comments and Steam discussion forums.
- Create a Discord server or community space for your game.
- Pay attention to bug reports and common complaints.
- Be responsive but set boundaries on your time.

#### Updating Your Game

- Use butler (itch.io) or SteamPipe (Steam) to push updates.
- Maintain a public changelog so players know what changed.
- Announce updates on your game page and social media.
- Test updates before pushing them live.

#### Other Distribution Platforms

Beyond itch.io and Steam, consider:
- **Epic Games Store**: Requires applying for a developer account.
- **GOG**: Focuses on DRM-free games; curated submissions.
- **Humble Store**: Another option for indie games.
- **Your own website**: Direct downloads with payment via Stripe or PayPal.

---

### Project -- Polished Export-Ready Game

The project for this module is a simple but polished game called **Sky Dodge** -- a 2D game where the player moves left and right to dodge falling obstacles. It demonstrates all the polish elements needed for a publishable game.

#### Game Design

- **Title screen** with Play and Quit buttons, game title, and version number.
- **Gameplay**: A player moves left/right at the bottom of the screen. Colored rectangles fall from the top. Dodge them to survive. Score increases over time.
- **Difficulty scaling**: Obstacles fall faster and spawn more frequently as time passes.
- **Game Over screen**: Shows final score, high score, and Retry/Quit buttons.
- **Scene transitions**: Smooth fading between scenes.

See the `project/` folder for the complete implementation.

## Summary
- itch.io is the easiest platform for indie game distribution, with free publishing and pay-what-you-want pricing.
- Steam requires a $100 fee per game and has a more involved setup process through Steamworks.
- Effective game pages include compelling screenshots, a clear description, and an engaging trailer.
- butler (itch.io CLI) enables automated, incremental build uploads.
- Steamworks SDK integration (via GodotSteam or Steamworks.NET) is optional and adds achievements, cloud saves, and overlay.
- Post-launch support includes gathering feedback, pushing updates, and maintaining a changelog.
- First impressions matter -- a well-presented game page can make the difference between someone trying your game or scrolling past it.

## Next Steps
This concludes the Publishing module. In the next module, you will dive into multiplayer game development, starting with networking concepts and Godot's multiplayer architecture.
