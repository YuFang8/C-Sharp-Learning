/// <summary>
/// State pattern interface for enemy behaviors.
/// Each state handles Enter/Update/Exit lifecycle.
/// </summary>
public interface IEnemyState
{
    void Enter(BaseEnemy enemy);
    void Update(BaseEnemy enemy, double delta);
    void Exit(BaseEnemy enemy);
    string StateName { get; }
}
