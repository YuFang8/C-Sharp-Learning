using Godot;

/// <summary>
/// Utility class for spawning various particle effects.
/// Uses CpuParticles2D (no GPU compute required).
/// Call static methods to create one-shot particle effects.
/// </summary>
public static class ParticleSpawner
{
    /// <summary>
    /// Spawn a hit impact effect (small burst of particles).
    /// </summary>
    public static void SpawnHitEffect(Node parent, Vector2 position, Color color)
    {
        var particles = new CpuParticles2D();
        particles.Position = position;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Explosiveness = 1.0f;
        particles.Amount = 12;
        particles.Lifetime = 0.3f;
        particles.Direction = new Vector2(0, -1);
        particles.Spread = 180.0f;
        particles.InitialVelocityMin = 80.0f;
        particles.InitialVelocityMax = 150.0f;
        particles.Gravity = new Vector2(0, 200);
        particles.ScaleAmountMin = 2.0f;
        particles.ScaleAmountMax = 4.0f;
        particles.Color = color;

        parent.AddChild(particles);

        // Auto-cleanup
        AutoCleanup(particles, 1.0f);
    }

    /// <summary>
    /// Spawn a muzzle flash effect (brief bright burst at the muzzle).
    /// </summary>
    public static void SpawnMuzzleFlash(Node parent, Vector2 position)
    {
        var particles = new CpuParticles2D();
        particles.Position = position;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Explosiveness = 1.0f;
        particles.Amount = 6;
        particles.Lifetime = 0.1f;
        particles.Direction = new Vector2(1, 0);
        particles.Spread = 30.0f;
        particles.InitialVelocityMin = 100.0f;
        particles.InitialVelocityMax = 200.0f;
        particles.Gravity = Vector2.Zero;
        particles.ScaleAmountMin = 1.5f;
        particles.ScaleAmountMax = 3.0f;
        particles.Color = new Color(1.0f, 0.9f, 0.3f, 1.0f); // Bright yellow

        parent.AddChild(particles);
        AutoCleanup(particles, 0.5f);
    }

    /// <summary>
    /// Spawn an explosion effect (larger burst with more particles).
    /// Used for enemy death.
    /// </summary>
    public static void SpawnExplosion(Node parent, Vector2 position, Color color)
    {
        var particles = new CpuParticles2D();
        particles.Position = position;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Explosiveness = 0.9f;
        particles.Amount = 24;
        particles.Lifetime = 0.5f;
        particles.Direction = new Vector2(0, -1);
        particles.Spread = 180.0f;
        particles.InitialVelocityMin = 100.0f;
        particles.InitialVelocityMax = 250.0f;
        particles.Gravity = new Vector2(0, 300);
        particles.ScaleAmountMin = 3.0f;
        particles.ScaleAmountMax = 6.0f;
        particles.Color = color;

        parent.AddChild(particles);
        AutoCleanup(particles, 1.5f);
    }

    /// <summary>
    /// Spawn landing dust particles (puff of dust under feet).
    /// </summary>
    public static void SpawnLandingDust(Node parent, Vector2 position)
    {
        var particles = new CpuParticles2D();
        particles.Position = position;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Explosiveness = 0.8f;
        particles.Amount = 8;
        particles.Lifetime = 0.4f;
        particles.Direction = new Vector2(0, 0);
        particles.Spread = 180.0f;
        particles.InitialVelocityMin = 20.0f;
        particles.InitialVelocityMax = 50.0f;
        particles.Gravity = new Vector2(0, 50);
        particles.ScaleAmountMin = 2.0f;
        particles.ScaleAmountMax = 4.0f;
        particles.Color = new Color(0.7f, 0.7f, 0.6f, 0.5f); // Translucent gray

        parent.AddChild(particles);
        AutoCleanup(particles, 1.0f);
    }

    /// <summary>
    /// Automatically removes a particle node after a delay.
    /// </summary>
    private static void AutoCleanup(CpuParticles2D particles, float delay)
    {
        var timer = new Timer();
        timer.WaitTime = delay;
        timer.OneShot = true;
        timer.ProcessMode = Node.ProcessModeEnum.Always;
        timer.Timeout += () =>
        {
            if (GodotObject.IsInstanceValid(particles))
                particles.QueueFree();
        };
        particles.AddChild(timer);
        timer.Start();
    }
}
