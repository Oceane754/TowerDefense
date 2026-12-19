# Rapport – Projet Tower Defense

## 1. Introduction
Ce projet a été réalisé dans le cadre du cours de programmation orientée objet. L'objectif était de développer un jeu de type Tower Defense en C# avec Avalonia UI. 

Le Tower Defense est un jeu de stratégie. Des vagues d'ennemis avancent le long d'un chemin vers la base du joueur, qui doit les arrêter. Pour cela, le joueur dispose d'un peu d'or, qu'il dépense pour construire des tours. Il gagne de l'or en éliminant des ennemis, et peut améliorer ou revendre ses tours. La partie est gagnée lorsque toutes les vagues d'ennemis sont éliminées, et perdue lorsque la base est détruite.

Notre jeu propose 3 types de tours (tir simple, dégâts de zone, ralentissement) et 4 types d'ennemis (rapide, blindé, volant, boss final). Les vagues, les cartes et les statistiques des ennemis sont lues dans des fichiers JSON. Les meilleurs scores sont sauvegardés.

Le sujet impose deux contraintes de conception. La logique du jeu doit être séparée de l'interface, pour être testable sans Avalonia. Il doit aussi être facile d'ajouter de nouveaux types de tours, d'ennemis ou de cartes sans modifier l'existant. Nous avons donc séparé le projet en trois parties (logique, interface MVVM, tests) et utilisé plusieurs design patterns.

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
Les tours héritent de `TowerBase`. Cette classe abstraite fixe le déroulement et laisse `Fire` à chaque tour (Template Method). Pour viser, chacune s'appuie sur une stratégie interchangeable (Strategy).
Les ennemis héritent de `Enemy`. Ils gardent leur liste d'effets de statut par composition.
Côté création, `TowerRegistry` et `EnemyFactory` fabriquent les tours et les ennemis (Factory). `WaveManager` est un `IGameObject` mis à jour par la `GameLoop`. Il appelle la fabrique pour lancer les vagues et ajoute les ennemis au `GameState`.
`TowerPlacement` gère l'achat, l'amélioration et la revente sur ce même état. Les scores passent, eux, par l'interface `IScoreStore`.

### 4.2 Diagramme de séquences : un tick de la boucle de jeu

Ce diagramme montre ce qui se passe à chaque tick, environ 60 fois par seconde.

```mermaid
sequenceDiagram
    autonumber
    participant T as DispatcherTimer
    participant VM as MainViewModel
    participant GL as GameLoop
    participant WM as WaveManager
    participant F as EnemyFactory
    participant E as Enemy
    participant TW as Towers
    participant GS as GameState
    participant HUD as HudViewModel

    T->>VM: Tick (toutes les 16 ms)
    VM->>GS: Status
    alt partie terminée
        VM->>T: Stop()
    else partie en cours
        VM->>VM: deltaTime = temps écoulé (Stopwatch)
        VM->>GL: Update(deltaTime)
        GL->>WM: Update(deltaTime)
        opt moment de faire apparaître un ennemi
            WM->>F: Create(type)
            F-->>WM: nouvel IEnemy
            WM->>GS: AddEnemy(ennemi)
            WM-->>VM: EnemySpawned(ennemi)
            VM->>GL: Add(ennemi)
            VM->>VM: Enemies.Add(EnemyViewModel)
        end
        loop pour chaque ennemi
            GL->>E: Update(deltaTime)
            E->>E: effets de statut puis Move()
        end
        loop pour chaque tour
            GL->>TW: Update(deltaTime)
            TW->>E: TakeDamage(dégâts)
        end
        VM->>VM: RefreshEnemies()
        loop pour chaque EnemyViewModel
            alt ennemi mort
                VM->>GS: RegisterEnemyKilled(ennemi)
                GS-->>HUD: GoldChanged(or)
                VM->>GL: Remove(ennemi)
            else ennemi arrivé à la base
                VM->>GS: DamageBase(ennemi)
                GS-->>HUD: BaseDamaged(PV)
                opt PV de la base à 0
                    GS-->>VM: GamesOver(Lost)
                end
                VM->>GL: Remove(ennemi)
            else ennemi toujours en jeu
                VM->>VM: Refresh() (position, barre de vie)
            end
        end
        VM->>VM: RefreshInfoText() (vague, temps)
    end
```

**Déroulement :**
1. Le `DispatcherTimer` (Avalonia) déclenche l'événement `Tick`. Le `MainViewModel` y est abonné.
2. Si la partie est terminée, le timer est arrêté. Sinon, le `MainViewModel` mesure
   le temps réel écoulé depuis le tick précédent (`deltaTime`) avec un `Stopwatch`.
3. La `GameLoop` (Core) appelle `Update(deltaTime)` sur chaque `IGameObject`, dans l'ordre d'ajout :
   - le `WaveManager` décide s'il faut faire apparaître un ennemi. Si oui, il le fait fabriquer
     par l'`EnemyFactory` (pattern Factory), l'ajoute au `GameState`, puis déclenche l'événement
     `EnemySpawned` (pattern Observer). Le `MainViewModel` ajoute alors l'ennemi à la boucle et à l'écran ;
   - chaque ennemi met à jour ses effets de statut, puis avance de `vitesse × deltaTime` le long du chemin ;
   - chaque tour choisit une cible et lui inflige des dégâts
4. Le `MainViewModel` parcourt les ennemis affichés :
   - un ennemi mort est compté par le `GameState` (or et score), qui déclenche `GoldChanged` vers le HUD ;
   - un ennemi arrivé à la base abîme la base : `BaseDamaged` met à jour le HUD,
     et `GamesOver` est déclenché si les PV tombent à 0 ;
   - les autres ennemis mettent à jour leur position en pixels et leur barre de vie.
5. Le texte d'information (vague, temps) est mis à jour.

Le Core (`GameLoop`, `WaveManager`, `Enemy`, `GameState`) ne connaît pas l'interface :
il communique avec les ViewModels uniquement par des événements.

### 4.3 Diagramme d'activité : déroulement d'une vague

Ce diagramme montre le déroulement d'une partie, vague après vague,
jusqu'à la victoire ou la défaite.

```mermaid
flowchart TD
    A([Début de la partie]) --> B["Pause entre les vagues<br/>(décompte de TimeBetweenWaves)<br/>la joueuse construit ses tours"]
    B --> C{Pause terminée ?}
    C -- non --> B
    C -- oui --> D["Démarrer la vague suivante<br/>GameState.StartWave"]
    D --> E["Les ennemis avancent,<br/>les tours tirent"]
    E --> F{"Reste-t-il des ennemis à faire apparaître<br/>et l'intervalle est-il écoulé ?"}
    F -- oui --> G["EnemyFactory crée l'ennemi<br/>événement EnemySpawned"]
    F -- non --> H
    G --> H{Un ennemi atteint la base ?}
    H -- oui --> I["DamageBase :<br/>les PV de la base diminuent"]
    I --> J{PV de la base à 0 ?}
    J -- oui --> K["Défaite<br/>événement GamesOver"]
    J -- non --> L
    H -- non --> L{Un ennemi est tué ?}
    L -- oui --> M["RegisterEnemyKilled :<br/>or et score augmentent"]
    L -- non --> N
    M --> N{"Tous les ennemis de la vague sont apparus<br/>et aucun n'est encore en jeu ?"}
    N -- non --> E
    N -- oui --> O{Était-ce la dernière vague ?}
    O -- non --> B
    O -- oui --> P["Victoire<br/>GameState.Win, événement GamesOver"]
    K --> Q["Enregistrer le score (highscores.json)<br/>afficher l'écran de fin"]
    P --> Q
    Q --> R{La joueuse clique sur Rejouer ?}
    R -- oui --> A
    R -- non --> S([Fin])
```

**Déroulement :**
1. Avant chaque vague, une pause (`TimeBetweenWaves`, lue dans `waves.json`) laisse à la joueuse
   le temps de construire des tours.
2. Au début de la vague, `GameState.StartWave` met à jour le numéro de vague.
3. À chaque tick, les ennemis avancent et les tours tirent. Le `WaveManager` fait apparaître
   les ennemis des groupes de la vague, un toutes les `Interval` secondes, via l'`EnemyFactory`.
4. Un ennemi qui atteint la base lui retire des PV. Si les PV tombent à 0, la partie est perdue.
5. Un ennemi tué rapporte de l'or et des points.
6. La vague est terminée quand tous ses ennemis sont apparus et qu'il n'en reste plus en jeu.
   Si c'était la dernière vague, la partie est gagnée. Sinon, une nouvelle pause commence.
7. À la fin de la partie (victoire ou défaite), le score est enregistré dans `highscores.json`
   et l'écran de fin affiche le classement. Le bouton « Rejouer » crée une nouvelle partie.

## 5. Design patterns
### 5.1 Factory – création des ennemis
Le jeu contient plusieurs types d'ennemis (`fast`, `armored`, `flying`, `boss`). Le fichier `waves.json` ne contient que ces mots-clés, et les statistiques de chaque type sont dans `enemies.json`. Il faut transformer un mot-clé en un objet `IEnemy` concret, avec les bonnes statistiques et le chemin de la carte. Sans Factory, il faudrait effectuer cette transformation à chaque fois qu'on crée un ennemi.

La classe `EnemyFactory` a pour seule responsabilité de fabriquer les ennemis. Elle contient un catalogue : pour chaque mot-clé, une fonction de création (`Func<IReadOnlyList<Position>, EnemyStats, IEnemy>`), enregistrée avec `Register`. La méthode `Create(type)` retrouve la fonction et les statistiques du type, puis renvoie un `IEnemy`.

Le `WaveManager` lit les vagues et appelle `factory.Create("fast")`. Il ne connaît aucune classe concrète d'ennemi : il manipule uniquement l'interface `IEnemy`.

**Avantages.**
- Un seul endroit du code fabrique les ennemis.
- Les statistiques viennent du fichier de configuration : on équilibre le jeu sans recompiler.
- Ajouter un type d'ennemi ne modifie pas la logique de création (voir section 7.1).
- Un type inconnu est détecté tout de suite, avec un message clair (`ArgumentException`).

### 5.2 Observer – événements du jeu vers le ViewModel

Le Core, la logique du jeu, doit signaler ce qui se passe à l'interface (un ennemi apparaît, la base est touchée, la partie se termine) mais sans dépendre d'elle pour que la logique du jeu soit testable sans Avalonia.
Avec Observer, l'émetteur déclare un `event` et le déclenche avec `?.Invoke(...)` puis les abonnés s'inscrivent avec `+=`.
L'émetteur ne connaît pas ses abonnés.

**Utilisations dans le projet :**
- `WaveManager.EnemySpawned` → `MainViewModel` ajoute l'ennemi à la boucle de jeu et à l'écran.
  Le `WaveManager` ne connaît ni la `GameLoop` ni l'affichage.
- `GameState.GamesOver` → `MainViewModel` arrête la partie, enregistre le score et affiche l'écran de fin.
- `GameState.BaseDamaged` → `HudViewModel` met à jour les PV de la base. L'ennemi et le HUD communiquent ainsi sans se connaître.
- `GameState.GoldChanged` → `HudViewModel` met à jour l'or.
- `TowerMenuViewModel.TowerSold` → `TowerBoardViewModel` retire la tour vendue.
- `MainViewModel.RestartRequested` → `AppViewModel` crée une nouvelle partie.
- `DispatcherTimer.Tick` (Avalonia) → `MainViewModel.OnTick` fait avancer le jeu 60 fois par seconde.

### 5.3 Strategy – ciblage des tours
Une tour doit pouvoir viser selon plusieurs critères : l'ennemi le plus proche, le plus faible ou le plus avancé sur le chemin. Le joueur doit aussi pouvoir changer la stratégie en plein match. Avec un grand `switch` dans la tour, il faudrait la modifier à chaque nouvelle règle, et tous les critères seraient mélangés dans une même méthode.

Le pattern Strategy isole chaque algorithme pour le rendre interchangeable. Chaque règle de ciblage est une classe qui implémente `ITargetingStrategy`. Elle expose un nom qui s'affiche directement sur le bouton. Elle propose aussi une méthode `SelectTarget`. Celle-ci reçoit la tour et la liste des ennemis à portée, puis renvoie la cible choisie, ou rien s'il n'y en a pas. Les trois classes (`ClosestTargeting`, `WeakestTargeting`, `FurthestTargeting`) ne diffèrent que par leur critère de tri.

La tour ne contient pas elle-même la règle de ciblage. Elle garde un objet « stratégie » et lui demande de choisir la cible parmi les ennemis à portée. Elle ne sait pas quelle règle il applique. Par défaut, c'est « le plus proche ». Quand le joueur clique sur un bouton du menu, on remplace simplement cet objet par un autre, par exemple « le plus faible », et la tour change de comportement sans être modifiée.

Avantages.
- Chaque règle est isolée, donc testable seule.
- Ajouter une règle ne modifie aucune tour.
- Changer de stratégie en cours de partie est une simple affectation.


## 6. Principes SOLID
### S – Responsabilité unique
Chaque classe à une responsabilité :
- `MapLoader` lit le JSON, `Map` représente la carte, `MapViewModel` / `TileViewModel` la traduisent pour l'affichage.
- `GameLoop` fait avancer le temps, le `DispatcherTimer` donne le rythme, `MainViewModel` coordonne.
- `EnemyFactory` fabrique les ennemis, `WaveManager` décide quand les faire apparaître.
- `HighScoreTable` gère le classement, `JsonScoreStore` l'enregistre dans un fichier.

### O – Ouvert/fermé
Le code est ouvert à l'extension, fermé à la modification :
- Les cartes, les statistiques des ennemis et les vagues sont dans des fichiers JSON : on peut les changer sans modifier le code.
- Ajouter un nouvel objet de jeu (ennemi, tour, projectile) ne demande pas de modifier `GameLoop`.
- La classe `Enemy` ne connaît que l'interface `IStatusEffect` : on peut ajouter ou retirer des effets sans modifier la classe.
- Ajouter un type d'ennemi demande une ligne d'enregistrement dans `EnemyFactory`, mais la logique de création (`Create`) et le `WaveManager` restent inchangés.

### L – Substitution de Liskov
Un type peu être remplaçé par un sous-type :
Toutes les sous-classes de `Enemy` (`FastEnemy`, `ArmoredEnemy`, `FlyingEnemy`, `BossEnemy`) peuvent être utilisées partout où un `IEnemy` est attendu : la boucle de jeu, le `GameState` et les tours les traitent toutes de la même façon. 

### I – Ségrégation des interfaces
Les interfaces sont petites et ciblées : `IGameObject` ne contient que `Update`,`IScoreStore` que `Load` et `Save`, `IStatusEffect` que ce dont un ennemi a besoin.

### D – Inversion des dépendances
Les classes dépendent d'interfaces et non de classes concrètes :
- `GameLoop` dépend de l'interface `IGameObject`, pas des classes concrètes (`Enemy`, `Tower`…).
- `Enemy` dépend de l'interface `IStatusEffect`.
- `MainViewModel` dépend de `IScoreStore` ; `JsonScoreStore` en est une implémentation.

### Autres notions du cours utilisées
- Encapsulation : le tableau des cases de `Map` est privé, accessible seulement via `GetTile`, `IsInside`, `IsBuildable`. Les PV et la position sont privés dans `Enemy`(`private set`).
- Immuabilité : `TileViewModel` n'a que des propriétés en lecture seule. `EnemyStats`, `ScoreEntry` et `WaveConfig` sont des `record`.
- Membre de classe : `TileViewModel.TileSize` (constante commune à toutes les cases).
- Classe abstraite : `Enemy`
- Héritage/Polymorphisme : `ArmoredEnemy` redéfinit `ReduceDamage`, `FlyingEnemy` redéfinit son trajet et `IsFlying`, `BossEnemy` redéfinit `SpeedBonus`.

## 7. Extensibilité
### 7.1 Ajouter un nouveau type d'ennemi
L'extensibilité du code permet d'ajouter un nouveau type d'ennemi en suivant ces 5 étapes :
- Ajouter une classe dans `TowerDefense.Core/models`.
- Ajouter une ligne de code `factory.Register()` prenant en paramètre un chemin et des stats dans le fichier `EnemyFactory`.
- Ajouter ses statistiques dans le fichier `enemies.json`.
- Ajouter l'ennemi dans une vague dans le fichier `waves.json`.
- Attribuer une couleur à l'ennemi dans `EnemyViewModel.ColorFor`.

Les éléments `WaveManager`, `GameLoop`, `GameState`, les tours, la méthode `EnemyFactory.Create` et l'affichage des ennemis n'ont pas dû être changés. Tant que le nouvel ennemi respecte l'interface `IEnemy`, il fonctionnera avec le reste du jeu.

### 7.2 Ajouter un nouveau type de tour
Toutes les tours héritent de `TowerBase`. Cette classe pose le cadre commun : cadence de tir, recherche des ennemis à portée, choix de la cible, niveaux et revente. Seule l'étape du tir change d'une tour à l'autre, dans la méthode `Fire`. C'est le pattern Template Method.

Pour ajouter une tour, il suffit de deux étapes :
- Créer une classe dérivée de TowerBase dans `TowerDefense.Core/Towers`. Elle donne ses statistiques de départ (coût, portée, dégâts, cadence) au constructeur de la base, fixe son nom, et écrit `Fire`.
- L'ajouter dans `TowerRegistry()` pour relier son nom à sa fabrique.

Le reste est automatique. Le menu « Construire » se remplit automatiquement depuis le registre, donc la tour apparaît avec son prix. Elle peut être posée, améliorée, revendue, et son ciblage peut être changé en direct. Le trait de tir s'affiche aussi, parce que `TowerBase` annonce chaque tir par l'événement `Fired`.

Ni `TowerBase`, ni `TowerPlacement`, ni les autres tours ne changent. Le principe est le même pour le reste : une nouvelle stratégie de ciblage est une classe qui implémente `ITargetingStrategy`, et un nouvel effet de statut est une classe qui implémente `IStatusEffect`.

### Autre exemple
`WaveStarted` et `EnemyKilled` sont des événements déclenchés par `GameState`. On pourrait ajouter un nouvel élément d'interface qui s'y abonnerait et provoquerait une réaction.


## 8. Conclusion

Le jeu réalisé répond à l'ensemble des fonctionnalités demandées : une carte chargée depuis un fichier, des vagues d'ennemis configurables à difficulté croissante, trois types d'ennemis et trois types de tours aux comportements différents. Le jeu permet également de construire, améliorer et revendre des tours ainsi que le choix de différentes stratégies de ciblage. Il y a également une gestion de la victoire, de la défaite et la sauvegarde persistante des meilleurs scores. Concernant la fonctionnalité supplémentaire, le jeu propose deux boss finaux.

La séparation entre le Core et l'App a été effectuée avec le pattern MVVM (Model-View-ViewModel).
Toute la logique du jeu est testable sans interface graphique, et les tests unitaires ont permis de vérifier les déplacements, les vagues et les scores indépendamment de l'affichage.
Les design patterns (Factory, Observer, Strategy) et les fichiers de configuration JSON rendent le jeu extensible : un nouvel ennemi ou une nouvelle tour s'ajoute sans modifier le code existant.

La principale difficulté a été la coordination à deux sur les fichiers communs, en particulier
le `MainViewModel`, où se rejoignent les deux parties du projet. Un conflit de fusion nous a appris à faire systématiquement un `git pull` avant de travailler et à prévenir l'autre avant de modifier un fichier partagé.

Plusieurs améliorations seraient possibles : des graphismes plus soignés, de nouveaux types d'ennemis et de tours ou encore un éditeur de cartes.
