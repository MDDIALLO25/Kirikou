namespace Kirikou.Models;

/// <summary>
/// Kirikou (niveau difficile). Capacité : Saut.
/// sealed : aucune autre classe ne peut hériter de KirikouCharacter.
/// </summary>
public sealed class KirikouCharacter : Character
{
    /// <summary>Crée Kirikou sur sa case de départ.</summary>
    public KirikouCharacter(Position start) : base("Kirikou", start)
    {
    }

    /// <inheritdoc />
    public override string Emoji => "👦🏾";

    /// <inheritdoc />
    public override string AbilityName => "Saut";

    /// <inheritdoc />
    public override string AbilityDescription => "Saute par-dessus le fétiche gardien placé devant lui (2 cases).";

    /// <summary>
    /// Saute par-dessus le gardien situé devant Kirikou et atterrit 2 cases plus loin.
    /// Le GameService s'occupe ensuite de ramasser l'objet et de faire bouger les fétiches.
    /// </summary>
    protected override AbilityResult PerformAbility(Level level)
    {
        GuardFetish? guard = level.GetGuardAt(Position.Step(Facing));
        if (guard == null)
        {
            return AbilityResult.Fail("Aucun fétiche gardien devant toi. Tourne-toi vers lui avec une flèche.");
        }

        Position landing = Position.Step(Facing, 2);
        if (!level.Map.IsWalkable(landing))
        {
            return AbilityResult.Fail("Impossible d'atterrir de l'autre côté.");
        }

        MoveTo(landing);
        return AbilityResult.Ok("Saut : tu passes par-dessus le fétiche gardien !");
    }
}
