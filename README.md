# KIRIKOU

Nous sommes trois étudiants et nous avons créé Kirikou, un jeu de rôle et d'aventure en 2D en **C#** avec **Blazor WebAssembly**, dans le cadre de notre cours de programmation orientée objet (5IOBJ).

C'est une version d'essai : notre but est d'avoir un petit jeu complet et jouable qui montre clairement la POO, pas un jeu de grande taille.

## Équipe

Nous sommes une équipe de trois étudiants :

| Nom | GitHub |
|---|---|
| Mamadou Diallo | MDDIALLO25 |
| Georges Marc Arthur | MarcArthur15 |
| Souleymane Condé | soulecnd-ui |

## 1. Présentation du projet

Dans notre jeu, Karaba, la sorcière, a placé ses fétiches tout autour du village de Kirikou. Les champs ne donnent plus rien, la source d'eau est bloquée et les richesses du village ont été volées.

Le joueur choisit l'un des trois personnages. Pour chacun, nous avons prévu :

- sa propre mission, sur sa propre carte ;
- sa propre interface : couleurs, décor et panneau d'informations ;
- un niveau de difficulté ;
- un chronomètre ;
- un classement des meilleurs scores.

Le village est sauvé quand les trois missions ont été réussies.

## 2. Personnages et niveaux

| Personnage | Difficulté | Mission | Objets à récupérer | Capacité spéciale | Temps |
|---|---|---|---|---|---|
| **La mère de Kirikou** | Facile | Restaurer les champs | 5 sacs de graines 🌱 (dont 2 cachés) | *Œil attentif* : révèle les objets cachés autour d'elle (rayon de 3 cases) | 180 s |
| **L'oncle de Kirikou** | Moyenne | Rétablir l'eau du village | 3 jarres 🏺 + la clé de la source 🔑 | *Force* : détruit un fétiche gardien à côté de lui | 150 s |
| **Kirikou** | Difficile | Retrouver les trésors volés | 5 trésors 💰 + la clé de l'antre 🔑 | *Saut* : saute par-dessus un fétiche gardien (2 cases) | 120 s |

### Interfaces des personnages

| Personnage | Thème visuel | Panneau d'informations |
|---|---|---|
| La mère | Champs verts, ambiance de jour | Graines affichées sous forme de pousses qui grandissent |
| L'oncle | Bleus, eau et rochers | Jauge d'eau qui se remplit à chaque jarre |
| Kirikou | Terre sombre, orange et or | Coffre au trésor qui se remplit |

Les trois interfaces utilisent les mêmes composants Blazor. Seul le thème CSS (`.theme-mother`, `.theme-uncle`, `.theme-kirikou`) et le panneau du composant `Hud` changent selon le personnage choisi.

## 3. Déroulement d'une partie

1. Le joueur saisit son nom sur l'écran d'accueil.
2. Il choisit un personnage, ce qui détermine la mission et la difficulté.
3. La partie commence et le chronomètre démarre.
4. Le personnage part du **point A** et se déplace sur la carte.
5. En chemin, il ramasse des objets, évite ou neutralise les fétiches et utilise sa capacité spéciale.
6. Quand tous les objets obligatoires ont été ramassés, le **point Z** s'ouvre.
7. Le joueur atteint Z et gagne, ou bien il perd si le temps est écoulé ou s'il n'a plus de vie.
8. Le jeu affiche le résultat et le détail du score ; en cas de victoire, le score est enregistré dans le classement.

## 4. Règles et mécaniques

### Carte et déplacement

Chaque niveau est une grille 2D de **13 × 9** cases, décrite en texte dans le code (`Models/Layouts.cs`). Exemple (niveau 1) :

```
#############
#A..........#
#.#F###.###.#
#.#.#...#Wo.#
#.#.#.###o###
#.#F....#h.o#
#.###.#.#W..#
#.h...#....Z#
#############
```

| Symbole | Signification |
|---|---|
| `#` | Mur |
| `.` | Chemin |
| `A` | Départ |
| `Z` | Arrivée (fermée tant que la mission n'est pas terminée) |
| `o` | Objet à ramasser |
| `h` | Objet caché (invisible jusqu'à l'Œil attentif de la mère, mais on peut le ramasser en passant dessus) |
| `K` | Clé |
| `F` | Fétiche gardien |
| `W` | Fétiche errant |
| `P` | Passage fermé (il faut avoir ramassé la clé) |

- Le personnage se déplace d'une case à la fois avec les flèches ou <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd>, ou avec les boutons à l'écran.
- Le héros se tourne dans la direction de sa dernière touche, même si le déplacement est bloqué : on appuie sur la flèche vers un fétiche gardien, puis sur <kbd>Espace</kbd>.
- Un seul joueur joue à la fois.

### Fétiches (obstacles de Karaba)

| Fétiche | Comportement | Effet |
|---|---|---|
| **Fétiche gardien** 🗿 | Ne bouge pas et bloque un passage | Impossible de passer (l'oncle peut le détruire, Kirikou peut sauter par-dessus) |
| **Fétiche errant** 👻 | Avance d'une case chaque fois que le héros change de case ; fait demi-tour quand il rencontre un obstacle | Le toucher fait perdre **1 vie** (puis 3 déplacements de protection) |

### Vies et fin de partie

- Le personnage commence avec **3 vies**.
- **Victoire** : tous les objets obligatoires ont été ramassés (clé comprise) et le point Z est atteint.
- **Défaite** : le chronomètre arrive à 0 ou le personnage n'a plus de vie.

### Commandes

| Touche | Action |
|---|---|
| <kbd>↑</kbd> <kbd>↓</kbd> <kbd>←</kbd> <kbd>→</kbd> ou <kbd>Z</kbd> <kbd>Q</kbd> <kbd>S</kbd> <kbd>D</kbd> | Se déplacer |
| <kbd>Espace</kbd> | Capacité spéciale (utilisable 3 fois par partie ; une capacité sans effet ne compte pas) |
| <kbd>P</kbd> | Pause |

## 5. Score et classement

**Formule du score :**

```
Score = 10 × objets ramassés
      + 100 si la mission est réussie
      + 2 × secondes restantes   (seulement en cas de victoire)
      + 30 × vies restantes      (seulement en cas de victoire)
```

- Le jeu garde un classement des **5 meilleurs scores** pour chaque difficulté (facile, moyenne et difficile).
- Chaque ligne contient : le nom du joueur, le score, le temps utilisé et la date.
- Seules les victoires sont classées : une défaite affiche son score mais n'entre pas dans le classement.
- Les scores sont sauvegardés dans le `localStorage` du navigateur (en JSON) : aucune base de données n'est nécessaire.
- **Bonus** : un bandeau « Village sauvé ! » apparaît quand le classement contient une victoire dans chacune des trois difficultés.

## 6. Documentation technique

### Technologies

- **Langage** : C#
- **Plateforme** : .NET 8 ou version plus récente (le projet est configuré pour .NET 10)
- **Interface** : Blazor WebAssembly
- **Code source** : Git et GitHub

### Classes retenues

Notre première liste comptait 16 classes. Nous l'avons réduite pour un jeu d'essai, en regroupant ce qui pouvait l'être :

- `Mission` est intégrée à `Level` ;
- `Timer` et `GameManager` sont regroupés dans `GameService` ;
- `Player` est remplacée par le nom du joueur, enregistré dans `ScoreEntry`.

| Classe | Dossier | Rôle |
|---|---|---|
| `Position` | Models | Coordonnées (X = colonne, Y = ligne) sur la grille, et `Direction` |
| `Character` (abstraite) | Models | Personnage jouable : position, vies, capacité spéciale |
| `MotherCharacter` | Models | La mère : Œil attentif |
| `UncleCharacter` | Models | L'oncle : Force |
| `KirikouCharacter` | Models | Kirikou : Saut |
| `Fetish` (abstraite) | Models | Obstacle de Karaba |
| `GuardFetish` | Models | Fétiche fixe qui bloque un passage |
| `WanderingFetish` | Models | Fétiche qui se déplace et fait perdre une vie |
| `Collectible` | Models | Objet à ramasser (graine, jarre, trésor ou clé) |
| `GameMap` | Models | Grille de la carte, murs, passages fermés et cases libres |
| `Level` | Models | Carte, mission, objets, fétiches et temps limite (`Level.Create(1..3)`) |
| `ScoreEntry` | Models | Une ligne du classement |
| `GameService` | Services | Déroulement de la partie, chronomètre, pause, victoire, défaite et calcul du score |
| `ScoreService` | Services | Lecture et sauvegarde des 5 meilleurs scores par difficulté |

Fichiers annexes : `GameExceptions.cs` (`InvalidMoveException`, `InvalidActionException`), `Layouts.cs` (les dessins des 3 cartes) et `IMapElement.cs` (interface commune au héros, aux fétiches et aux objets).

### Diagramme de classes

```mermaid
classDiagram
    class IMapElement {
        <<interface>>
        +Position Position
        +string Emoji
        +string Description
    }
    class Character {
        <<abstract>>
        +string Name
        +Position Position
        +int Lives
        +int AbilityUses
        +Direction Facing
        +event Action~int~ LifeLost
        +Move(Direction, GameMap) bool
        +LoseLife()
        +UseAbility(Level) AbilityResult
        #PerformAbility(Level)* AbilityResult
    }
    class MotherCharacter
    class UncleCharacter
    class KirikouCharacter
    class Fetish {
        <<abstract>>
        +Position Position
        +bool BlocksPassage*
        +OnTurn(GameMap, Character)*
    }
    class GuardFetish {
        +bool IsDestroyed
    }
    class WanderingFetish {
        +Direction Heading
    }
    class Collectible {
        +string Name
        +Position Position
        +bool IsRequired
        +int Points
        +bool IsKey
        +bool IsHidden
        +bool IsCollected
    }
    class GameMap {
        -char[,] _tiles
        +int Width
        +int Height
        +IsWalkable(Position) bool
        +IsDoor(Position) bool
    }
    class Level {
        +string Title
        +string Difficulty
        +int TimeLimitSeconds
        +GameMap Map
        +List~Collectible~ Items
        +List~Fetish~ Fetishes
        +IsMissionComplete() bool
        +Create(int)$ Level
    }
    class GameService {
        +Character Hero
        +Level Level
        +GameStatus Status
        +int RemainingSeconds
        +int Score
        +event Action~GameStatus~ GameEnded
        +StartGame(Character, Level)
        +MoveHero(Direction)
        +UseAbility()
        +TogglePause()
        +Tick()
    }
    class ScoreEntry {
        <<record>>
        +string PlayerName
        +string Difficulty
        +int Score
        +int TimeUsed
        +DateTime Date
    }
    class ScoreService {
        +GetTop5(string) List~ScoreEntry~
        +SaveAsync(ScoreEntry)
    }

    IMapElement <|.. Character
    IMapElement <|.. Fetish
    IMapElement <|.. Collectible
    Character <|-- MotherCharacter
    Character <|-- UncleCharacter
    Character <|-- KirikouCharacter
    Fetish <|-- GuardFetish
    Fetish <|-- WanderingFetish
    Level *-- GameMap
    Level "1" *-- "*" Collectible
    Level "1" *-- "*" Fetish
    GameService --> Character
    GameService --> Level
    ScoreService "1" --> "*" ScoreEntry
```

### Principes de POO appliqués

- **Encapsulation** : les vies ne peuvent pas descendre sous 0 (setter `private` et méthode `LoseLife()`). La grille de `GameMap` est privée et on y accède uniquement par des méthodes comme `IsWalkable()`. Le score n'est calculé que par `GameService`.
- **Héritage** : les trois personnages héritent de `Character`, et les deux types de fétiches héritent de `Fetish` (appel du constructeur parent avec `: base(...)`). Les classes du bas de la hiérarchie sont `sealed`.
- **Abstraction** : `Character` et `Fetish` sont des classes abstraites.
- **Interface** : `IMapElement` (Position, Emoji, Description) est implémentée par `Character`, `Fetish` et `Collectible` ; `MapView` place tous les pions avec une seule méthode `PlaceAt(IMapElement)`.
- **Polymorphisme** :
  - `UseAbility()` fait une chose différente pour chaque personnage (via `PerformAbility`) ;
  - `OnTurn()` fait une chose différente pour chaque fétiche (l'un reste immobile, l'autre se déplace) ;
  - `GameService` manipule un `Character` et des `Fetish` sans avoir besoin de connaître leur type exact ;
  - `ToString()`, `Equals()` et `GetHashCode()` sont redéfinis (`override`) là où c'est utile (`Position`, `Character`, `Fetish`, `Collectible`).
- **Constructeurs** : surcharge et chaînage avec `: this(...)` dans `Collectible` (points par défaut).
- **Exceptions** : `InvalidMoveException` et `InvalidActionException` héritent d'`Exception` ; la page `Game` les attrape avec `try/catch`.
- **Délégués et événements** : `Character.LifeLost` (`Action<int>`) et `GameService.GameEnded` (`Action<GameStatus>`) ; abonnement avec `+=`, désabonnement avec `-=`, déclenchement avec `?.Invoke(...)`. Le tri du classement utilise `List.Sort` avec une méthode de comparaison.
- **Blazor** : composants avec `[Parameter]`, cycle de vie (`OnInitialized`, `OnParametersSet`, `OnAfterRenderAsync`), clavier géré par `@onkeydown` (`KeyboardEventArgs`) sur la zone de jeu, et événements personnalisés `EventCallback` / `EventCallback<Direction>` (`Controls` → `Game`, `GameTimer` → `Game`).

### Ce que nous avons changé par rapport à notre plan initial

| Plan v2 | Version actuelle | Raison |
|---|---|---|
| `UseAbility(GameMap)` | `UseAbility(Level)` (retourne un `AbilityResult`) | La capacité doit connaître les objets et les fétiches du niveau, pas seulement la carte. |
| Symboles `# . A Z o F P` | + `h` (objet caché), `K` (clé), `W` (fétiche errant) | Il faut pouvoir dessiner les objets cachés, la clé et les deux types de fétiches. |
| `ScoreService.Save` | `SaveAsync` / `LoadAsync` | `localStorage` est appelé via `IJSRuntime`, donc de façon asynchrone. C'est le seul appel au navigateur : le clavier est géré en Blazor pur (`@onkeydown`), sans fichier JavaScript. |
| Carte d'environ 12 × 8 | 13 × 9 (murs de bordure compris) | Les cartes générées et vérifiées par un solveur tiennent dans ce format. |
| Écran « Village sauvé » (optionnel) | Bandeau sur l'accueil et le classement | Plus simple, même idée. |

**Choix de détail** : la clé ouvre le passage `P` quand le héros marche dessus ; la sortie `Z` ne s'ouvre que si tous les objets obligatoires (clé comprise) sont ramassés ; une capacité sans cible (rien à détruire, rien de caché) n'est pas dépensée. Un fétiche errant qui rencontre un obstacle (mur, gardien, passage ou sortie fermés) se retourne pendant ce tour, puis repart dans l'autre sens au tour suivant ; il est dessiné avec une petite flèche qui montre sa direction, et il glisse d'une case à l'autre à l'écran.

### Vérification

Nous avons vérifié les trois cartes avec un petit programme (solveur) qui applique les mêmes règles que le moteur, y compris le déplacement des fétiches errants : chaque niveau peut être gagné avec les capacités prévues, avec au moins une vie restante (et même sans être touché). Nous avons aussi testé le moteur (`Models` et `Services`) avec un programme de test séparé (déplacements, gardiens, capacités, clé et passage, fétiches errants, vies, chronomètre, pause, score, top 5).

### Structure du projet

```
Kirikou/
├── README.md
├── .gitignore
└── src/
    └── Kirikou/
        ├── Kirikou.csproj
        ├── Program.cs
        ├── App.razor
        ├── _Imports.razor
        ├── Properties/
        │   └── launchSettings.json     (adresse http://localhost:5131)
        ├── Layout/
        │   └── MainLayout.razor
        ├── Components/
        │   ├── MapView.razor           (affichage de la grille et des pions)
        │   ├── Hud.razor               (panneau du personnage, 3 thèmes)
        │   ├── GameTimer.razor         (chronomètre)
        │   ├── Controls.razor          (flèches et bouton de capacité, EventCallback)
        │   └── ScoreTable.razor        (top 5)
        ├── Models/
        │   ├── Position.cs
        │   ├── IMapElement.cs
        │   ├── Character.cs
        │   ├── MotherCharacter.cs
        │   ├── UncleCharacter.cs
        │   ├── KirikouCharacter.cs
        │   ├── Fetish.cs
        │   ├── GuardFetish.cs
        │   ├── WanderingFetish.cs
        │   ├── Collectible.cs
        │   ├── GameMap.cs
        │   ├── Level.cs
        │   ├── Layouts.cs
        │   ├── GameExceptions.cs
        │   └── ScoreEntry.cs
        ├── Services/
        │   ├── GameService.cs
        │   └── ScoreService.cs
        ├── Pages/
        │   ├── Home.razor              (nom du joueur et choix du personnage)
        │   ├── Game.razor              (partie)
        │   └── Scores.razor            (classements)
        └── wwwroot/
            ├── index.html
            └── css/app.css             (thèmes .theme-mother, .theme-uncle, .theme-kirikou)
```

## 7. Organisation de l'équipe

| Membre | Domaine | Premier commit (obligatoire) | Suite du travail |
|---|---|---|---|
| **Mamadou Diallo** | Personnages | `Position`, `Character`, `MotherCharacter`, `UncleCharacter`, `KirikouCharacter` | Capacités spéciales et composant `Hud` avec les 3 thèmes |
| **Georges Marc Arthur** | Carte et obstacles | `GameMap`, `Fetish`, `GuardFetish`, `WanderingFetish`, `Collectible` | Les 3 cartes (`Level`, `Layouts`) et le composant `MapView` |
| **Souleymane Condé** | Partie et scores | `Level`, `ScoreEntry`, `GameService`, `ScoreService` | Chronomètre, score, classement et pages Blazor |

Nous faisons l'intégration (faire fonctionner l'ensemble) à trois. Chacun de nous travaille sur sa propre branche, puis fusionne dans `main` après relecture par un autre membre.

## 8. Planning

| Période | Objectif |
|---|---|
| 5 – 8 déc. | Valider notre plan. Créer le dépôt public `Kirikou`, le projet Blazor WebAssembly, le `.gitignore` et le README. |
| 9 – 25 déc. | Premiers commits de chaque membre. |
| 25 déc. – 5 janv. | Intégration des trois niveaux, capacités spéciales, thèmes visuels, classement. |
| 6 – 12 janv. | Tests, corrections et mise à jour du diagramme de classes et du README. |
| 13 – 15 janv. | Répétition de la présentation (démonstration + choix d'architecture). |
| 16 janv. | Présentation en classe (démonstration et choix d'architecture). |

## 9. Installation et exécution

### Prérequis

- SDK .NET 8 ou version plus récente (le projet est configuré pour .NET 10 : modifier `TargetFramework` dans `Kirikou.csproj` si besoin)
- Visual Studio 2022 ou Visual Studio Code
- Git

### Récupérer et lancer le projet

```bash
git clone https://github.com/MDDIALLO25/Kirikou.git
cd Kirikou/src/Kirikou
dotnet restore
dotnet run
```

Ouvrir ensuite dans le navigateur l'adresse affichée dans le terminal (par défaut `http://localhost:5131`).

Pas à pas détaillé : voir [INSTALLATION.md](INSTALLATION.md).

## 10. Pistes pour la suite

- remplacer les emojis par de petites illustrations si nous avons le temps ;
- équilibrer les niveaux (temps, nombre de fétiches) après nos premiers essais en équipe.