using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core.models;

namespace TowerDefense.App.ViewModels;

public partial class HudViewModel : ViewModelBase
{
    [ObservableProperty] private int _gold; //genere la propriete Gold
    [ObservableProperty] private int _baseHealth; //genere la propriete BaseHealth

    public int BaseMaxHealth { get; } 

    public HudViewModel(GameState state)
    {
        Gold = state.Gold;
        BaseHealth = state.BaseHealth;
        BaseMaxHealth = state.BaseMaxHealth;

        //on s'abonne aux changements de l'état du jeu pour mettre à jour l'interface utilisateur
        state.GoldChanged += gold => Gold = gold;
        state.BaseDamaged += health => BaseHealth = health;
    }
}