namespace Kirikou.Models;

/// <summary>
/// INTERFACE : contrat commun à tout ce qui est posé sur la carte
/// (le héros, les fétiches et les objets à ramasser).
/// Une classe qui implémente IMapElement promet d'avoir une Position, un Emoji et une Description.
/// MapView peut ainsi placer n'importe quel élément sans connaître sa classe exacte.
/// </summary>
public interface IMapElement
{
    /// <summary>Case où se trouve l'élément.</summary>
    Position Position { get; }

    /// <summary>Image de l'élément (emoji).</summary>
    string Emoji { get; }

    /// <summary>Petit texte affiché au survol de la souris.</summary>
    string Description { get; }
}
