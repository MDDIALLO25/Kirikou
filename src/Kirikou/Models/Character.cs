namespace Kirikou.Models;

/// <summary>
/// Résultat d'une capacité spéciale : réussite ou échec, avec un message pour le joueur.
/// Les propriétés n'ont qu'un get : une fois créé, le résultat ne change plus.
/// </summary>
public class AbilityResult
{
    /// <summary>Crée un résultat.</summary>
    public AbilityResult(bool success, string message)
    {
        Success = success;
        Message = message;
    }

    /// <summary>Vrai si la capacité a eu un effet.</summary>
    public bool Success { get; }

    /// <summary>Message à afficher au joueur.</summary>
    public string Message { get; }

    /// <summary>Crée un résultat réussi.</summary>
    public static AbilityResult Ok(string message)
    {
        return new AbilityResult(true, message);
    }

    /// <summary>Crée un résultat raté (la capacité n'est alors pas dépensée).</summary>
    public static AbilityResult Fail(string message)
    {
        return new AbilityResult(false, message);
    }
}

/// <summary>
/// Personnage jouable (classe ABSTRAITE : on ne peut pas créer un "Character" directement).
/// Les trois héros (mère, oncle, Kirikou) héritent de cette classe
/// et redéfinissent chacun leur capacité spéciale dans PerformAbility.
/// Elle implémente l'interface IMapElement : le héros est un élément posé sur la carte.
/// </summary>
public abstract class Character : IMapElement
{
    /// <summary>Nombre de vies au début de la partie.</summary>
    public const int StartLives = 3;

    /// <summary>Nombre d'utilisations de la capacité spéciale au début de la partie.</summary>
    public const int StartAbilityUses = 3;

    /// <summary>Constructeur appelé par les classes filles avec : base(...) (il est protected).</summary>
    protected Character(string name, Position start)
    {
        Name = name;
        Position = start;
        Lives = StartLives;
        AbilityUses = StartAbilityUses;
        Facing = Direction.Down; // au départ, le héros regarde vers le bas
    }

    /// <summary>
    /// ÉVÉNEMENT déclenché quand le héros perd une vie ; il transmet le nombre de vies restantes.
    /// On s'y abonne avec += et on se désabonne avec -=.
    /// </summary>
    public event Action<int>? LifeLost;

    /// <summary>Nom affiché du personnage.</summary>
    public string Name { get; }

    /// <summary>Case actuelle. Seuls le personnage et ses classes filles peuvent la changer.</summary>
    public Position Position { get; protected set; }

    /// <summary>Vies restantes. Setter privé : on passe obligatoirement par LoseLife() (encapsulation).</summary>
    public int Lives { get; private set; }

    /// <summary>Nombre d'utilisations RESTANTES de la capacité spéciale.</summary>
    public int AbilityUses { get; private set; }

    /// <summary>Direction dans laquelle le héros regarde (dernière flèche appuyée).</summary>
    public Direction Facing { get; private set; }

    /// <summary>Vrai tant qu'il reste au moins une vie.</summary>
    public bool IsAlive => Lives > 0;

    /// <summary>Texte affiché au survol (demandé par IMapElement) : le nom du personnage.</summary>
    public string Description => Name;

    /// <summary>Emoji qui représente le personnage sur la carte.</summary>
    public abstract string Emoji { get; }

    /// <summary>Nom de la capacité spéciale.</summary>
    public abstract string AbilityName { get; }

    /// <summary>Courte description de la capacité spéciale.</summary>
    public abstract string AbilityDescription { get; }

    /// <summary>Se tourner vers une direction sans bouger.</summary>
    public void Face(Direction d)
    {
        Facing = d;
    }

    /// <summary>
    /// Essaie d'avancer d'une case. Le héros se tourne TOUJOURS dans la direction demandée,
    /// même si la case est bloquée. Retourne true s'il a vraiment bougé.
    /// </summary>
    public bool Move(Direction d, GameMap map)
    {
        Facing = d;
        Position next = Position.Step(d);
        if (map.IsWalkable(next))
        {
            Position = next;
            return true;
        }
        return false;
    }

    /// <summary>Perd une vie, sans jamais descendre sous 0, puis prévient les abonnés de LifeLost.</summary>
    public void LoseLife()
    {
        if (Lives > 0)
        {
            Lives--;
            LifeLost?.Invoke(Lives); // ?. : on ne déclenche que s'il y a au moins un abonné
        }
    }

    /// <summary>
    /// Utilise la capacité spéciale. Le travail réel est fait par PerformAbility,
    /// différent pour chaque personnage (polymorphisme).
    /// Une utilisation n'est décomptée que si la capacité a réussi.
    /// </summary>
    public AbilityResult UseAbility(Level level)
    {
        if (AbilityUses == 0)
        {
            return AbilityResult.Fail("Tu n'as plus de capacité spéciale.");
        }

        AbilityResult result = PerformAbility(level);
        if (result.Success)
        {
            AbilityUses--;
        }
        return result;
    }

    /// <summary>Effet propre à chaque personnage : chaque classe fille DOIT l'écrire (abstract).</summary>
    protected abstract AbilityResult PerformAbility(Level level);

    /// <summary>Place directement le héros sur une case (utilisé par le saut de Kirikou).</summary>
    protected void MoveTo(Position p)
    {
        Position = p;
    }

    /// <summary>Texte lisible du personnage, ex. "Kirikou (3 vies)".</summary>
    public override string ToString()
    {
        return $"{Name} ({Lives} vies)";
    }
}
