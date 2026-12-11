using TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;

namespace TowerDefense.Core.Towers;

public class TowerRegistry
{
    private readonly Dictionary<string, Func<Position, GameState, ITower>> _factories = new();
    //on donne un nom ("SplashTower"), on récupère la recette associée

    //les noms de tours dispo 
    public IEnumerable<string> Types => _factories.Keys;

    //enregistre un type de tour dans le registre
    public void Register(string type, Func<Position, GameState, ITower> factory)
        => _factories[type] = factory;

    public static TowerRegistry CreateDefault()
    {
        var registry = new TowerRegistry();
        registry.Register("BasicTower", (p, s) => new BasicTower(p, s));
        registry.Register("SplashTower", (p, s) => new SplashTower(p, s));
        registry.Register("SlowTower", (p, s) => new SlowTower(p, s));
        return registry;
    }
}