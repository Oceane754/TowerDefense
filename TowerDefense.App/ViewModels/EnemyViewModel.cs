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

    // Part de PV restante, entre 0 (mort) et 1 (pleine vie).
    private double HealthRatio => Enemy.MaxHealth > 0 ? Enemy.Health / Enemy.MaxHealth : 0;

   public double HealthBarWidth => EnemySize * HealthRatio;

   // Couleur : vert au-dessus de 50 %, orange au-dessus de 25 %, rouge en dessous.
   public IBrush HealthBarColor =>
       HealthRatio > 0.5  ? Brushes.LimeGreen :
       HealthRatio > 0.25 ? Brushes.Orange :
                            Brushes.Red;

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
        OnPropertyChanged(nameof(HealthBarWidth));
        OnPropertyChanged(nameof(HealthBarColor));
        
    }

    private static IBrush ColorFor(string type) => type switch
    {
        "fast"    => Brushes.Gold,
        "armored" => Brushes.DimGray,
        "flying"  => Brushes.Crimson,
        "boss" => Brushes.Purple,
        _         => Brushes.Black
    };
}