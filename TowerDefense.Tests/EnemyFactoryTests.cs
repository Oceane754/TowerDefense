using System;
using System.Collections.Generic;
using TowerDefense.Core.Loading;
using TowerDefense.Core.models;
using Xunit;

namespace TowerDefense.Tests;

public class EnemyFactoryTests
{
    private static readonly Position[] Path = { new(0, 0), new(3, 0) };

    private static readonly Dictionary<string, EnemyStats> Stats = new()
    {
        ["fast"]    = new EnemyStats(40, 3.0, 5, 1),
        ["armored"] = new EnemyStats(150, 1.0, 15, 3),
        ["flying"]  = new EnemyStats(60, 2.0, 10, 2),
    };

    [Fact]
    public void Create_ReturnsRightClass_WithStatsFromConfig()
    {
        var factory = EnemyFactory.CreateDefault(Path, Stats);

        var enemy = factory.Create("armored");

        Assert.IsType<ArmoredEnemy>(enemy);
        Assert.Equal(150.0, enemy.MaxHealth);
        Assert.Equal(new Position(0, 0), enemy.Position); // placé sur le spawn
    }

    [Fact]
    public void Create_UnknownType_Throws()
    {
        var factory = EnemyFactory.CreateDefault(Path, Stats);

        Assert.Throws<ArgumentException>(() => factory.Create("dragon"));
    }

    [Fact]
    public void Register_AddsNewType_WithoutModifyingTheFactory()
    {
        // Démonstration d'extensibilité : un nouveau type, enregistré de l'extérieur.
        var stats = new Dictionary<string, EnemyStats>(Stats) { ["boss"] = new EnemyStats(1000, 0.5, 100, 10) };
        var factory = EnemyFactory.CreateDefault(Path, stats);
        factory.Register("boss", (p, s) => new ArmoredEnemy(p, s));

        var enemy = factory.Create("boss");

        Assert.Equal(1000.0, enemy.MaxHealth);
    }

    [Fact]
    public void EnemyConfigLoader_ReadsJson()
    {
        string json = """
        {
          "fast": { "maxHealth": 40, "speed": 3.0, "reward": 5, "baseDamage": 1 }
        }
        """;

        var stats = EnemyConfigLoader.Load(json);

        Assert.Equal(new EnemyStats(40, 3.0, 5, 1), stats["fast"]);
    }
}