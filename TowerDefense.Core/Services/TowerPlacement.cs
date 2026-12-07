using TowerDefense.Core.Interfaces;   // pour ITower
using TowerDefense.Core.models;       // pour GameState

namespace TowerDefense.Core.Services;

// Cette classe contient les RÈGLES pour acheter, améliorer et revendre une tour.
// Elle ne sait ni dessiner, ni tirer : elle applique seulement les règles du jeu.
public class TowerPlacement
{
    // L'état du jeu (or, tours, ennemis). On le garde pour pouvoir le modifier.
    // readonly = on l'affecte une seule fois, dans le constructeur.
    private readonly GameState _state;

    // Constructeur : on donne le GameState à la création.
    // Exemple : new TowerPlacement(state)
    public TowerPlacement(GameState state)
    {
        _state = state;   // on range le GameState reçu dans le champ
    }

    // Renvoie true si la tour a été posée, false sinon.
    // "tileIsBuildable" : l'appelant nous dit si la case est constructible.
    public bool TryBuild(ITower tower, bool tileIsBuildable)
    {
        // "!" veut dire "non" : si la case n'est PAS constructible, on s'arrête.
        if (!tileIsBuildable) return false;

        // Règle 2 : on ne construit pas sur une case déjà occupée.
        // t => t.Position == tower.Position se lit "pour chaque tour t, est-elle à la même position ?"
        if (_state.Towers.Any(t => t.Position == tower.Position)) return false;

        // Règle 3 : le joueur doit avoir assez d'or.
        // TrySpendGold retire l'or ET renvoie false s'il n'y en a pas assez.
        if (!_state.TrySpendGold(tower.Cost)) return false;

        // Tout est bon : on ajoute la tour au jeu.
        _state.AddTower(tower);
        return true;   // succès
    }

    //amelioration de la tour : on renvoie true si l'amélioration a été faite, false sinon.
    public bool TryUpgrade(ITower tower)
    {
        // Déjà au niveau maximum : on refuse.
        if (!tower.CanUpgrade) return false;

        // Pas assez d'or pour l'amélioration : on refuse.
        if (!_state.TrySpendGold(tower.UpgradeCost)) return false;

        // Le joueur a payé : la tour s'améliore elle-même (niveau, dégâts, portée...).
        tower.Upgrade();
        return true;
    }

    //revenu de la tour : on renvoie true si la vente a été faite, false sinon.
    public void Sell(ITower tower)
    {
        // On rend l'or au joueur (70 % de ce qu'il a investi, calculé par la tour).
        _state.AddGold(tower.SellValue);

        // On retire la tour du jeu.
        _state.RemoveTower(tower);
    }

}