using System.Text.Json;
using TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;

namespace TowerDefense.Core.Loading;

// Enregistre les scores dans un fichier JSON
public class JsonScoreStore : IScoreStore
{
    // WriteIndented : le fichier est écrit sur plusieurs lignes
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private readonly string _filePath;

    public JsonScoreStore(string filePath) => _filePath = filePath;

    public IReadOnlyList<ScoreEntry> Load()
    {
        // Première partie jouée : le fichier n'existe pas encore
        if (!File.Exists(_filePath)) return new List<ScoreEntry>();

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<ScoreEntry>>(json, Options) ?? new List<ScoreEntry>();
        }
        catch (JsonException)
        {
            return new List<ScoreEntry>();
        }
    }

    public void Save(IEnumerable<ScoreEntry> scores)
    {
        // Crée le dossier s'il n'existe pas encore (sinon WriteAllText échoue).
        string? folder = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

        string json = JsonSerializer.Serialize(scores, Options);
        File.WriteAllText(_filePath, json);
    }
}