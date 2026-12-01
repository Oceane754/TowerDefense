namespace TowerDefense.Core.Interfaces;

public interface ITargetingStrategy
{
    string Name { get; }
    IEnemy? SelectTarget(ITower tower, IEnumerable<IEnemy> enemies);
}

