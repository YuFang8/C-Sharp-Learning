using Godot;
using System;

/// <summary>
/// Base class for all enemy types. Uses the State pattern for behavior.
/// Derived classes override PerformAttack for specialized behavior.
/// </summary>
public partial class BaseEnemy : CharacterBody2D
{
    [Export] public float MoveSpeed = 80.0f;
    [Export] public int Health = 30;
    [Export] public int ScoreValue = 100;
    [Export] public int AttackDamage = 10;

    // Observer pattern: event fired on death
    public event Action<BaseEnemy> Died;

    // State pattern
    private IEnemyState _currentState;
    private Node2D _player;

    public override void _Ready()
    {
        _player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
    }

    public override void _PhysicsProcess(double delta)
    {
        _currentState?.Update(this, delta);
    }

    // --- State Management ---

    public void ChangeState(IEnemyState newState)
    {
        _currentState?.Exit(this);
        _currentState = newState;
        _currentState.Enter(this);
    }

    public string GetCurrentStateName()
    {
        return _currentState?.StateName ?? "None";
    }

    // --- Player Reference ---

    public Node2D GetPlayerTarget()
    {
        if (_player == null || !IsInstanceValid(_player))
        {
            _player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        }
        return _player;
    }

    // --- Combat ---

    public void TakeDamage(int damage)
    {
        Health -= damage;

        // Flash white on hit
        var sprite = GetNodeOrNull<ColorRect>("Sprite");
        if (sprite != null)
        {
            Color original = sprite.Color;
            sprite.Color = new Color(1, 1, 1, 1);
            GetTree().CreateTimer(0.1).Timeout += () =>
            {
                if (IsInstanceValid(this) && IsInstanceValid(sprite))
                    sprite.Color = original;
            };
        }

        if (Health <= 0)
        {
            OnDeath();
        }
    }

    public virtual void PerformAttack(Node2D target)
    {
        if (target.HasMethod("TakeDamage"))
        {
            target.Call("TakeDamage", AttackDamage);
        }
    }

    private void OnDeath()
    {
        GameManager.Instance.AddScore(ScoreValue);
        AudioManager.Instance.PlaySound("EnemyDeath");
        Died?.Invoke(this);
    }

    // --- Visual Helpers ---

    public void SetSpriteAlpha(float alpha)
    {
        var sprite = GetNodeOrNull<ColorRect>("Sprite");
        if (sprite != null)
        {
            Color c = sprite.Color;
            sprite.Color = new Color(c.R, c.G, c.B, alpha);
        }
    }
}
