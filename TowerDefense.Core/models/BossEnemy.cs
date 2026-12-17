namespace TowerDefense.Core.models;

/// Boss : beaucoup de PV, lent, gros dégâts à la base.
/// Sous 50 % de PV, il entre en rage et va deux fois plus vite.
public class BossEnemy : Enemy
{
    public BossEnemy(IReadOnlyList<Position> path, EnemyStats stats)
        : base(path, stats.MaxHealth, stats.Speed, stats.Reward, stats.BaseDamage)
    {
    }

    public override string Type => "boss";

    public bool IsEnraged => IsAlive && Health <= MaxHealth / 2;

    protected override double SpeedBonus => IsEnraged ? 2.0 : 1.0;
}