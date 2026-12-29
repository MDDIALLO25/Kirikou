namespace Kirikou.Models;

public abstract class Fetish : IMapElement
{
    protected Fetish(Position start)
    {
        Position = start;
    }

    public Position Position { get; protected set; }

    public abstract bool BlocksPassage { get; }

    public abstract bool HurtsOnContact { get; }

    public virtual bool IsActive => true;

    public abstract string Emoji { get; }

    public abstract string Description { get; }

    public abstract void OnTurn(GameMap map, Character hero);

    public override string ToString()
    {
        return $"{Description} {Position}";
    }
}
