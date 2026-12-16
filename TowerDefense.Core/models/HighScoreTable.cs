namespace TowerDefense.Core.models;

// Le classement des meilleurs scores : il trie et ne garde que les 10 meilleurs.
public class HighScoreTable
{
    public const int MaxEntries = 10;

    private readonly List<ScoreEntry> _entries = new();

    public HighScoreTable(IEnumerable<ScoreEntry> entries)
    {
        _entries.AddRange(entries);
        SortAndTrim();
    }

    public IReadOnlyList<ScoreEntry> Entries => _entries;

    // Ajoute un score et renvoie sa place dans le classement (1 = meilleur),
    public int Add(ScoreEntry entry)
    {
        _entries.Add(entry);
        SortAndTrim();

        int index = _entries.IndexOf(entry); // -1 s'il a été éliminé du top 10
        return index + 1;
    }

    private void SortAndTrim()
    {
        // Du plus grand score au plus petit ; à égalité, le plus ancien d'abord.
        var sorted = _entries
            .OrderByDescending(e => e.Score)
            .ThenBy(e => e.Date)
            .Take(MaxEntries)
            .ToList();

        _entries.Clear();
        _entries.AddRange(sorted);
    }
}