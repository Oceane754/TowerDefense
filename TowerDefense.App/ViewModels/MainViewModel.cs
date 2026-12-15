using System;
using System.Diagnostics;
using System.IO;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core.models;
using TowerDefense.Core.Loading;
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

    // Temporairement un ennemi toutes les 2 sec pour tester l'affichage.
    private const double TestSpawnInterval = 2.0;

    private readonly GameLoop _gameLoop = new();
    private readonly GameState _gameState;
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _stopwatch = new();

    // Le chemin de la carte, que chaque nouvel ennemi doit suivre.
    private readonly IReadOnlyList<Position> _path;

    // Pour avoir un ennemi dès le départ pour le test.
    private double _timeSinceLastSpawn = TestSpawnInterval;
    private int _spawnedCount;

    // Ce que la vue va binder pour afficher la carte.
    public MapViewModel Map { get; }

    // ObservableCollection prévient la vue quand on ajoute ou retire un élément.
    public ObservableCollection<EnemyViewModel> Enemies { get; } = new();

    [ObservableProperty]
    public partial string ElapsedText {get; set; } = "Temps : 0.0 s";

    [ObservableProperty]
    public partial string BaseHealthText { get; set; } = "";

    public MainViewModel()
    {
        // La carte
        string path = Path.Combine(AppContext.BaseDirectory, "Config", "map.json");
        string json = File.ReadAllText(path);
        var map = MapLoader.Load(json);
        Map = new MapViewModel(map);
        _path = map.Path;

        // L'état du jeu (or, PV, liste d'ennemis, ...)
        _gameState = new GameState(map.StartingGold, map.BaseHealth);
        BaseHealthText = $"Base : {_gameState.BaseHealth} PV";

        // Abonnement à l'event
        _gameState.BaseDamaged += hp => BaseHealthText = $"Base : {hp} PV";

        // Le timer
        _timer = new DispatcherTimer { Interval = TickInterval};
        _timer.Tick += OnTick;
        _stopwatch.Start();
        _timer.Start();

    }

    // Le tick de jeu (60 fois par seconde)
    private void OnTick(object? sender, EventArgs e)
    {

        if (_gameState.Status != GameStatus.Playing)
        {
            _timer.Stop();
            return;
        }

        double deltaTime = _stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();

        SpawnTestEnemy(deltaTime);

        _gameLoop.Update(deltaTime);

        RefreshEnemies();

        ElapsedText = $"Temps : {_gameLoop.TotalTime:F1} s";
    }


    /// De manière temporaire : fait apparaître un ennemi toutes les 2 s, en alternant les 3 types.
    /// Ce switch sur le type sera remplacé par une usine (Factory)
    private void SpawnTestEnemy(double deltaTime)
    {
        _timeSinceLastSpawn += deltaTime;
        if (_timeSinceLastSpawn < TestSpawnInterval) return;
        _timeSinceLastSpawn = 0;

        IEnemy enemy = (_spawnedCount % 3) switch
        {
            0 => new FastEnemy(_path),
            1 => new ArmoredEnemy(_path),
            _ => new FlyingEnemy(_path)
        };
        _spawnedCount++;

        AddEnemy(enemy);
    }


    private void AddEnemy(IEnemy enemy)
    {
        _gameLoop.Add(enemy);
        _gameState.AddEnemy(enemy);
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
                _gameState.RegisterEnemyKilled(enemy);
                RemoveEnemy(vm);
            }
            else if (enemy.HasReachedBase)
            {
                // Arrivé au bout du chemin : le GameState abîme la base.
                _gameState.DamageBase(enemy);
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
}