using Avalonia.Controls;
using Avalonia.Interactivity;
using TowerDefense.App.ViewModels;
using TowerDefense.Core.Interfaces;

namespace TowerDefense.App.Views;

public partial class TowerMenuView : UserControl
{
    public TowerMenuView()
    {
        InitializeComponent();
    }

    // Clic sur un bouton de ciblage : on retrouve la stratégie du bouton
    // (son DataContext) et on la passe à la commande du ViewModel
    private void OnStrategyClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TowerBoardViewModel board
            && sender is Button { DataContext: ITargetingStrategy strategy })
        {
            board.Menu.SetTargetingCommand.Execute(strategy);
        }
    }
}
