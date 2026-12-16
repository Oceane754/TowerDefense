namespace TowerDefense.Core.models;

// Ennemi volant : il ignore les virages du chemin et vole en ligne droitedu spawn jusqu'à la base.
public class FlyingEnemy : Enemy
{
    public FlyingEnemy(IReadOnlyList<Position> path, EnemyStats stats)
        : base(new[] { path[0], path[^1] }, stats.MaxHealth, stats.Speed, stats.Reward, stats.BaseDamage)
    {
    }

    public override string Type => "flying";

    public override bool IsFlying => true;
}