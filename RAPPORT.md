# Rapport – Projet Tower Defense

## 1. Introduction
_Ensemble_

## 2. Fonctionnalité supplémentaire : Boss final
Pour corser la fin de partie, on a ajouté un boss final de 1500 PV qui n'arrive qu'après les cinq premières vagues. À ce stade du jeu, le joueur possède déjà plusieurs tours très améliorées, ce qui faisait qu'un seul boss encaissait trop de dégâts d'un coup. Il tombait beaucoup trop vite. Pour garder un vrai défi, la vague 6 envoie donc deux boss en même temps afin de mieux répartir les tirs. En plus de sa grande résistance, le boss accélère dès qu'il passe sous la barre des 50 % de PV. Cela oblige le joueur à réagir en direct au lieu de compter uniquement sur son placement initial.

## 3. Architecture générale
- Solution en 3 projets : `TowerDefense.Core` (logique du jeu, sans Avalonia), `TowerDefense.App` (interface Avalonia, MVVM), `TowerDefense.Tests` (tests unitaires du Core).
- Le Core ne dépend pas d'Avalonia : toute la logique peut être testée sans interface.
- Flux d'affichage de la carte : `map.json` → `MapLoader` → `Map` (Core) → `MapViewModel` / `TileViewModel` (App) → `MapView.axaml`.
- Boucle de jeu : le `DispatcherTimer` (App) déclenche ~60 ticks par seconde ; à chaque tick, `MainViewModel` mesure le temps écoulé (`Stopwatch`) et appelle `GameLoop.Update(deltaTime)` (Core), qui met à jour chaque `IGameObject`.

## 4. Diagrammes
### 4.1 Diagramme de classes
```mermaid
classDiagram
    direction TB

    class IGameObject {
        <<interface>>
    }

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
    class WaveManager
    class GameLoop
    class GameState

    class IScoreStore {
        <<interface>>
    }
    class JsonScoreStore

    IGameObject <|-- ITower
    IGameObject <|-- IEnemy
    IGameObject <|.. WaveManager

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

    IScoreStore <|.. JsonScoreStore

    TowerBase --> ITargetingStrategy : cible via
    SlowTower ..> IStatusEffect : applique
    Enemy o-- IStatusEffect : effets actifs
    TowerRegistry ..> ITower : fabrique
    EnemyFactory ..> IEnemy : fabrique
    TowerPlacement ..> ITower : construit, améliore, vend
    TowerPlacement --> GameState : or et tours
    WaveManager --> EnemyFactory : fabrique via
    WaveManager --> GameState : ajoute les ennemis
    GameLoop o-- IGameObject : met à jour
    GameState o-- IEnemy
    GameState o-- ITower
```
Ce diagramme résume les classes clés du jeu. Les interfaces posent les contrats entre les différents modules.
Les tours héritent de TowerBase. Cette classe abstraite fixe le déroulement et laisse Fire à chaque tour (Template Method). Pour viser, chacune s'appuie sur une stratégie interchangeable (Strategy).
Les ennemis héritent de Enemy. Ils gardent leur liste d'effets de statut par composition.
Côté création, TowerRegistry et EnemyFactory fabriquent les tours et les ennemis (Factory). WaveManager est un IGameObject mis à jour par la GameLoop. Il appelle la fabrique pour lancer les vagues et ajoute les ennemis au GameState.
TowerPlacement gère l'achat, l'amélioration et la revente sur ce même état. Les scores passent, eux, par l'interface IScoreStore.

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
Une tour doit pouvoir viser selon plusieurs critères : l'ennemi le plus proche, le plus faible ou le plus avancé sur le chemin. Le joueur doit aussi pouvoir en changer en plein match. Si on mettait tout ça dans un grand `switch`, on serait obligé de modifier la tour à chaque nouvelle règle.

Pour éviter ce problème, on utilise le pattern Strategy, qui permet d'isoler chaque algorithme pour le rendre interchangeable. Chaque règle de ciblage devient donc une classe qui implémente `ITargetingStrategy`, avec son nom et sa méthode de sélection. La tour garde simplement une référence vers la stratégie active et lui délègue le choix à partir des ennemis à portée. En cours de partie, un simple bouton permet alors de la remplacer à la volée, par exemple pour passer sur `WeakestTargeting`. Les trois classes (`ClosestTargeting`, `WeakestTargeting` et `FurthestTargeting`) ne diffèrent finalement que par leur critère de tri.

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
Toutes les tours héritent de TowerBase. Cette classe pose le cadre commun : cadence de tir, recherche des ennemis, choix de la cible, niveaux et revente. Seule la méthode Fire change selon la tour. C'est le pattern Template Method.
Pour ajouter une tour, il suffit de deux étapes :
- Créer une classe dérivée de TowerBase dans `TowerDefense.Core/Towers`. Elle fixe ses stats de départ, son nom et sa méthode Fire.
- L'ajouter dans `TowerRegistry()` pour relier son nom à sa fabrique.

Le menu « Construire » se remplit automatiquement depuis le registre. La tour est donc tout de suite jouable : achat, amélioration, revente et changement de cible en direct. Ni `TowerBase`, ni `TowerPlacement`, ni les autres tours ne changent.

## 8. Conclusion
_Ensemble_
