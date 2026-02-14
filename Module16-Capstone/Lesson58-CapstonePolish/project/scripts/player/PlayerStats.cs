using Godot;

public class PlayerStats
{
    public int MaxHP { get; set; } = 100;
    public int CurrentHP { get; set; } = 100;
    public int Attack { get; set; } = 10;
    public int Defense { get; set; } = 5;
    public float Speed { get; set; } = 150.0f;
    public int Gold { get; set; } = 0;
    public int Keys { get; set; } = 0;

    public bool IsAlive => CurrentHP > 0;

    public void TakeDamage(int rawDamage)
    {
        int actualDamage = Mathf.Max(1, rawDamage - Defense);
        CurrentHP = Mathf.Max(0, CurrentHP - actualDamage);
    }

    public void Heal(int amount)
    {
        CurrentHP = Mathf.Min(MaxHP, CurrentHP + amount);
    }

    public void Reset()
    {
        CurrentHP = MaxHP;
        Attack = 10;
        Defense = 5;
        Speed = 150.0f;
        Gold = 0;
        Keys = 0;
    }
}
