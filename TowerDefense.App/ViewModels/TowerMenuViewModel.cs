using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TowerDefense.Core.Interfaces;
using TowerDefense.Core.Services;
using TowerDefense.Core.Targeting;

namespace TowerDefense.App.ViewModels;

public partial class TowerMenuViewModel : ViewModelBase
{
    private readonly TowerPlacement _placement;  // Les règles d'achat / amélioration / vente (ta classe du Core)

    public IReadOnlyList<ITargetingStrategy> Strategies { get; } = new ITargetingStrategy[]
    {
        new ClosestTargeting(), new WeakestTargeting(), new FurthestTargeting()
    };

    //la tour selectionné
    [ObservableProperty] private TowerViewModel? _selected;
    [ObservableProperty] private string _message = "";  //affiche un message d'erreur

    //anonce qu'une tour a ete vendu pour qu'elle disparaisse
    public event Action<TowerViewModel>? TowerSold;
    public TowerMenuViewModel(TowerPlacement placement) => _placement = placement;

    //Textes affiche dans le panneau

    // Le panneau n'est visible que si une tour est sélectionnée
    public bool HasSelection => Selected is not null;

    // "is null ? ... : ..." : si rien n'est sélectionné, texte vide
    public string Title => Selected is null ? "" : $"{Selected.Type} (niveau {Selected.Tower.Level})";

    // Texte du bouton Améliorer : prix, ou "Niveau maximum"
    public string UpgradeText => Selected is null ? "" :
        Selected.Tower.CanUpgrade ? $"Améliorer ({Selected.Tower.UpgradeCost} or)" : "Niveau maximum";

    // Texte du bouton Vendre : montant remboursé
    public string SellText => Selected is null ? "" : $"Vendre (+{Selected.Tower.SellValue} or)";

    // Nom du ciblage actuel de la tour sélectionnée ("?." : ne plante pas si null)
    public string CurrentTargeting => Selected?.Tower.TargetingStrategy.Name ?? "";

    public string DamageText => Selected is null ? "" : $"Dégâts : {Selected.Tower.Damage:F1}";
    public string FireRateText => Selected is null ? "" : $"Cadence : {Selected.Tower.FireRate:F2} tirs/s";
    public string RangeText => Selected is null ? "" : $"Portée : {Selected.Tower.Range:F1} cases";
    public string DpsText => Selected is null ? "" : $"DPS : {Selected.Tower.Damage * Selected.Tower.FireRate:F1}";

    partial void OnSelectedChanged(TowerViewModel? value) => Refresh();
    //bouton

    // [RelayCommand] génère "UpgradeCommand", que le bouton de la vue appellera
    [RelayCommand]
    private void Upgrade()
    {
        if(Selected is null) return; 
        var tower = Selected.Tower;

        // TryUpgrade (Core) vérifie le niveau max et l'or, retire l'or, améliore
        if(_placement.TryUpgrade(tower))
            Message = "";   //succès
        else 
            Message = tower.CanUpgrade ? "Pas assez d'or" : "Niveau maximum";   // échec

        Selected.Refresh(); //met a jour le dessin de la tour
        Refresh(); //met ajour les textes du panneau
    }

    [RelayCommand]
    private void Sell()
    {
        if (Selected is null) return;

        var sold = Selected;          // on garde une référence avant de la vider
        _placement.Sell(sold.Tower); // rend l'or et retire la tour du jeu (Core)
        Selected = null;
        TowerSold?.Invoke(sold);   // annonce la vente (le plateau retire le dessin)
    }

    // Le paramètre est la stratégie du bouton cliqué
    [RelayCommand]
    private void SetTargeting(ITargetingStrategy? strategy)
    {
        if (Selected is null || strategy is null) return;

        Selected.Tower.TargetingStrategy = strategy;      // changement EN COURS DE PARTIE
        OnPropertyChanged(nameof(CurrentTargeting));      // le texte du ciblage actuel change
    }

    private void Refresh()
    {
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(UpgradeText));
        OnPropertyChanged(nameof(SellText));
        OnPropertyChanged(nameof(CurrentTargeting));
        OnPropertyChanged(nameof(DamageText));    
        OnPropertyChanged(nameof(FireRateText));   
        OnPropertyChanged(nameof(RangeText));       
        OnPropertyChanged(nameof(DpsText));         
    }
}
