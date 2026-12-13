using System;
using System.IO;
using TowerDefense.Core.models;
using TowerDefense.Core.Loading;

namespace TowerDefense.App.ViewModels;

/// ViewModel principal de l'écran : c'est le point d'entrée qui assemble les morceaux au démarrage du jeu.

public partial class MainViewModel : ViewModelBase
{
    // Ce que la vue va binder pour afficher la carte.
    public MapViewModel Map { get; }

    public MainViewModel()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "C:/Users/kclum/TowerDefense/TowerDefense.App/Config/map.json");

        string json = File.ReadAllText(path);

        var map = MapLoader.Load(json);

        Map = new MapViewModel(map);
    }
}