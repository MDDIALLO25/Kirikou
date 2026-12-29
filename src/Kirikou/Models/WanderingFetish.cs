namespace Kirikou.Models;

public sealed class WanderingFetish : Fetish
{
        public WanderingFetish(Position start, Direction heading) : base(start)
    {
        Heading = heading;
    }
    
    public Direction Heading { get; private set; }

    public override bool BlocksPassage => false;
    public override string Emoji => "👻";

       public override string Description => "Fétiche errant";

    public override void OnTurn(GameMap map, Character hero)
    {
        Position next = Position.Step(Heading);
        if (map.IsWalkable(next))
        {
            Position = next;
        }
        else
        {
            Heading = Heading.Opposite();
        }
    }
}
