using TowerDefense.Core.Interfaces;

namespace TowerDefense.Core.Effects;

public class SlowEffect : IStatusEffect
{
    private double _remaining;   // secondes restantes avant la fin de l'effet
    public SlowEffect(double factor, double duration) // factor : 0.5 = l'ennemi va à 50 % de sa vitesse
    {
        SpeedMultiplier = factor;
        _remaining = duration;
    }

    public string Name => "Ralentissement";
    public double SpeedMultiplier { get; }
    public bool IsExpired => _remaining <= 0;
    public void Update(double deltaTime) => _remaining -= deltaTime;
}