using System;
using System.Diagnostics;
using System.IO;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core.models;
using TowerDefense.Core.Loading;

namespace TowerDefense.App.ViewModels;

/// ViewModel principal de l'écran : c'est le point d'entrée qui assemble les morceaux au démarrage du jeu.

public partial class MainViewModel : ViewModelBase
{
    // 60 images par seconde : 1000 ms / 60 = 16 ms entre 2 ticks.
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(16);

    private readonly GameLoop _gameLoop = new();

    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _stopwatch = new();

    // Ce que la vue va binder pour afficher la carte.
    public MapViewModel Map { get; }

    [ObservableProperty]
    public partial string ElapsedText {get; set; } = "Temps : 0.0 s";

    public MainViewModel()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Config", "map.json");
        string json = File.ReadAllText(path);
        var map = MapLoader.Load(json);
        Map = new MapViewModel(map);

        _timer = new DispatcherTimer { Interval = TickInterval};
        _timer.Tick += OnTick;

        _stopwatch.Start();
        _timer.Start();

    }

    /// <summary>
    /// Appelée automatiquement par le DispatcherTimer ~60 fois par seconde.
    /// C'est UN tick de jeu : c'est exactement ce que montrera ton diagramme de séquences.
    /// </summary>
    private void OnTick(object? sender, EventArgs e)
    {
        // a) Combien de temps s'est-il VRAIMENT écoulé depuis le dernier tick ?
        double deltaTime = _stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();

        // b) Le Core fait avancer le jeu.
        _gameLoop.Update(deltaTime);

        // c) On met à jour ce que la vue affiche.
        //    Plus tard : positions des ennemis, PV de la base, or...
        ElapsedText = $"Temps : {_gameLoop.TotalTime:F1} s";
    }
}