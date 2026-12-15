namespace TowerDefense.Core.models;

// Ennemi volant : il ignore les virages du chemin et vole en ligne droitedu spawn jusqu'à la base.
public class FlyingEnemy : Enemy
{
    public FlyingEnemy(IReadOnlyList<Position> path)
        : base(new[] { path[0], path[^1] }, maxHealth: 60, speed: 2.0, reward: 10, baseDamage: 2)
    {
    }

    public override string Type => "flying";

    public override bool IsFlying => true;
}