using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core.Interfaces;

namespace TowerDefense.App.ViewModels;

public partial class TowerViewModel : ViewModelBase
{
    //taille d'une case en pixels
    public const double CellSize = TileViewModel.TileSize;

    public ITower Tower { get; }
    public TowerViewModel(ITower tower) => Tower = tower;

    //position de la case en pixels
    public double Left => Tower.Position.X * CellSize; //converti cases en pixel
    public double Top => Tower.Position.Y * CellSize;

    // Taille du carré dessiné (une case)
    public double Size => CellSize;

    //cercle de portée
    public double RangeDiameter => Tower.Range * 2 * CellSize;
    public double RangeLeft => (Tower.Position.X + 0.5) * CellSize - Tower.Range * CellSize;
    public double RangeTop => (Tower.Position.Y + 0.5) * CellSize - Tower.Range * CellSize;

    public string Type => Tower.Type; //nom de la tour
    public int Level => Tower.Level; //niveau de la tour

    //une couleur différente par type de tour
    public IBrush Fill => Tower.Type switch
    {
        "BasicTower" => Brushes.SteelBlue,
        "SplashTower" => Brushes.OrangeRed,
        "SlowTower" => Brushes.MediumPurple,
        _ => Brushes.Gray
    };

    //A appeler apres amelioration pour mettre a jour l'interface utilisateur
    public void Refresh()
    {
        OnPropertyChanged(nameof(Level));
        OnPropertyChanged(nameof(RangeDiameter));
        OnPropertyChanged(nameof(RangeLeft));
        OnPropertyChanged(nameof(RangeTop));
    }
}