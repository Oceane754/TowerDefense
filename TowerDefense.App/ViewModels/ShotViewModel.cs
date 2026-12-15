using Avalonia;
using Avalonia.Media;

namespace TowerDefense.App.ViewModels;

// Un trait de tir à dessiner : d'où il part, où il arrive, de quelle couleur
public class ShotViewModel
{
    public Point Start { get; }
    public Point End { get; }
    public IBrush Stroke { get; }

    public ShotViewModel(Point start, Point end, IBrush stroke)
    {
        Start = start;
        End = end;
        Stroke = stroke;
    }
}