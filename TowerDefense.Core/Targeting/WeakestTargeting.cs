using TowerDefense.Core.Interfaces;

namespace TowerDefense.Core.Targeting;

public class WeakestTargeting : ITargetingStrategy
{
    public string Name => "Plus faible";

    public IEnemy? SelectTarget(ITower tower, IEnumerable<IEnemy> enemies)
        => enemies
            .OrderBy(e => e.Health)   //la valeur de tri : la santé de l'ennemi. Les petites valeurs passent en premier
            .FirstOrDefault();  //prend le premier de la liste triée (le plus faible), ou null si la liste est vide
}

