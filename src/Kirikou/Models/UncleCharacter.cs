namespace Kirikou.Models;

/// <summary>
/// L'oncle de Kirikou (niveau moyen). Capacité : Force.
/// sealed : aucune autre classe ne peut hériter de UncleCharacter.
/// </summary>
public sealed class UncleCharacter : Character
{
    /// <summary>Crée l'oncle sur sa case de départ.</summary>
    public UncleCharacter(Position start) : base("L'oncle de Kirikou", start)
    {
    }

    /// <inheritdoc />
    public override string Emoji => "👨🏾";

    /// <inheritdoc />
    public override string AbilityName => "Force";

    /// <inheritdoc />
    public override string AbilityDescription => "Détruit le fétiche gardien placé juste devant lui.";

    /// <summary>Détruit le fétiche gardien situé sur la case devant l'oncle (dans la direction où il regarde).</summary>
    protected override AbilityResult PerformAbility(Level level)
    {
        GuardFetish? guard = level.GetGuardAt(Position.Step(Facing));
        if (guard == null)
        {
            return AbilityResult.Fail("Aucun fétiche gardien devant toi. Tourne-toi vers lui avec une flèche.");
        }

        guard.Destroy(level.Map);
        return AbilityResult.Ok("Force : le fétiche gardien est détruit !");
    }
}
