namespace Kirikou.Models;


public class Level
{
    public static string[] Difficulties { get; } = { "Facile", "Moyenne", "Difficile" };

    public int Number { get; }

    public string Title { get; }

    public string Difficulty { get; }

    public string Mission { get; }

    public string Theme { get; }

    public int TimeLimitSeconds { get; }

    public GameMap Map { get; }

    public List<Collectible> Items { get; } = new List<Collectible>();

    public List<Fetish> Fetishes { get; } = new List<Fetish>();

    private Level(int number, string title, string difficulty, string mission, string theme,
                  int timeLimitSeconds, GameMap map)
    {
        Number = number;
        Title = title;
        Difficulty = difficulty;
        Mission = mission;
        Theme = theme;
        TimeLimitSeconds = timeLimitSeconds;
        Map = map;
    }

    
    public static Level Create(int number)
    {
        // Layouts.Get lève une ArgumentOutOfRangeException si le numéro n'est pas 1, 2 ou 3.
        string[] rows = Layouts.Get(number);
        var map = new GameMap(rows);

        // Chaque niveau a ses textes, son thème, son temps, et son objet obligatoire.
        Level level;
        string itemName;
        string itemEmoji;
        string keyName;
        switch (number)
        {
            case 1:
                level = new Level(1, "Les champs de la mère", "Facile",
                    "Restaurer les champs : ramasse les 5 sacs de graines (dont 2 cachés).",
                    "theme-mother", 180, map);
                itemName = "Sac de graines";
                itemEmoji = "🌱";
                keyName = "Clé";
                break;
            case 2:
                level = new Level(2, "La source de l'oncle", "Moyenne",
                    "Rétablir l'eau : ramasse les 3 jarres et la clé de la source.",
                    "theme-uncle", 150, map);
                itemName = "Jarre";
                itemEmoji = "🏺";
                keyName = "Clé de la source";
                break;
            default: // niveau 3 (Layouts.Get a déjà refusé les autres numéros)
                level = new Level(3, "L'antre de Karaba", "Difficile",
                    "Retrouver les trésors : ramasse les 5 trésors et la clé de l'antre.",
                    "theme-kirikou", 120, map);
                itemName = "Trésor";
                itemEmoji = "💰";
                keyName = "Clé de l'antre";
                break;
        }

        // On parcourt la carte ligne par ligne (Y), puis colonne par colonne (X).
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                var p = new Position(x, y);
                switch (rows[y][x])
                {
                    case 'o': // objet obligatoire visible
                        level.Items.Add(new Collectible(itemName, itemEmoji, p,
                            isRequired: true, isKey: false, isHidden: false));
                        break;
                    case 'h': // même objet, mais caché
                        level.Items.Add(new Collectible(itemName, itemEmoji, p,
                            isRequired: true, isKey: false, isHidden: true));
                        break;
                    case 'K': // la clé (obligatoire elle aussi)
                        level.Items.Add(new Collectible(keyName, "🔑", p,
                            isRequired: true, isKey: true, isHidden: false));
                        break;
                    case 'F': // fétiche gardien : il bloque sa case
                        level.Fetishes.Add(new GuardFetish(p));
                        map.Block(p);
                        break;
                    case 'W': // fétiche errant
                        level.Fetishes.Add(new WanderingFetish(p, level.StartHeading(p)));
                        break;
                }
            }
        }

        return level;
    }

    /// <summary>
    /// Direction de départ d'un fétiche errant : droite si possible,
    /// sinon gauche, sinon bas, sinon haut (on regarde seulement le terrain).
    /// </summary>
    private Direction StartHeading(Position p)
    {
        if (!Map.IsWall(p.Step(Direction.Right))) return Direction.Right;
        if (!Map.IsWall(p.Step(Direction.Left))) return Direction.Left;
        if (!Map.IsWall(p.Step(Direction.Down))) return Direction.Down;
        return Direction.Up;
    }

    /// <summary>
    /// Crée le personnage du niveau, placé sur la case de départ.
    /// Le type retourné est « Character » : le reste du jeu ne connaît pas le type exact.
    /// </summary>
    public Character CreateHero()
    {
        switch (Number)
        {
            case 1:
                return new MotherCharacter(Map.Start);
            case 2:
                return new UncleCharacter(Map.Start);
            default:
                return new KirikouCharacter(Map.Start);
        }
    }

    /// <summary>Nombre d'objets obligatoires (clé comprise).</summary>
    public int RequiredCount
    {
        get
        {
            int count = 0;
            foreach (Collectible item in Items)
            {
                if (item.IsRequired)
                {
                    count++;
                }
            }
            return count;
        }
    }

    /// <summary>Nombre d'objets obligatoires déjà ramassés.</summary>
    public int CollectedRequiredCount
    {
        get
        {
            int count = 0;
            foreach (Collectible item in Items)
            {
                if (item.IsRequired && item.IsCollected)
                {
                    count++;
                }
            }
            return count;
        }
    }

    /// <summary>Vrai si le niveau contient une clé.</summary>
    public bool HasKey
    {
        get
        {
            foreach (Collectible item in Items)
            {
                if (item.IsKey)
                {
                    return true;
                }
            }
            return false;
        }
    }

    /// <summary>Vrai si la clé a été ramassée.</summary>
    public bool KeyCollected
    {
        get
        {
            foreach (Collectible item in Items)
            {
                if (item.IsKey && item.IsCollected)
                {
                    return true;
                }
            }
            return false;
        }
    }

    /// <summary>La mission est terminée quand tous les objets obligatoires sont ramassés.</summary>
    public bool IsMissionComplete()
    {
        return CollectedRequiredCount == RequiredCount;
    }

    /// <summary>Objet non ramassé posé sur cette case (caché ou non), ou null.</summary>
    public Collectible? GetItemAt(Position p)
    {
        foreach (Collectible item in Items)
        {
            if (!item.IsCollected && item.Position == p)
            {
                return item;
            }
        }
        return null;
    }

    /// <summary>
    /// Fétiche gardien non détruit posé sur cette case, ou null.
    /// "is GuardFetish guard" teste le type ET convertit le fétiche en GuardFetish.
    /// </summary>
    public GuardFetish? GetGuardAt(Position p)
    {
        foreach (Fetish fetish in Fetishes)
        {
            if (fetish is GuardFetish guard && !guard.IsDestroyed && guard.Position == p)
            {
                return guard;
            }
        }
        return null;
    }
}
