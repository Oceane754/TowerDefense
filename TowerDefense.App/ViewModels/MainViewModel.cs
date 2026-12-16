using System;
using System.Diagnostics;
using System.IO;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TowerDefense.Core.models;
using TowerDefense.Core.Loading;
using TowerDefense.Core.Towers;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using TowerDefense.Core.Interfaces;

namespace TowerDefense.App.ViewModels;

/// ViewModel principal de l'écran : c'est le point d'entrée qui assemble les morceaux au démarrage du jeu.

public partial class MainViewModel : ViewModelBase
{
    // 60 images par seconde : 1000 ms / 60 = 16 ms entre 2 ticks.
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(16);

    private readonly GameLoop _gameLoop = new();
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _stopwatch = new();
    private readonly WaveManager _waves;
    private readonly IScoreStore _scoreStore;


    // Ce que la vue va binder pour afficher la carte, l'or, les PV, les tours et le menu.
    public MapViewModel Map { get; }
    public GameState State { get; }
    public  HudViewModel Hud { get; }
    public TowerBoardViewModel Board { get; }
    public ObservableCollection<EnemyViewModel> Enemies { get; } = new();

    [ObservableProperty]
    public partial string ElapsedText { get; set; } = "";

    // Traiter la fin de partie : afficher GameOverView
    [ObservableProperty]
    public partial bool IsGameOver { get; set; }

    [ObservableProperty]
    public partial string ResultText { get; set; } = "";

    [ObservableProperty]
    public partial string FinalScoreText { get; set; } = "";

    [ObservableProperty]
    public partial IReadOnlyList<string> HighScoreLines { get; set; } = Array.Empty<string>();

    public event Action? RestartRequested;


    public MainViewModel(IScoreStore scoreStore)
    {
        _scoreStore = scoreStore;

        // Les fichiers de configuration
        var map = MapLoader.Load(ReadConfig("map.json"));
        var enemyStats = EnemyConfigLoader.Load(ReadConfig("enemies.json"));
        var wavesConfig = WaveLoader.Load(ReadConfig("waves.json"));
        

        // La carte
        Map = new MapViewModel(map);

        // L'état du jeu
        State = new GameState(map.StartingGold, map.BaseHealth);
        Hud = new HudViewModel(State);
        Board = new TowerBoardViewModel(State, map, TowerRegistry.CreateDefault(), _gameLoop);

        // L'usine et les vagues
        var factory = EnemyFactory.CreateDefault(map.Path, enemyStats);
        _waves = new WaveManager(wavesConfig, factory, State);

        // Observer
        _waves.EnemySpawned += OnEnemySpawned;

        _gameLoop.Add(_waves);

        // Observer
        State.GamesOver += OnGameOver;

        // Le timer
        _timer = new DispatcherTimer { Interval = TickInterval};
        _timer.Tick += OnTick;
        _stopwatch.Start();
        _timer.Start();

    }

    // Lecture des fichiers json
    private static string ReadConfig(string fileName)
        => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Config", fileName));

    // Le tick de jeu (60 fois par seconde)
    private void OnTick(object? sender, EventArgs e)
    {

        if (State.Status != GameStatus.Playing)
        {
            _timer.Stop();
            return;
        }

        double deltaTime = _stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();

       _gameLoop.Update(deltaTime);     // ennemis, tours et vagues avancent.
        RefreshEnemies();
        RefreshInfoText();

    }

    // Les ennemis
    private void OnEnemySpawned(IEnemy enemy)
    {
        // Le WaveManager l'a déjà ajouté au GameState.
        _gameLoop.Add(enemy);                   
        Enemies.Add(new EnemyViewModel(enemy));
    }

    private void RefreshEnemies()
    {
        // On parcourt une copie.
        foreach (EnemyViewModel vm in Enemies.ToList())
        {
            IEnemy enemy = vm.Enemy;

            if (!enemy.IsAlive)
            {
                // Tué par une tour : le GameState donne l'or et le score.
                State.RegisterEnemyKilled(enemy);
                RemoveEnemy(vm);
            }
            else if (enemy.HasReachedBase)
            {
                // Arrivé au bout du chemin : le GameState abîme la base.
                State.DamageBase(enemy);
                RemoveEnemy(vm);
            }
            else
            {
                vm.Refresh(); // nouvelle position en pixels
            }
        }
    }

    private void RemoveEnemy(EnemyViewModel vm)
    {
        _gameLoop.Remove(vm.Enemy);
        Enemies.Remove(vm);
    }

    private void RefreshInfoText()
    {
        string wave = State.CurrentWave == 0
            ? $"Vague 1 dans {_waves.TimeUntilNextWave:F0} s"
            : _waves.TimeUntilNextWave > 0
                ? $"Vague {State.CurrentWave}/{_waves.TotalWaves} terminée · suivante dans {_waves.TimeUntilNextWave:F0} s"
                : $"Vague {State.CurrentWave}/{_waves.TotalWaves}";

        ElapsedText = $"{wave}    Temps : {_gameLoop.TotalTime:F1} s";
    }

    // Traiter la fin de partie et les scores
    // Appelée par l'événement GamesOver du GameState, à la victoire ou à la défaite.
    private void OnGameOver(GameStatus result)
    {
        _timer.Stop();

        // On charge les anciens scores, on ajoute celui de cette partie, on enregistre.
        var table = new HighScoreTable(_scoreStore.Load());
        var entry = new ScoreEntry(State.Score, State.CurrentWave, result == GameStatus.Won, DateTime.Now);
        int rank = table.Add(entry);
        _scoreStore.Save(table.Entries);

        // On prépare les textes de l'écran de fin.
        ResultText = result == GameStatus.Won ? "Victoire !" : "Défaite...";
        FinalScoreText = rank > 0
            ? $"Score : {State.Score}  ({rank}e meilleur score)"
            : $"Score : {State.Score}";


        HighScoreLines = table.Entries
            .Select((e, i) => $"{i + 1}. {e.Score} pts · vague {e.Wave} · {(e.Won ? "victoire" : "défaite")} · {e.Date:dd/MM HH:mm}")
            .ToList();

        // On affiche l'écran de fin.
        IsGameOver = true;
    }

    // [RelayCommand] génère RestartCommand, que le bouton "Rejouer" appelle.
    [RelayCommand]
    private void Restart() => RestartRequested?.Invoke();
}