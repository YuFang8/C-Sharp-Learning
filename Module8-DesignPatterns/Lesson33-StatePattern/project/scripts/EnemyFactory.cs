using Godot;

public enum EnemyType
{
    Chaser,
    Strafer,
    Turret
}

/// <summary>
/// Factory pattern: centralizes enemy creation and configuration.
/// Callers request an enemy by type; the factory handles all setup details.
/// </summary>
public class EnemyFactory
{
    public PackedScene ChaserScene { get; set; }
    public PackedScene StraferScene { get; set; }
    public PackedScene TurretScene { get; set; }

    /// <summary>
    /// Creates a fully configured enemy of the specified type.
    /// </summary>
    public BaseEnemy CreateEnemy(EnemyType type)
    {
        PackedScene scene = type switch
        {
            EnemyType.Chaser => ChaserScene,
            EnemyType.Strafer => StraferScene,
            EnemyType.Turret => TurretScene,
            _ => ChaserScene
        };

        if (scene == null)
        {
            GD.PrintErr($"No scene assigned for enemy type: {type}");
            return null;
        }

        BaseEnemy enemy = scene.Instantiate<BaseEnemy>();
        ConfigureEnemy(enemy, type);
        return enemy;
    }

    /// <summary>
    /// Returns a random enemy type with weighted probabilities.
    /// Chasers: 50%, Strafers: 30%, Turrets: 20%.
    /// </summary>
    public EnemyType GetRandomType()
    {
        float roll = (float)GD.RandRange(0, 1);

        if (roll < 0.5f)
            return EnemyType.Chaser;
        else if (roll < 0.8f)
            return EnemyType.Strafer;
        else
            return EnemyType.Turret;
    }

    private void ConfigureEnemy(BaseEnemy enemy, EnemyType type)
    {
        switch (type)
        {
            case EnemyType.Chaser:
                enemy.MoveSpeed = 100.0f;
                enemy.Health = 30;
                enemy.ScoreValue = 100;
                enemy.AttackDamage = 10;
                break;

            case EnemyType.Strafer:
                enemy.MoveSpeed = 120.0f;
                enemy.Health = 20;
                enemy.ScoreValue = 150;
                enemy.AttackDamage = 8;
                break;

            case EnemyType.Turret:
                enemy.MoveSpeed = 0.0f;
                enemy.Health = 50;
                enemy.ScoreValue = 200;
                enemy.AttackDamage = 15;
                break;
        }
    }
}
