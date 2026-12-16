namespace TowerDefense.Core.models;

// Ennemi rapide : très vite, mais peu de points de vie.
public class FastEnemy : Enemy
{
   public FastEnemy(IReadOnlyList<Position> path, EnemyStats stats)
        : base(path, stats.MaxHealth, stats.Speed, stats.Reward, stats.BaseDamage)
    {
    }

    public override string Type => "fast";
}