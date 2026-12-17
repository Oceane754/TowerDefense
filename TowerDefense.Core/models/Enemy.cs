using TowerDefense.Core.Interfaces;

namespace TowerDefense.Core.models;

public abstract class Enemy : IEnemy
{
    // en unités de cases
    private readonly IReadOnlyList<Position> _path;

    // On commence à 1 car l'ennemi apparaît déjà sur _path[0] (le spawn).
    private int _targetIndex = 1;

    private readonly List<IStatusEffect> _effects = new();

    protected Enemy(IReadOnlyList<Position> path, double maxHealth, double speed, int reward, int baseDamage)
    {
        if (path.Count < 2)
            throw new ArgumentException("Le chemin doit contenir au moins 2 positions.", nameof(path));

        _path = path;
        Position = path[0];
        MaxHealth = maxHealth;
        Health = maxHealth;
        Speed = speed;
        Reward = reward;
        BaseDamage = baseDamage;
    }

    // Ce que chaque sous-classe doit ou peut redéfinir.
    public abstract string Type { get; }
    public virtual bool IsFlying => false;

    // État de l'ennemi
    public Position Position { get; private set; }
    public double Health { get; private set; }
    public double MaxHealth { get; }
    public bool IsAlive => Health > 0;

    public double Speed { get; }                    // vitesse de base, en cases par seconde
    public double SpeedMultiplier { get; private set; } = 1.0; // 1 = normal, 0.5 = ralenti de moitié

    public double DistanceTraveled { get; private set; } // utile pour le cibler "le plus avancé"
    public bool HasReachedBase { get; private set; }

    public int Reward { get; }      // or gagné quand on le tue
    public int BaseDamage { get; }  // dégâts infligés à la base s'il l'atteint

    // Comportement
    public void Update(double deltaTime)
    {
        if (!IsAlive || HasReachedBase) return;

        UpdateEffects(deltaTime);

        Move(Speed * SpeedMultiplier * SpeedBonus * deltaTime);
    }

    private void Move(double distance)
    {
        while (distance > 0 && !HasReachedBase)
        {
            Position target = _path[_targetIndex];
            double distanceToTarget = Position.DistanceTo(target);

            if (distance < distanceToTarget)
            {
                // On n'atteint pas la case visée : on avance d'une fraction du trajet.
                double ratio = distance / distanceToTarget;
                Position = new Position(
                    Position.X + (target.X - Position.X) * ratio,
                    Position.Y + (target.Y - Position.Y) * ratio);
                DistanceTraveled += distance;
                distance = 0;
            }
            else
            {
                // On atteint (ou dépasse) la case visée : on s'y place, on vise la suivante.
                Position = target;
                DistanceTraveled += distanceToTarget;
                distance -= distanceToTarget;
                _targetIndex++;

                if (_targetIndex >= _path.Count)
                    HasReachedBase = true;
            }
        }
    }

    public void TakeDamage(double amount)
    {
        if (!IsAlive || amount <= 0) return;

        Health = Math.Max(0, Health - ReduceDamage(amount)); // vérification des PV.
    }

    protected virtual double ReduceDamage(double amount) => amount;
    protected virtual double SpeedBonus => 1.0;

    public void ApplyEffect(IStatusEffect effect) => _effects.Add(effect);


    /// Appelée à chaque tick, avant le déplacement.
    private void UpdateEffects(double deltaTime)
    {
        foreach (IStatusEffect effect in _effects)
        {
            effect.Update(deltaTime);
        }

        _effects.RemoveAll(e => e.IsExpired);

        double multiplier = 1.0;
        foreach (IStatusEffect effect in _effects)
        {
            multiplier = Math.Min(multiplier, effect.SpeedMultiplier);
        }
        SpeedMultiplier = multiplier;
    }
}