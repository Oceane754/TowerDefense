using Avalonia.Media;

namespace TowerDefense.App.ViewModels;

/// Représente une case de la carte, prête à être dessinée.

public class TileViewModel
{
    public const double TileSize = 40;

    public double Size => TileSize;

    public double Left { get; } 
    public double Top { get; } 
    public IBrush Fill { get; }

    public TileViewModel(int x, int y, IBrush fill)
    {
        Left = x * TileSize;
        Top = y * TileSize;
        Fill = fill;
    }
}