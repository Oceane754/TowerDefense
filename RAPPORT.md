# Rapport – Projet Tower Defense

## 1. Introduction
_Ensemble_

## 2. Fonctionnalité supplémentaire : effets de statut
_Pauline_

## 3. Architecture générale
- Solution en 3 projets : `TowerDefense.Core` (logique du jeu, sans Avalonia), `TowerDefense.App` (interface Avalonia, MVVM), `TowerDefense.Tests` (tests unitaires du Core).
- Le Core ne dépend pas d'Avalonia : toute la logique peut être testée sans interface.
- Flux d'affichage de la carte : `map.json` → `MapLoader` → `Map` (Core) → `MapViewModel` / `TileViewModel` (App) → `MapView.axaml`.
- Boucle de jeu : le `DispatcherTimer` (App) déclenche ~60 ticks par seconde ; à chaque tick, `MainViewModel` mesure le temps écoulé (`Stopwatch`) et appelle `GameLoop.Update(deltaTime)` (Core), qui met à jour chaque `IGameObject`.

## 4. Diagrammes
### 4.1 Diagramme de classes
_Pauline_
```mermaid
classDiagram
    direction TB

    class IGameObject {
        <<interface>>
        +Update(deltaTime)
    }
    class IEnemy {
        <<interface>>
        +Health
        +IsAlive
        +DistanceTraveled
        +TakeDamage(amount)
        +ApplyEffect(effect)
    }
    class ITower {
        <<interface>>
        +Range
        +Damage
        +FireRate
        +Level
        +TargetingStrategy
        +Fired event
        +Upgrade()
    }
    class ITargetingStrategy {
        <<interface>>
        +SelectTarget(tower, enemies)
    }
    class IStatusEffect {
        <<interface>>
        +SpeedMultiplier
        +IsExpired
        +Update(deltaTime)
    }

    class TowerBase {
        <<abstract>>
        +Update(deltaTime)
        #Fire(target)*
    }
    class BasicTower
    class SplashTower
    class SlowTower

    class ClosestTargeting
    class WeakestTargeting
    class FurthestTargeting
    class SlowEffect

    class Enemy {
        <<abstract>>
    }

    class TowerRegistry {
        +Register(type, factory)
        +Create(type, position, state)
    }
    class TowerPlacement {
        +TryBuild(tower, tileIsBuildable)
        +TryUpgrade(tower)
        +Sell(tower)
    }
    class GameState {
        +Gold
        +Enemies
        +Towers
    }

    IGameObject <|-- IEnemy
    IGameObject <|-- ITower
    ITower <|.. TowerBase
    TowerBase <|-- BasicTower
    TowerBase <|-- SplashTower
    TowerBase <|-- SlowTower
    ITargetingStrategy <|.. ClosestTargeting
    ITargetingStrategy <|.. WeakestTargeting
    ITargetingStrategy <|.. FurthestTargeting
    IStatusEffect <|.. SlowEffect
    IEnemy <|.. Enemy

    TowerBase --> ITargetingStrategy : cible via
    TowerBase --> GameState : lit les ennemis
    SlowTower ..> IStatusEffect : applique
    Enemy o-- IStatusEffect : effets actifs
    TowerRegistry ..> ITower : fabrique
    TowerPlacement --> GameState : or et tours
    TowerPlacement ..> ITower : construit, améliore, vend
    GameState o-- IEnemy
    GameState o-- ITower
```
Ce diagramme présente l'architecture de nos tours. Tout repose sur trois contrats : ITower, ITargetingStrategy et IStatusEffect.
Les trois types de tours héritent de la classe abstraite TowerBase. Elle regroupe toute la logique commune : la cadence de tir, le choix de la cible, les améliorations et la revente. Chaque tour n'a donc plus qu'à définir sa propre méthode Fire.
Pour viser, les tours s'appuient sur une stratégie interchangeable. On a le choix entre trois options : ClosestTargeting, WeakestTargeting et FurthestTargeting. De son côté, la SlowTower applique des effets de statut aux ennemis, qui tiennent eux-mêmes leur liste à jour.
Enfin, deux classes gèrent le cycle de vie : TowerRegistry crée les tours à partir de leur nom, tandis que TowerPlacement applique les règles d'achat, d'amélioration et de revente dans le GameState.

```mermaid
classDiagram
    direction TB

    class ITower {
        <<interface>>
    }
    class TowerBase {
        <<abstract>>
        #Fire(target)*
    }
    class BasicTower
    class SplashTower
    class SlowTower

    class ITargetingStrategy {
        <<interface>>
    }
    class ClosestTargeting
    class WeakestTargeting
    class FurthestTargeting

    class IStatusEffect {
        <<interface>>
    }
    class SlowEffect

    class IEnemy {
        <<interface>>
    }
    class Enemy {
        <<abstract>>
    }
    class FastEnemy
    class ArmoredEnemy
    class FlyingEnemy
    class BossEnemy

    class TowerRegistry
    class TowerPlacement
    class EnemyFactory

    ITower <|.. TowerBase
    TowerBase <|-- BasicTower
    TowerBase <|-- SplashTower
    TowerBase <|-- SlowTower

    ITargetingStrategy <|.. ClosestTargeting
    ITargetingStrategy <|.. WeakestTargeting
    ITargetingStrategy <|.. FurthestTargeting
    IStatusEffect <|.. SlowEffect

    IEnemy <|.. Enemy
    Enemy <|-- FastEnemy
    Enemy <|-- ArmoredEnemy
    Enemy <|-- FlyingEnemy
    Enemy <|-- BossEnemy

    TowerBase --> ITargetingStrategy : cible via
    SlowTower ..> IStatusEffect : applique
    Enemy o-- IStatusEffect : effets actifs
    TowerRegistry ..> ITower : fabrique
    EnemyFactory ..> IEnemy : fabrique
    TowerPlacement ..> ITower : construit, améliore, vend
```

### 4.2 Diagramme de séquences : un tick de la boucle de jeu
_Océane_

### 4.3 Diagramme d'activité : déroulement d'une vague
_Océane_

## 5. Design patterns
### 5.1 Factory – création des ennemis
Le jeu TowerDefense contient 3 types d'ennemis différents (résistant, rapide et volant). Le fichier générant les vagues d'ennemis ne contient que les mots-clés (armored, fast, flying), il faut pouvoir créer, à partir de ces mots clés, des objets IEnemy. La solution est de créer une classe dont le seul travail est de fabriquer des ennemis.

### 5.2 Observer – événements du jeu vers le ViewModel
- Déjà utilisé côté App : l'événement `Tick` du `DispatcherTimer`, auquel `MainViewModel` s'abonne avec `+=`.
- Prévu dans le Core : `EnemyKilled`, `BaseDamaged`, `WaveStarted` (dans `GameState`).
- 

### 5.3 Strategy – ciblage des tours
_Pauline_

### 5.4 Decorator / composition – effets de statut
_Pauline_

## 6. Principes SOLID
### S – Responsabilité unique
- `MapLoader` lit le JSON, `Map` représente la carte, `MapViewModel` / `TileViewModel` la traduisent pour l'affichage.
- `GameLoop` fait avancer le temps, le `DispatcherTimer` donne le rythme, `MainViewModel` coordonne.

### O – Ouvert/fermé
- Les cartes sont définies dans `Config/map.json` : on peut ajouter ou agrandir une carte sans modifier le code.
- Ajouter un nouvel objet de jeu (ennemi, tour, projectile) ne demande pas de modifier `GameLoop`.
- La classe `Enemy` ne connaît que l'interface `IStatusEffect` : on peut ajouter ou retirer des effets sans modifier la classe.
- La classe `EnemyFactory` ne doit pas être modifiée pour ajouter un nouveau type d'ennemi.

### D – Inversion des dépendances
- `GameLoop` dépend de l'interface `IGameObject`, pas des classes concrètes (`Enemy`, `Tower`…).
- `Enemy` dépend de l'interface `IStatusEffect`.
- `JsonScoreStore`dépend de l'interface `IScoreStore`.

### Autres notions du cours utilisées
- Encapsulation : le tableau des cases de `Map` est privé, accessible seulement via `GetTile`, `IsInside`, `IsBuildable`. Les PV et la position sont privés dans `Enemy`.
- Immuabilité : `TileViewModel` n'a que des propriétés en lecture seule.
- Membre de classe : `TileViewModel.TileSize` (constante commune à toutes les cases).
- Classe abstraite : `Enemy`
- Héritage/Polymorphisme : `ArmoredEnemy`, `FlyingEnemy`

## 7. Extensibilité
### 7.1 Ajouter un nouveau type d'ennemi
L'extensibilité du code permet d'ajouter un nouveau type d'ennemi en suivant ces 3 étapes :
- Ajouter une classe dans `TowerDefense.Core/models`.
- Ajouter une ligne de code `factory.Register()` prenant en paramètre un chemin et des stats dans le fichier `EnemyFactory`.
- Ajouter une entrée dans le fichier `enemies.json`.

### 7.2 Ajouter un nouveau type de tour
_Pauline_

## 8. Conclusion
_Ensemble_
