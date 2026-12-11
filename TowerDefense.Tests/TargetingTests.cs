using TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;
using TowerDefense.Core.Targeting;
using TowerDefense.Core.Towers;

namespace TowerDefense.Tests;

public class TargetingTests
{
    private static (GameState state, BasicTower tower) CreateTower()
    {
        var state = new GameState(startingGold: 150, baseMaxHealth: 20);
        var tower = new BasicTower(new Position(0, 0), state);
        return (state, tower);
    }

    [Fact]
    public void Closest_picks_the_enemy_nearest_to_the_tower()
    {
        var (_, tower) = CreateTower();
        var near = new FakeEnemy(new Position(1, 0), health: 50);
        var far = new FakeEnemy(new Position(2, 0), health: 50);

        var target = new ClosestTargeting().SelectTarget(tower, new IEnemy[] { far, near });

        Assert.Same(near, target);
    }

    [Fact]
    public void Weakest_picks_the_enemy_with_least_health()
    {
        var (_, tower) = CreateTower();
        var strong = new FakeEnemy(new Position(1, 0), health: 80);
        var weak = new FakeEnemy(new Position(2, 0), health: 5);

        var target = new WeakestTargeting().SelectTarget(tower, new IEnemy[] { strong, weak });

        Assert.Same(weak, target);
    }

    [Fact]
    public void Furthest_picks_the_enemy_that_travelled_the_most()
    {
        var (_, tower) = CreateTower();
        var nearTower = new FakeEnemy(new Position(1, 0), health: 50, distanceTraveled: 2);
        var expected  = new FakeEnemy(new Position(2, 0), health: 50, distanceTraveled: 15);
        var farFromTower = new FakeEnemy(new Position(3, 0), health: 50, distanceTraveled: 5);

        var target = new FurthestTargeting().SelectTarget(tower, new IEnemy[] { nearTower, expected, farFromTower });

        Assert.Same(expected, target);
    }

    [Fact]
    public void Every_strategy_returns_null_when_there_is_no_enemy()
    {
        var (_, tower) = CreateTower();
        ITargetingStrategy[] strategies =
        {
            new ClosestTargeting(), new WeakestTargeting(), new FurthestTargeting()
        };

        foreach (var strategy in strategies)
            Assert.Null(strategy.SelectTarget(tower, new List<IEnemy>()));

    }

    [Fact]
    public void Tower_attacks_a_different_enemy_after_its_strategy_changes()
    {
        var (state, tower) = CreateTower();
        var near = new FakeEnemy(new Position(1, 0), health: 50);
        var weak = new FakeEnemy(new Position(2, 0), health: 20);
        state.AddEnemy(near);
        state.AddEnemy(weak);

        tower.TargetingStrategy = new WeakestTargeting();   // changement en cours de partie
        tower.Update(0.1);

        Assert.Equal(50, near.Health);   // le plus proche n'est pas touché
        Assert.Equal(10, weak.Health);   // le plus faible prend les 10 dégâts
    }

}