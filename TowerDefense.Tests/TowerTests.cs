using TowerDefense.Core.models;
using TowerDefense.Core.Services;
using TowerDefense.Core.Towers;

namespace TowerDefense.Tests;

public class TowerTests
{
    [Fact]
    public void Tower_damages_enemy_in_range()
    {
        var state = new GameState(startingGold: 150, baseMaxHealth: 20);
        var tower = new BasicTower(new Position(0, 0), state);
        var enemy = new FakeEnemy(new Position(1, 0), health: 50);
        state.AddEnemy(enemy);

        tower.Update(0.1);

        Assert.Equal(40, enemy.Health);   // 50 - 10 de dégâts
    }

    [Fact]
    public void Build_spends_gold_and_adds_tower()
    {
        var state = new GameState(startingGold: 150, baseMaxHealth: 20);
        var placement = new TowerPlacement(state);
        var tower = new BasicTower(new Position(2, 2), state);

        var ok = placement.TryBuild(tower, tileIsBuildable: true);

        Assert.True(ok);
        Assert.Equal(100, state.Gold);    // 150 - 50
        Assert.Single(state.Towers);      // une tour dans le jeu
    }

    [Fact]
    public void Registry_creates_the_requested_tower()
    {
        var state = new GameState(startingGold: 150, baseMaxHealth: 20);
        var registry = TowerRegistry.CreateDefault();

        var tower = registry.Create("SplashTower", new Position(1, 1), state);

        Assert.IsType<SplashTower>(tower);
    }
}
