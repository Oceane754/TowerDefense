using System.Text.Json;
using TowerDefense.Core.models;

namespace TowerDefense.Core.Loading;

public static class EnemyConfigLoader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static IReadOnlyDictionary<string, EnemyStats> Load(string json)
    {
        
        var stats = JsonSerializer.Deserialize<Dictionary<string, EnemyStats>>(json, Options)
                    ?? throw new InvalidDataException("Le fichier des ennemis est vide.");

        foreach (var (type, s) in stats)
        {
            if (s.MaxHealth <= 0 || s.Speed <= 0)
                throw new InvalidDataException($"Stats invalides pour l'ennemi '{type}'.");
        }

        return stats;
    }
}