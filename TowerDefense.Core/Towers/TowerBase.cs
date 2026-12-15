using TowerDefense.Core.Interfaces;
using TowerDefense.Core.models;
using TowerDefense.Core.Targeting;

namespace TowerDefense.Core.Towers;

// "abstract" : on ne peut pas faire new TowerBase().
public abstract class TowerBase : ITower 
{
    private double _timeSinceLastShot;  // secondes écoulées depuis le dernier tir
    private int _invested; // or total dépensé (achat + améliorations)

    protected GameState State;  // l'état du jeu, pour connaître les ennemis (readonly = fixé une seule fois)

    //constructeur
    protected TowerBase(Position position, GameState state,
                        int cost, double range, double damage, double fireRate)
    {
        Position = position;
        State = state;
        Cost = cost;
        Range = range;
        Damage = damage;
        FireRate = fireRate;
        _invested = cost;                          // au départ : le prix d'achat
        TargetingStrategy = new ClosestTargeting();   // ciblage par défaut
        _timeSinceLastShot = 1.0 / fireRate;       // prête à tirer dès la pose
    }

    // "abstract" : chaque tour DOIT donner son nom
    public abstract string Type { get; }

    public Position Position { get; }
    public double Range { get; private set; }
    public double Damage { get; private set; }
    public double FireRate { get; private set; }

    public int Level { get; private set; } = 1;
    public bool CanUpgrade => Level < 5;

    public int Cost { get; }
    public int UpgradeCost => Cost * Level;
    public int SellValue => _invested * 7 / 10;    // 70 % en entiers : pas d'erreur d'arrondi

    public ITargetingStrategy TargetingStrategy { get; set; }
    public IEnemy? CurrentTarget { get; private set; }
    public event Action<ITower, IEnemy>? Fired;

    public void Update(double deltaTime)
    {
        _timeSinceLastShot += deltaTime; //(1)

        var inRange = State.Enemies   //(2) 
            .Where(e => e.IsAlive && e.Position.DistanceTo(Position) <= Range)
            .ToList();

        CurrentTarget = TargetingStrategy.SelectTarget(this, inRange); //(3)

        // pas de cible OU tour pas encore rechargée : on sort sans tirer
        if (CurrentTarget is null || _timeSinceLastShot < 1.0 / FireRate) return;

        Fire(CurrentTarget); //(4) seule etape qui change d'une tour à l'autre
        Fired?.Invoke(this, CurrentTarget);
        
        _timeSinceLastShot = 0; //(5)
    }

    protected abstract void Fire(IEnemy target); // chaque tour a sa propre façon de tirer

    //amélioration de la tour
    public void Upgrade()
    {
        if (!CanUpgrade) return;  // si on ne peut pas améliorer, on sort

        _invested += UpgradeCost; // on ajoute le coût de l'amélioration à l'investi total
        Level++;

        Range *= 1.1;
        Damage *= 1.2;
        FireRate *= 1.15;
    }
}