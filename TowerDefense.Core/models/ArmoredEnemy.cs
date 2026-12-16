namespace TowerDefense.Core.models;

// Ennemi blindé : lent, beaucoup de points de vie, et son armure absorbe une partie des dégâts reçus.

public class ArmoredEnemy : Enemy
{
    // Armure absorbe la moitié des dégâts.
    public const double ArmorRatio = 0.5;

    public ArmoredEnemy(IReadOnlyList<Position> path, EnemyStats stats)
        : base(path, stats.MaxHealth, stats.Speed, stats.Reward, stats.BaseDamage)
    {
    }

    public override string Type => "armored";

    protected override double ReduceDamage(double amount) => amount * (1 - ArmorRatio);
}