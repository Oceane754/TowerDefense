# Tower Defense

Jeu de type Tower Defense en C# avec Avalonia UI. Le joueur construit et améliore des tours pour empêcher des vagues d'ennemis d'atteindre sa base.

## Prérequis

- [SDK .NET 10]

## Lancer le jeu

```bash
dotnet run --project TowerDefense.App
```

## Comment jouer

- **Construire** : choisis un type de tour dans la liste à droite, puis clique sur une case verte. L'or est dépensé à l'achat.
- **Sélectionner** : clique sur une tour pour ouvrir son menu.
- **Améliorer / vendre** : boutons du menu. La revente rend 70 % de l'or investi.
- **Changer le ciblage** : boutons « Plus proche », « Plus faible », « Plus avancé ».
- **Gagner** : éliminer toutes les vagues, y compris le boss final.
- **Perdre** : la base n'a plus de points de vie.

### Les tours

- **Tour de base** : tir simple sur un ennemi.
- **Tour de zone** : blesse tous les ennemis proches de sa cible.
- **Tour de ralentissement** : blesse légèrement sa cible et la ralentit.

### Les ennemis

- **Rapide** (jaune) : très vite, mais peu de points de vie.
- **Blindé** (gris) : lent, beaucoup de points de vie, et son armure absorbe la moitié des dégâts.
- **Volant** (rouge) : ignore les virages et vole en ligne droite du départ jusqu'à la base.
- **Boss** (mauve) : apparaît après les cinq premières vagues. Il est très résistant et accélère quand il passe sous la moitié de ses points de vie.

Chaque ennemi qui atteint la base disparaît et lui inflige des dégâts, plus ou moins importants selon son type. Tuer un ennemi rapporte de l'or.

## Tests

```bash
dotnet test
```

## Etudiants

Pauline de Jamblinne (24160) et Océane Lumpungu (23202)
