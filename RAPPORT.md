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

### 4.2 Diagramme de séquences : un tick de la boucle de jeu
_Océane_

### 4.3 Diagramme d'activité : déroulement d'une vague
_Océane_

## 5. Design patterns
### 5.1 Factory – création des ennemis
_Océane_

### 5.2 Observer – événements du jeu vers le ViewModel
- Déjà utilisé côté App : l'événement `Tick` du `DispatcherTimer`, auquel `MainViewModel` s'abonne avec `+=`.
- Prévu dans le Core : `EnemyKilled`, `BaseDamaged`, `WaveStarted` (dans `GameState`).
- _À compléter._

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

### D – Inversion des dépendances
- `GameLoop` dépend de l'interface `IGameObject`, pas des classes concrètes (`Enemy`, `Tower`…).
- `Enemy`dépend de l'interface `IStatusEffect`.

### Autres notions du cours utilisées
- Encapsulation : le tableau des cases de `Map` est privé, accessible seulement via `GetTile`, `IsInside`, `IsBuildable`. Les PV et la position sont privés dans `Enemy`.
- Immuabilité : `TileViewModel` n'a que des propriétés en lecture seule.
- Membre de classe : `TileViewModel.TileSize` (constante commune à toutes les cases).
- Classe abstraite : `Enemy`
- Héritage/Polymorphisme : `ArmoredEnemy`, `FlyingEnemy`

## 7. Extensibilité
### 7.1 Ajouter un nouveau type d'ennemi
_Océane_

### 7.2 Ajouter un nouveau type de tour
_Pauline_

## 8. Conclusion
_Ensemble_
