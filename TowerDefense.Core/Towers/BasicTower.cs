using TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;
using TowerDefense.Core.Targeting;

namespace TowerDefense.Core.Towers;

public class BasicTower : ITower
{
    private readonly GameState _state;   // l'état du jeu, pour connaître les ennemis (readonly = fixé une seule fois)
    private double _timeSinceLastShot;   // secondes écoulées depuis le dernier tir
    private int _invested;               // or total dépensé sur cette tour (achat + améliorations)

//constructeur
    public BasicTower(Position position, GameState state)
    {
        Position = position;
        _state = state;
        _invested = Cost;  // prix d'achat initial
        TargetingStrategy = new ClosestTargeting();
        _timeSinceLastShot = 1.0 / FireRate;   // prête à tirer dès la pose
    }

    //propriétés
    public string Type => "BasicTower";
     public Position Position { get; }                 // où est la tour (lecture seule, ne change jamais)

     public double Range {get; private set;} = 3.0;                       // portée de la tour
     public double Damage {get; private set;} = 10.0;                     // dégâts par tir
     public double FireRate {get; private set;} = 1.0;                    // tirs par seconde

     public int Level { get; private set; } = 1;      // niveau actuel, on commence au niveau 1
     public bool CanUpgrade => Level < 5;             

     public int Cost => 50;                           // prix d'achat
     public int UpgradeCost => Cost * Level;          // prix de l'amélioration : 50 au niveau 1, 100 au niveau 2
     public int SellValue => (int)(_invested * 0.7);  // revente = 70 % de l'investi, converti en entier

     public ITargetingStrategy TargetingStrategy { get; set; }   // lecture ET modification : on peut changer de ciblage en partie
     public IEnemy? CurrentTarget { get; private set; }          // l'ennemi visé en ce moment

     //update 

      public void Update(double deltaTime)
    {
        _timeSinceLastShot += deltaTime;
        var inRange = _state.Enemies                                              // on part de tous les ennemis du jeu
            .Where(e => e.IsAlive && e.Position.DistanceTo(Position) <= Range)   // on garde ceux qui sont vivants ET à portée
            .ToList();                                                            // on transforme le résultat en liste

        CurrentTarget = TargetingStrategy.SelectTarget(this, inRange);          // on choisit un ennemi à viser selon la stratégie
        
        if (CurrentTarget != null && _timeSinceLastShot >= 1.0 / FireRate)      // si on a un ennemi à viser ET qu'on peut tirer
        {
            CurrentTarget.TakeDamage(Damage);                                    // on inflige les dégâts
            _timeSinceLastShot = 0;                                              // on réinitialise le temps depuis le dernier tir
        }
    }

    //amélioration de la tour

    public void Upgrade()
    {
        if (!CanUpgrade) return;  // si on ne peut pas améliorer, on sort

        _invested += UpgradeCost; // on ajoute le coût de l'amélioration à l'investi total
        Level++;                  // on augmente le niveau

        // on améliore les caractéristiques de la tour
        Range *= 1.1;             // +10 % de portée
        Damage *= 1.2;            // +20 % de dégâts
        FireRate *= 1.15;         // +15 % de cadence
    }

}
