using TowerDefense.Core.models;

namespace TowerDefense.Core.Interfaces;
public interface IScoreStore
{
    IReadOnlyList<ScoreEntry> Load();
    void Save(IEnumerable<ScoreEntry> scores);
}