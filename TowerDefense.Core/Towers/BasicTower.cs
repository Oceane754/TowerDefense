using TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;

namespace TowerDefense.Core.Towers;

public class BasicTower : TowerBase
{
    // ": base(...)" envoie les stats de CETTE tour au constructeur de TowerBase
    public BasicTower(Position position, GameState state)
        : base(position, state, cost: 35, range: 3.0, damage: 20, fireRate: 1.0)
    {
    }

    public override string Type => "BasicTower";

    // Tir simple : un seul ennemi prend les dégâts
    protected override void Fire(IEnemy target) => target.TakeDamage(Damage);
}
