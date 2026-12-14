# Rapport – Projet Tower Defense

> Brouillon : les puces seront rédigées en texte complet pendant la dernière journée.
> Chacune complète ses propres sections (A = monde, ennemis, boucle de jeu ; B = tours, économie, interface).

## 1. Introduction
_À écrire ensemble à la fin._

## 2. Fonctionnalité supplémentaire : effets de statut
_À compléter (B)._

## 3. Architecture générale
- Solution en 3 projets : `TowerDefense.Core` (logique du jeu, sans Avalonia), `TowerDefense.App` (interface Avalonia, MVVM), `TowerDefense.Tests` (tests unitaires du Core).
- Le Core ne dépend pas d'Avalonia : toute la logique peut être testée sans interface.
- Flux d'affichage de la carte : `map.json` → `MapLoader` → `Map` (Core) → `MapViewModel` / `TileViewModel` (App) → `MapView.axaml`.
- Boucle de jeu : le `DispatcherTimer` (App) déclenche ~60 ticks par seconde ; à chaque tick, `MainViewModel` mesure le temps écoulé (`Stopwatch`) et appelle `GameLoop.Update(deltaTime)` (Core), qui met à jour chaque `IGameObject`.

## 4. Diagrammes
### 4.1 Diagramme de classes
_À compléter (B), relu ensemble._

### 4.2 Diagramme de séquences : un tick de la boucle de jeu
_À compléter (A) quand les ennemis seront branchés sur la boucle._

### 4.3 Diagramme d'activité : déroulement d'une vague
_À compléter (A)._

## 5. Design patterns
### 5.1 Factory – création des ennemis (A)
_À compléter._

### 5.2 Observer – événements du jeu vers le ViewModel (A)
- Déjà utilisé côté App : l'événement `Tick` du `DispatcherTimer`, auquel `MainViewModel` s'abonne avec `+=`.
- Prévu dans le Core : `EnemyKilled`, `BaseDamaged`, `WaveStarted` (dans `GameState`).
- _À compléter._

### 5.3 Strategy – ciblage des tours (B)
_À compléter._

### 5.4 Decorator / composition – effets de statut (B)
_À compléter._

## 6. Principes SOLID
### S – Responsabilité unique
- `MapLoader` lit le JSON, `Map` représente la carte, `MapViewModel` / `TileViewModel` la traduisent pour l'affichage.
- `GameLoop` fait avancer le temps, le `DispatcherTimer` donne le rythme, `MainViewModel` coordonne.

### O – Ouvert/fermé
- Les cartes sont définies dans `Config/map.json` : on peut ajouter ou agrandir une carte sans modifier le code.
- Ajouter un nouvel objet de jeu (ennemi, tour, projectile) ne demande pas de modifier `GameLoop`.

### D – Inversion des dépendances
- `GameLoop` dépend de l'interface `IGameObject`, pas des classes concrètes (`Enemy`, `Tower`…).

### Autres notions du cours utilisées
- Encapsulation : le tableau des cases de `Map` est privé, accessible seulement via `GetTile`, `IsInside`, `IsBuildable`.
- Immuabilité : `TileViewModel` n'a que des propriétés en lecture seule.
- Membre de classe : `TileViewModel.TileSize` (constante commune à toutes les cases).

## 7. Extensibilité
### 7.1 Ajouter un nouveau type d'ennemi (A)
_À compléter._

### 7.2 Ajouter un nouveau type de tour (B)
_À compléter._

## 8. Conclusion
_À écrire ensemble à la fin._
