using Avalonia.Controls;
using Avalonia.Input;
using TowerDefense.App.ViewModels;

namespace TowerDefense.App.Views;

public partial class TowerLayerView : UserControl
{
    public TowerLayerView()
    {
        InitializeComponent();
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not TowerBoardViewModel board) return;

        var point = e.GetPosition(this);                      // clic en pixels
        int x = (int)(point.X / TileViewModel.TileSize);      // pixels -> colonne
        int y = (int)(point.Y / TileViewModel.TileSize);      // pixels -> ligne

        board.OnTileClicked(x, y);
    }
}
