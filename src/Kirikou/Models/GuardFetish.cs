namespace Kirikou.Models;

public sealed class GuardFetish : Fetish
{
        public GuardFetish(Position start) : base(start) { }

        public bool IsDestroyed { get; private set; }

       public override bool BlocksPassage => !IsDestroyed;

        public override bool HurtsOnContact => false;

    public override bool IsActive => !IsDestroyed;


    public override string Emoji => "🗿";

    public override string Description => "Fétiche gardien";
    public void Destroy(GameMap map)
    {
        IsDestroyed = true;
        map.Unblock(Position);
    }

    public override void OnTurn(GameMap map, Character hero)
    {
    }
}
