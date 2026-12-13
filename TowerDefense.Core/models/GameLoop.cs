using System.Collections.Generic;
using TowerDefense.Core.Interfaces; 

namespace TowerDefense.Core.models;

public class GameLoop
{
    public const double MaxDeltaTime = 0.1;

    private readonly List<IGameObject> _objects = new();

    public double TotalTime { get; private set; }

    public IReadOnlyList<IGameObject> Objects => _objects;

    public void Add(IGameObject gameObject) => _objects.Add(gameObject);

    public void Remove(IGameObject gameObject) => _objects.Remove(gameObject);

    public void Update(double deltaTime)
    {
        if (deltaTime <= 0) return;
        if (deltaTime > MaxDeltaTime) deltaTime = MaxDeltaTime;

        TotalTime += deltaTime;

        foreach (IGameObject gameObject in _objects.ToArray())
        {
            gameObject.Update(deltaTime);
        }
    }
}