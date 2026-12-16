using System.Text.Json;
using TowerDefense.Core.models;

namespace TowerDefense.Core.Loading;

// Lit Config/waves.json et vérifie qu'il est cohérent.
public static class WaveLoader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static WavesConfig Load(string json)
    {
        var config = JsonSerializer.Deserialize<WavesConfig>(json, Options)
                     ?? throw new InvalidDataException("Le fichier des vagues est vide.");

        if (config.Waves is null || config.Waves.Count == 0)
            throw new InvalidDataException("Il faut au moins une vague.");

        for (int i = 0; i < config.Waves.Count; i++)
        {
            var wave = config.Waves[i];
            if (wave.Groups is null || wave.Groups.Count == 0)
                throw new InvalidDataException($"La vague {i + 1} n'a aucun groupe.");

            foreach (var group in wave.Groups)
            {
                if (group.Count <= 0 || group.Interval < 0)
                    throw new InvalidDataException($"Groupe invalide dans la vague {i + 1}.");
            }
        }

        return config;
    }
}