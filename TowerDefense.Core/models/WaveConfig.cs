namespace TowerDefense.Core.models;

// Un groupe
public record WaveGroup(string Type, int Count, double Interval);

// Une vague
public record Wave(IReadOnlyList<WaveGroup> Groups);

// Le tout (groupe + vague)
public record WavesConfig(double TimeBetweenWaves, IReadOnlyList<Wave> Waves);