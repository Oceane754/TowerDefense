namespace TowerDefense.Core.models;

// Ennemi rapide : très vite, mais peu de points de vie.
public class FastEnemy : Enemy
{
    public FastEnemy(IReadOnlyList<Position> path)
        : base(path, maxHealth: 40, speed: 3.0, reward: 5, baseDamage: 1)
    {
    }

    public override string Type => "fast";
}