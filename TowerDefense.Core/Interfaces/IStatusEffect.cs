namespace TowerDefense.Core.Interfaces;

public interface IStatusEffect
{
    string Name { get; }
    double SpeedMultiplier { get; }  // 1.0 = vitesse normale, 0.5 = moitié moins vite
    bool IsExpired { get; }   // true quand l'effet est terminé
    void Update(double deltaTime); 
}