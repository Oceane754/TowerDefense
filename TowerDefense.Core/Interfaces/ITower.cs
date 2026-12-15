namespace TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;
using System;

public interface ITower : IGameObject
{
    string Type { get; }

    Position Position { get; }

    double Range { get; }
    double Damage { get; }
    double FireRate { get; }

    int Level { get; }
    bool CanUpgrade { get; }

    int Cost { get; }
    int UpgradeCost { get; }
    int SellValue { get; }

    ITargetingStrategy TargetingStrategy { get; set; }
    IEnemy? CurrentTarget { get; }

    void Upgrade();
    event Action<ITower, IEnemy>? Fired;

}