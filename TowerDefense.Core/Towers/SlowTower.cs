using TowerDefense.Core.Effects;      // pour SlowEffect
using TowerDefense.Core.Interfaces;   // pour IEnemy
using TowerDefense.Core.models;       // pour Position et GameState

namespace TowerDefense.Core.Towers;

public class SlowTower : TowerBase
{
    // Dégâts très faibles : son rôle est de ralentir, pas de tuer
    public SlowTower(Position position, GameState state)
        : base(position, state, cost: 75, range: 3.0, damage: 2, fireRate: 1.0)
    {
    }

    public override string Type => "SlowTower";

    protected override void Fire(IEnemy target)
    {
        target.TakeDamage(Damage);                                        // petits dégâts
        target.ApplyEffect(new SlowEffect(factor: 0.5, duration: 2.0));   // vitesse x0,5 pendant 2 secondes
    }
}