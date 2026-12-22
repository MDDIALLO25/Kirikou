namespace Kirikou.Models;

/// <summary>
/// La mère de Kirikou (niveau facile). Capacité : Œil attentif.
/// sealed : aucune autre classe ne peut hériter de MotherCharacter.
/// </summary>
public sealed class MotherCharacter : Character
{
    /// <summary>Rayon de l'Œil attentif, en cases autour de la mère.</summary>
    private const int RevealRadius = 3;

    /// <summary>Crée la mère sur sa case de départ.</summary>
    public MotherCharacter(Position start) : base("La mère de Kirikou", start)
    {
    }

    /// <inheritdoc />
    public override string Emoji => "👩🏾";

    /// <inheritdoc />
    public override string AbilityName => "Œil attentif";

    /// <inheritdoc />
    public override string AbilityDescription => "Révèle les objets cachés à 3 cases autour d'elle.";

    /// <summary>Révèle tous les objets cachés (non ramassés) situés à 3 cases ou moins.</summary>
    protected override AbilityResult PerformAbility(Level level)
    {
        int revealed = 0;
        foreach (Collectible item in level.Items)
        {
            if (item.IsHidden && !item.IsCollected && Position.DistanceTo(item.Position) <= RevealRadius)
            {
                item.Reveal();
                revealed++;
            }
        }

        if (revealed > 0)
        {
            return AbilityResult.Ok($"Œil attentif : {revealed} objet(s) caché(s) révélé(s) !");
        }
        return AbilityResult.Fail("Rien de caché autour de toi.");
    }
}
