using TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;     
using Xunit;

namespace TowerDefense.Tests;

public class GameLoopTests
{
    private class FakeGameObject : IGameObject
    {
        public int UpdateCount { get; private set; }
        public double LastDeltaTime { get; private set; }

        public void Update(double deltaTime)
        {
            UpdateCount++;
            LastDeltaTime = deltaTime;
        }
    }

    [Fact]
    public void Update_UpdatesEveryObject()
    {
        var loop = new GameLoop();
        var a = new FakeGameObject();
        var b = new FakeGameObject();
        loop.Add(a);
        loop.Add(b);

        loop.Update(0.05);

        Assert.Equal(1, a.UpdateCount);
        Assert.Equal(1, b.UpdateCount);
        Assert.Equal(0.05, a.LastDeltaTime);
    }

    [Fact]
    public void Update_AccumulatesTotalTime()
    {
        var loop = new GameLoop();

        loop.Update(0.05);
        loop.Update(0.05);

        Assert.Equal(0.1, loop.TotalTime, 5);
    }

    [Fact]
    public void Update_LimitsVeryLargeDeltaTime()
    {
        var loop = new GameLoop();
        var obj = new FakeGameObject();
        loop.Add(obj);

        loop.Update(3.0); // l'application a buggé 3 secondes

        Assert.Equal(GameLoop.MaxDeltaTime, obj.LastDeltaTime);
    }

    [Fact]
    public void Update_DoesNotUpdateRemovedObject()
    {
        var loop = new GameLoop();
        var obj = new FakeGameObject();
        loop.Add(obj);
        loop.Remove(obj);

        loop.Update(0.05);

        Assert.Equal(0, obj.UpdateCount);
    }
}