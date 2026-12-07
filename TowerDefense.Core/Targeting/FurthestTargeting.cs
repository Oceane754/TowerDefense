using TowerDefense.Core.Interfaces;

namespace TowerDefense.Core.Targeting;

public class FurthestTargeting : ITargetingStrategy
{
    public string Name => "Plus avancé";

    public IEnemy? SelectTarget(ITower tower, IEnumerable<IEnemy> enemies)
        => enemies
            .OrderByDescending(e => e.DistanceTraveled)   // du plus grand parcours au plus petit
            .FirstOrDefault();  //prend le premier de la liste triée (le plus avancé), ou null si la liste est vide
}