using TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;

namespace TowerDefense.Core.Towers;

public class SplashTower : TowerBase
{
    private const double SplashRadius = 1.5; // Rayon de l'effet de zone

    // Plus chère, plus lente, dégâts plus faibles : mais touche plusieurs ennemis
    public SplashTower(Position position, GameState state)
        : base(position, state, cost: 100, range: 2.5, damage: 15, fireRate: 1.0)
    {
    }

    public override string Type => "SplashTower";

    protected override void Fire(IEnemy target)
    {
        // On cherche tous les ennemis vivants proches de la CIBLE (pas de la tour).
        // ToList() fait une copie de la liste avant de blesser, par sécurité.
        var nearTarget = State.Enemies
            .Where(e => e.IsAlive && e.Position.DistanceTo(target.Position) <= SplashRadius)
            .ToList();

        // La cible est elle-même dans la liste (distance 0), donc elle est blessée aussi
        foreach (var enemy in nearTarget)
            enemy.TakeDamage(Damage);
    }

}