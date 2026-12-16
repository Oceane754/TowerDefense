using System;
using System.Collections.Generic;
using TowerDefense.Core.Interfaces;
using TowerDefense.Core.Loading;
using TowerDefense.Core.models;
using Xunit;

namespace TowerDefense.Tests;
public class WaveManagerTests
{
    private static readonly Position[] Path = { new(0, 0), new(5, 0) };

    private static readonly Dictionary<string, EnemyStats> Stats = new()
    {
        ["fast"] = new EnemyStats(40, 1.0, 5, 1),
    };

    // Création de tout ce qu'il faut pour un test, et une liste qui se remplit à chaque apparition.
    private static (WaveManager waves, GameState state, List<IEnemy> spawned) Setup(WavesConfig config)
    {
        var state = new GameState(startingGold: 100, baseMaxHealth: 10);
        var factory = EnemyFactory.CreateDefault(Path, Stats);
        var waves = new WaveManager(config, factory, state);

        var spawned = new List<IEnemy>();
        waves.EnemySpawned += enemy => spawned.Add(enemy); // on s'abonne, comme le ViewModel

        return (waves, state, spawned);
    }

    private static WavesConfig OneWave(int count, double interval) =>
        new(TimeBetweenWaves: 1.0, Waves: new[]
        {
            new Wave(new[] { new WaveGroup("fast", count, interval) })
        });

    [Fact]
    public void NothingSpawns_BeforeFirstWaveDelay()
    {
        var (waves, state, spawned) = Setup(OneWave(count: 2, interval: 0.5));

        waves.Update(0.5); // la pause est de 1 s

        Assert.Empty(spawned);
        Assert.Equal(0, state.CurrentWave);
    }

    [Fact]
    public void Wave_Starts_AndSpawnsEnemiesAtInterval()
    {
        var (waves, state, spawned) = Setup(OneWave(count: 2, interval: 0.5));

        waves.Update(1.0); // fin de la pause : la vague 1 commence, 1er ennemi
        Assert.Equal(1, state.CurrentWave);
        Assert.Single(spawned);

        waves.Update(0.5); // 0,5 s plus tard : 2e ennemi
        Assert.Equal(2, spawned.Count);
        Assert.Equal(2, state.Enemies.Count); // ils sont bien dans le GameState
    }

    [Fact]
    public void Game_IsWon_WhenLastWaveIsCleared()
    {
        var (waves, state, spawned) = Setup(OneWave(count: 1, interval: 0));

        waves.Update(1.0);                     // la vague commence, 1 ennemi
        spawned[0].TakeDamage(1000);           // une tour le tue
        state.RegisterEnemyKilled(spawned[0]); // (ce que fait le ViewModel)
        waves.Update(0.01);                    // le WaveManager voit qu'il ne reste personne

        Assert.True(waves.IsFinished);
        Assert.Equal(GameStatus.Won, state.Status);
    }

    [Fact]
    public void NextWave_StartsAfterPause()
    {
        var config = new WavesConfig(TimeBetweenWaves: 1.0, Waves: new[]
        {
            new Wave(new[] { new WaveGroup("fast", 1, 0) }),
            new Wave(new[] { new WaveGroup("fast", 1, 0) }),
        });
        var (waves, state, spawned) = Setup(config);

        waves.Update(1.0);                     // vague 1
        state.RegisterEnemyKilled(spawned[0]); // on vide le terrain
        waves.Update(0.01);                    // vague 1 terminée, pause de 1 s
        waves.Update(1.0);                     // vague 2

        Assert.Equal(2, state.CurrentWave);
        Assert.Equal(2, spawned.Count);
    }

    [Fact]
    public void WaveLoader_ReadsJson()
    {
        string json = """
        {
          "timeBetweenWaves": 5,
          "waves": [
            { "groups": [ { "type": "fast", "count": 3, "interval": 1.0 } ] }
          ]
        }
        """;

        var config = WaveLoader.Load(json);

        Assert.Equal(5.0, config.TimeBetweenWaves);
        Assert.Single(config.Waves);
        Assert.Equal(3, config.Waves[0].Groups[0].Count);
    }
}