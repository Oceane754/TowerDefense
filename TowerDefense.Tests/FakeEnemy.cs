using TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;

namespace TowerDefense.Tests;

public class FakeEnemy : IEnemy
{
    public FakeEnemy(Position position, double health)
    {
        Position = position;
        Health = health;
        MaxHealth = health;
    }

    public string Type => "Fake";
    public Position Position { get; private set; }
    public double Health { get; private set; }
    public double MaxHealth { get; }
    public bool IsAlive => Health > 0;
    public double Speed => 0;
    public bool IsFlying => false;
    public double DistanceTraveled => 0;
    public bool HasReachedBase => false;
    public int Reward => 10;
    public int BaseDamage => 1;

    public void TakeDamage(double amount) => Health -= amount;
    public void ApplyEffect(IStatusEffect effect){ }
    public void Update(double deltaTime) { }
}
