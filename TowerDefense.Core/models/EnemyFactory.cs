using TowerDefense.Core.Interfaces;

namespace TowerDefense.Core.models;

/// PATTERN FACTORY : l'"usine" à ennemis.

public class EnemyFactory
{
    private readonly IReadOnlyList<Position> _path;
    private readonly IReadOnlyDictionary<string, EnemyStats> _stats;

    // Pour chaque nom de type, il y a une recette de fabrication.
    private readonly Dictionary<string, Func<IReadOnlyList<Position>, EnemyStats, IEnemy>> _creators = new();

    public EnemyFactory(IReadOnlyList<Position> path, IReadOnlyDictionary<string, EnemyStats> stats)
    {
        _path = path;
        _stats = stats;
    }


    /// L'usine avec les 3 types du jeu déjà enregistrés.
    public static EnemyFactory CreateDefault(IReadOnlyList<Position> path, IReadOnlyDictionary<string, EnemyStats> stats)
    {
        var factory = new EnemyFactory(path, stats);

        factory.Register("fast", (p, s) => new FastEnemy(p, s));
        factory.Register("armored", (p, s) => new ArmoredEnemy(p, s));
        factory.Register("flying", (p, s) => new FlyingEnemy(p, s));
        factory.Register("boss", (p, s) => new BossEnemy(p, s));

        return factory;
    }


    // Ajoute un type d'ennemi au catalogue.
    public void Register(string type, Func<IReadOnlyList<Position>, EnemyStats, IEnemy> creator)
        => _creators[type] = creator;

    // Les types que l'usine sait fabriquer.
    public IEnumerable<string> Types => _creators.Keys;

    // Fabrique un ennemi du type demandé, placé sur le spawn.
    public IEnemy Create(string type)
    {
        if (!_creators.TryGetValue(type, out var creator))
            throw new ArgumentException($"Type d'ennemi inconnu : '{type}'.");

        if (!_stats.TryGetValue(type, out var stats))
            throw new ArgumentException($"Aucune stat pour le type '{type}' dans enemies.json.");

        return creator(_path, stats);
    }
}