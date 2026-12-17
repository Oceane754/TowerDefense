using TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;
using Xunit;

namespace TowerDefense.Tests;

public class EnemyTests
{
    private static readonly Position[] TestPath =
    {
        new(0, 0), new(3, 0), new(3, 2)
    };

    private class TestEnemy : Enemy
    {
        public TestEnemy(double speed = 1, double health = 100)
            : base(TestPath, health, speed, reward: 10, baseDamage: 1) { }

        public override string Type => "test";
    }

    // Déplacement

    [Fact]
    public void NewEnemy_StartsOnSpawn()
    {
        var enemy = new TestEnemy();

        Assert.Equal(new Position(0, 0), enemy.Position);
    }

    [Fact]
    public void Update_MovesSpeedTimesDeltaTime()
    {
        var enemy = new TestEnemy(speed: 1);

        enemy.Update(0.5); // 1 case/s × 0,5 s = 0,5 case

        Assert.Equal(0.5, enemy.Position.X, 6); // 6 décimales de précision
        Assert.Equal(0.0, enemy.Position.Y, 6);
        Assert.Equal(0.5, enemy.DistanceTraveled, 6);
    }

    [Fact]
    public void Update_FollowsPathAroundCorner()
    {
        var enemy = new TestEnemy(speed: 1);

        enemy.Update(4); // 4 cases : 3 vers la droite, puis 1 vers le bas

        Assert.Equal(3.0, enemy.Position.X, 6);
        Assert.Equal(1.0, enemy.Position.Y, 6);
        Assert.False(enemy.HasReachedBase);
    }

    [Fact]
    public void Update_ReachesBaseAtEndOfPath()
    {
        var enemy = new TestEnemy(speed: 1);

        enemy.Update(10); // bien plus que les 5 cases du chemin

        Assert.True(enemy.HasReachedBase);
        Assert.Equal(new Position(3, 2), enemy.Position); // il s'arrête sur la base
        Assert.Equal(5.0, enemy.DistanceTraveled, 6);
    }

    [Fact]
    public void DeadEnemy_DoesNotMove()
    {
        var enemy = new TestEnemy(speed: 1, health: 10);
        enemy.TakeDamage(10);

        enemy.Update(1);

        Assert.Equal(new Position(0, 0), enemy.Position);
    }

    // Dégâts

    [Fact]
    public void TakeDamage_ReducesHealth()
    {
        var enemy = new TestEnemy(health: 100);

        enemy.TakeDamage(30);

        Assert.Equal(70.0, enemy.Health);
        Assert.True(enemy.IsAlive);
    }

    [Fact]
    public void TakeDamage_KillsEnemy_AndHealthNeverGoesBelowZero()
    {
        var enemy = new TestEnemy(health: 20);

        enemy.TakeDamage(50);

        Assert.Equal(0.0, enemy.Health);
        Assert.False(enemy.IsAlive);
    }

    // Effets de statut
    private class FakeSlowEffect : IStatusEffect
    {
        private double _remaining;

        public FakeSlowEffect(double multiplier, double duration)
        {
            SpeedMultiplier = multiplier;
            _remaining = duration;
        }

        public string Name => "fake-slow";
        public double SpeedMultiplier { get; }
        public bool IsExpired => _remaining <= 0;
        public void Update(double deltaTime) => _remaining -= deltaTime;
    }

    [Fact]
    public void SlowEffect_ReducesMovement()
    {
        var enemy = new TestEnemy(speed: 1);
        enemy.ApplyEffect(new FakeSlowEffect(multiplier: 0.5, duration: 10));

        enemy.Update(1); // 1 case/s × 0,5 × 1 s = 0,5 case

        Assert.Equal(0.5, enemy.Position.X, 6);
    }

    [Fact]
    public void ExpiredEffect_NoLongerSlowsEnemy()
    {
        var enemy = new TestEnemy(speed: 1);
        enemy.ApplyEffect(new FakeSlowEffect(multiplier: 0.5, duration: 0.5));

        enemy.Update(1); // l'effet expire pendant ce tick

        Assert.Equal(1.0, enemy.SpeedMultiplier);
    }

    // Particularités des 3 types d'ennemis
    
    private static readonly EnemyStats ArmoredStats = new(MaxHealth: 150, Speed: 1.0, Reward: 15, BaseDamage: 3);
    private static readonly EnemyStats FlyingStats  = new(MaxHealth: 60,  Speed: 2.0, Reward: 10, BaseDamage: 2);

    [Fact]
    public void ArmoredEnemy_TakesReducedDamage()
    {
        var enemy = new ArmoredEnemy(TestPath, ArmoredStats);

        enemy.TakeDamage(20); // l'armure en absorbe la moitié

        Assert.Equal(enemy.MaxHealth - 10, enemy.Health);
    }

    [Fact]
    public void FlyingEnemy_FliesInStraightLineToBase()
    {
        // Spawn (0,0), base (3,4) : en ligne droite, la distance est 5 (triangle 3-4-5).
        var path = new[] { new Position(0, 0), new Position(3, 0), new Position(3, 4) };
        var enemy = new FlyingEnemy(path, FlyingStats);

        enemy.Update(1); // vitesse 2 : il parcourt 2 cases en diagonale

        Assert.True(enemy.IsFlying);
        Assert.Equal(1.2, enemy.Position.X, 6); // 2 × 3/5
        Assert.Equal(1.6, enemy.Position.Y, 6); // 2 × 4/5
    }

    [Fact]
    public void Boss_GoesTwiceAsFast_WhenUnderHalfHealth()
    {
        var path = new[] { new Position(0, 0), new Position(100, 0) };
        var boss = new BossEnemy(path, new EnemyStats(MaxHealth: 1000, Speed: 1.0, Reward: 100, BaseDamage: 10));

        boss.Update(1);                       // vitesse normale : 1 case
        Assert.Equal(1.0, boss.Position.X, 6);

        boss.TakeDamage(600);                 // passe sous 50 % : rage
        boss.Update(1);                       // vitesse doublée : 2 cases

        Assert.True(boss.IsEnraged);
        Assert.Equal(3.0, boss.Position.X, 6);
    }
}