namespace Kirikou.Models;

public class Collectible : IMapElement
{
    public const int DefaultPoints = 10;

    public Collectible(string name, string emoji, Position position, bool isRequired, bool isKey, bool isHidden, int points)
    {
        if (points < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(points), "Un objet ne peut pas valoir des points négatifs.");
        }

        Name = name;
        Emoji = emoji;
        Position = position;
        IsRequired = isRequired;
        IsKey = isKey;
        IsHidden = isHidden;
        Points = points;
    }

    public Collectible(string name, string emoji, Position position, bool isRequired, bool isKey, bool isHidden)
        : this(name, emoji, position, isRequired, isKey, isHidden, DefaultPoints)
    {
    }

    public string Name { get; }

    public string Emoji { get; }

    public Position Position { get; }

    public string Description => Name;

    public bool IsRequired { get; }

    public int Points { get; }

    public bool IsKey { get; }

    public bool IsHidden { get; private set; }

    public bool IsCollected { get; private set; }

    public void Reveal()
    {
        IsHidden = false;
    }

    public void Collect()
    {
        IsCollected = true;
    }

    public override string ToString()
    {
        return $"{Name} {Position}";
    }
}
