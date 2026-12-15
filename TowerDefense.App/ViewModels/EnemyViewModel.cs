using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core.Interfaces;

namespace TowerDefense.App.ViewModels;

/// Représente UN ennemi à dessiner.
public partial class EnemyViewModel : ViewModelBase
{
    public const double EnemySize = 24;

    public IEnemy Enemy { get; }

    public double Size => EnemySize;

    public IBrush Fill { get; }

    // La position change à chaque tick : [ObservableProperty] génère le code
    // qui prévient la vue, pour qu'elle redessine le rond au bon endroit.
    [ObservableProperty]
    public partial double Left { get; set; }

    [ObservableProperty]
    public partial double Top { get; set; }

    public EnemyViewModel(IEnemy enemy)
    {
        Enemy = enemy;
        Fill = ColorFor(enemy.Type);
        Refresh(); // position de départ
    }

    public void Refresh()
    {
        // Pour que le rond soit centré dans la case.
        double offset = (TileViewModel.TileSize - EnemySize) / 2;

        Left = Enemy.Position.X * TileViewModel.TileSize + offset;
        Top = Enemy.Position.Y * TileViewModel.TileSize + offset;
    }

    private static IBrush ColorFor(string type) => type switch
    {
        "fast"    => Brushes.Gold,
        "armored" => Brushes.DimGray,
        "flying"  => Brushes.Crimson,
        _         => Brushes.Black
    };
}