using System.Collections.Generic;
using Avalonia.Media;
using TowerDefense.Core.models;

namespace TowerDefense.App.ViewModels;

/// ViewModel de la carte entière.
/// Reçoit la Map du Core et produit la liste des cases à dessiner et la taille totale de la carte en pixels.

public class MapViewModel
{
    public IReadOnlyList<TileViewModel> Tiles { get; }

    // Taille totale en pixels
    public double Width { get; }
    public double Height { get; }

    public MapViewModel(Map map)
    {
        var tiles = new List<TileViewModel>();

        for (int x = 0; x < map.Width; x++)
        {
            for (int y = 0; y < map.Height; y++)
            {

                TileType type = map.GetTile(x, y);
                tiles.Add(new TileViewModel(x, y, ColorFor(type)));
            }
        }

        Tiles = tiles;
        Width = map.Width * TileViewModel.TileSize;
        Height = map.Height * TileViewModel.TileSize;
    }

    /// Traduit un type de case en couleur.
    
    private static IBrush ColorFor(TileType type) => type switch
    {
        TileType.Buildable => Brushes.LightGreen,   
        TileType.Path      => Brushes.SandyBrown,   
        TileType.Spawn     => Brushes.MediumPurple, 
        TileType.Base      => Brushes.SteelBlue,    
        _                  => Brushes.Gray          // ne devrait pas apparaître.
    };
}