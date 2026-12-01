using TowerDefense.Core.Interfaces;

namespace TowerDefense.Core.Targeting;

public class ClosestTargeting : ITargetingStrategy
{
    public string Name => "Plus proche";

    public IEnemy? SelectTarget(ITower tower, IEnumerable<IEnemy> enemies)
        => enemies
            .OrderBy(e => e.Position.DistanceTo(tower.Position))   //la valeur de tri : la distance entre l'ennemi et la tour. Les petites distances passent en premier
            .FirstOrDefault();  //prend le premier de la liste triée (le plus proche), ou null si la liste est vide
}
