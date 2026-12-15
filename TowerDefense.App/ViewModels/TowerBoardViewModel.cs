using System;                              
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;                                    
using Avalonia.Media;                               
using Avalonia.Threading;                           
using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core.Interfaces;                 
using TowerDefense.Core.models;
using TowerDefense.Core.Services;
using TowerDefense.Core.Towers;

namespace TowerDefense.App.ViewModels;

//une ligne du menu "quel tour construire"
public record BuildOption(string Type, int Cost);

public partial class TowerBoardViewModel : ViewModelBase
{
    private static readonly TimeSpan ShotDuration = TimeSpan.FromMilliseconds(120);
    private readonly GameState _state;
    private readonly Map _map;
    private readonly TowerPlacement _placement;
    private readonly TowerRegistry _registry;
    private readonly GameLoop _loop;

    //quand on ajoute ou retire une tour : le dessin se met a jour
    public ObservableCollection<TowerViewModel> Towers { get; } = new();
    //les traits de tir actuellement visibles
    public ObservableCollection<ShotViewModel> Shots { get; } = new();

    //les types de tour proposés
    public IReadOnlyList<BuildOption> BuildOptions { get; }

    //le menu de la tour selectionne
    public TowerMenuViewModel Menu { get; }
    [ObservableProperty] private BuildOption? _selectedOption; //le type de tour choisi pour la prochaine construction
    [ObservableProperty] private string _message = ""; //message d'erreur

    public TowerBoardViewModel(GameState state, Map map, TowerRegistry registry, GameLoop loop)
    {
        _state = state;
        _map = map;
        _registry = registry;
        _loop = loop;
        _placement = new TowerPlacement(state);

        Menu = new TowerMenuViewModel(_placement);

        // Une tour vendue sort du GameLoop ET de l'écran
        Menu.TowerSold += sold =>
        {
            sold.Tower.Fired -= OnTowerFired;
            _loop.Remove(sold.Tower);
            Towers.Remove(sold);
        };

        // Le menu se remplit à partir du registre : pour chaque type, on crée une tour
        BuildOptions = registry.Types 
            .Select(t => new BuildOption(t, registry.Create(t, new Position(0, 0), state).Cost))
            .ToList();

        SelectedOption = BuildOptions.FirstOrDefault();
    }

    // Point d'entrée : la vue l'appellera quand le joueur clique sur la case (x, y)
    public void OnTileClicked(int x, int y)
    {
       // Y a-t-il déjà une tour sur cette case ?
        var existing = Towers.FirstOrDefault(t => t.Tower.Position == new Position(x, y));
        if(existing is not null)
        {
            Menu.Selected = existing; //y une tour => ouvre son menu
            Message = "";
            return;
        }

        if (SelectedOption is null) return;

        //pas de tour: essaye de construire
        var tower = _registry.Create(SelectedOption.Type, new Position(x, y), _state);

        if(_placement.TryBuild(tower, _map.IsBuildable(x, y)))
        {
            var vm = new TowerViewModel(tower); // on crée son dessin
            Towers.Add(vm);  // il apparaît à l'écran
            _loop.Add(tower);
            tower.Fired += OnTowerFired;
            Menu.Selected = vm; // et on la sélectionne
            Message = "";
        }
        else
        {
            // Deux raisons possibles de refus : la case, ou l'or
            Message = _map.IsBuildable(x, y) ? "Pas assez d'or" : "On ne peut pas construire ici";
        }
    }

    private void OnTowerFired(ITower tower, IEnemy target)
    {
        const double size = TileViewModel.TileSize;

        // Le Core compte en cases ; +0.5 pour viser le centre de la case
        var start = new Point((tower.Position.X + 0.5) * size, (tower.Position.Y + 0.5) * size);
        var end = new Point((target.Position.X + 0.5) * size, (target.Position.Y + 0.5) * size);

        var shot = new ShotViewModel(start, end, ShotColor(tower.Type));
        Shots.Add(shot);

        // Le trait disparaît tout seul après 120 ms
        DispatcherTimer.RunOnce(() => Shots.Remove(shot), ShotDuration);
    }

    //même couleur que la tour
    private static IBrush ShotColor(string type) => type switch
    {
        "BasicTower"  => Brushes.DeepSkyBlue,
        "SplashTower" => Brushes.OrangeRed,
        "SlowTower"   => Brushes.MediumPurple,
        _             => Brushes.White
    };
}
