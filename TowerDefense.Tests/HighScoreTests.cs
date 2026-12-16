using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TowerDefense.Core.Loading;
using TowerDefense.Core.models;
using Xunit;

namespace TowerDefense.Tests;

public class HighScoreTests
{
    private static ScoreEntry Entry(int score) => new(score, Wave: 1, Won: false, Date: new DateTime(2026, 12, 16));

    // Le classement

    [Fact]
    public void Table_IsSortedFromBestToWorst()
    {
        var table = new HighScoreTable(new[] { Entry(50), Entry(200), Entry(100) });

        Assert.Equal(new[] { 200, 100, 50 }, table.Entries.Select(e => e.Score).ToArray());
    }

    [Fact]
    public void Add_ReturnsRank()
    {
        var table = new HighScoreTable(new[] { Entry(300), Entry(100) });

        int rank = table.Add(Entry(200));

        Assert.Equal(2, rank); // entre 300 et 100
    }

    [Fact]
    public void Table_KeepsOnlyTheTenBest()
    {
        var table = new HighScoreTable(Enumerable.Range(1, 10).Select(i => Entry(i * 100)));

        int rank = table.Add(Entry(5)); // plus mauvais que les 10 autres

        Assert.Equal(0, rank);                              // pas dans le top 10
        Assert.Equal(HighScoreTable.MaxEntries, table.Entries.Count);
    }

    // L'enregistrement dans un fichier

    [Fact]
    public void JsonScoreStore_SavesAndLoadsScores()
    {
        // Un fichier temporaire, propre à ce test.
        string path = Path.Combine(Path.GetTempPath(), $"scores-test-{Guid.NewGuid()}.json");
        var store = new JsonScoreStore(path);

        try
        {
            store.Save(new[] { Entry(120), Entry(80) });
            var loaded = store.Load();

            Assert.Equal(2, loaded.Count);
            Assert.Equal(Entry(120), loaded[0]);
        }
        finally
        {
            File.Delete(path); // on nettoie, même si le test échoue
        }
    }

    [Fact]
    public void JsonScoreStore_MissingFile_GivesEmptyList()
    {
        var store = new JsonScoreStore(Path.Combine(Path.GetTempPath(), $"absent-{Guid.NewGuid()}.json"));

        Assert.Empty(store.Load());
    }
}