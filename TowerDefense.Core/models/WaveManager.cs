using TowerDefense.Core.Interfaces;

namespace TowerDefense.Core.models;

/// <summary>
/// Le gestionnaire de vagues : il décide QUAND faire apparaître QUEL ennemi.
///
/// Il implémente IGameObject : on l'ajoute à la GameLoop comme un ennemi,
/// et il reçoit Update(deltaTime) à chaque tick. Il "vit" dans le temps lui aussi.
///
/// Déroulement :
///   pause (TimeBetweenWaves) → vague 1 : les groupes apparaissent un par un
///   → quand tout est apparu ET qu'il ne reste plus d'ennemi en jeu : vague terminée
///   → pause → vague 2 → ... → après la dernière vague : VICTOIRE.
/// </summary>
public class WaveManager : IGameObject
{
    private readonly WavesConfig _config;
    private readonly EnemyFactory _factory;
    private readonly GameState _state;

    private int _waveIndex;        // index de la vague en cours (0 = première)
    private int _groupIndex;       // index du groupe en cours dans la vague
    private int _spawnedInGroup;   // nombre d'ennemis déjà apparus dans ce groupe
    private double _spawnTimer;    // temps restant avant le prochain ennemi
    private double _countdown;     // temps restant avant la prochaine vague
    private bool _waveInProgress;

    public event Action<IEnemy>? EnemySpawned;

    public WaveManager(WavesConfig config, EnemyFactory factory, GameState state)
    {
        _config = config;
        _factory = factory;
        _state = state;
        _countdown = config.TimeBetweenWaves; // laisse le temps de poser des tours
    }

    public int TotalWaves => _config.Waves.Count;
    public bool IsFinished { get; private set; }

    // Temps avant la prochaine vague
    public double TimeUntilNextWave => _waveInProgress ? 0 : Math.Max(0, _countdown);

    public void Update(double deltaTime)
    {
        if (IsFinished || _state.Status != GameStatus.Playing) return;

        if (!_waveInProgress)
        {
            // Pendant la pause : on décompte.
            _countdown -= deltaTime;
            if (_countdown > 0) return;

            StartNextWave();
            SpawnPending(0); // le premier ennemi apparaît tout de suite
        }
        else
        {
            SpawnPending(deltaTime);
        }

        // La vague est finie quand tout est apparu et qu'il ne reste plus personne
        // (tous tués ou arrivés à la base : le GameState les a retirés de sa liste).
        if (AllGroupsSpawned && _state.Enemies.Count == 0)
            EndWave();
    }

    private Wave CurrentWave => _config.Waves[_waveIndex];

    private bool AllGroupsSpawned => _groupIndex >= CurrentWave.Groups.Count;

    private void StartNextWave()
    {
        _waveInProgress = true;
        _groupIndex = 0;
        _spawnedInGroup = 0;
        _spawnTimer = 0;
        _state.StartWave(_waveIndex + 1); // vague 1, vague 2, ...
    }

    // Fait apparaître les ennemis dont c'est le moment.
    private void SpawnPending(double deltaTime)
    {
        _spawnTimer -= deltaTime;

        while (_spawnTimer <= 0 && !AllGroupsSpawned)
        {
            WaveGroup group = CurrentWave.Groups[_groupIndex];

            Spawn(group.Type);
            _spawnedInGroup++;

            // Groupe terminé : on passe au groupe suivant.
            if (_spawnedInGroup >= group.Count)
            {
                _groupIndex++;
                _spawnedInGroup = 0;
            }

            _spawnTimer += group.Interval;
        }
    }

    private void Spawn(string type)
    {
        IEnemy enemy = _factory.Create(type); // l'usine fabrique, on ne sait pas quelle classe
        _state.AddEnemy(enemy);
        EnemySpawned?.Invoke(enemy);           // on prévient les abonnés
    }

    private void EndWave()
    {
        _waveInProgress = false;
        _waveIndex++;

        if (_waveIndex >= _config.Waves.Count)
        {
            // Dernière vague terminée : victoire
            IsFinished = true;
            _state.Win();
        }
        else
        {
            _countdown = _config.TimeBetweenWaves;
        }
    }
}