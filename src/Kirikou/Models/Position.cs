namespace Kirikou.Models;

/// <summary>Les quatre directions dans lesquelles un personnage peut se déplacer ou regarder.</summary>
public enum Direction { Up, Down, Left, Right }

/// <summary>Méthodes utiles sur les directions (classe statique, méthodes d'extension).</summary>
public static class DirectionExtensions
{
    /// <summary>Retourne la direction opposée : Haut ↔ Bas, Gauche ↔ Droite.</summary>
    public static Direction Opposite(this Direction d)
    {
        switch (d)
        {
            case Direction.Up:
                return Direction.Down;
            case Direction.Down:
                return Direction.Up;
            case Direction.Left:
                return Direction.Right;
            default: // Direction.Right
                return Direction.Left;
        }
    }

    /// <summary>Retourne une petite flèche pour afficher la direction à l'écran.</summary>
    public static string Arrow(this Direction d)
    {
        switch (d)
        {
            case Direction.Up:
                return "↑";
            case Direction.Down:
                return "↓";
            case Direction.Left:
                return "←";
            default: // Direction.Right
                return "→";
        }
    }
}

/// <summary>
/// Une case de la grille. X = colonne (0 à gauche), Y = ligne (0 en haut).
/// C'est une STRUCTURE (type valeur) en lecture seule : X et Y ne changent plus après la création.
/// On redéfinit (override) Equals, GetHashCode et ToString, hérités de object,
/// pour que deux positions avec les mêmes X et Y soient considérées comme égales.
/// </summary>
public readonly struct Position
{
    /// <summary>Crée une position.</summary>
    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>Colonne (0 = tout à gauche).</summary>
    public int X { get; }

    /// <summary>Ligne (0 = tout en haut).</summary>
    public int Y { get; }

    /// <summary>Retourne la position obtenue en avançant de "distance" cases dans la direction d.</summary>
    public Position Step(Direction d, int distance = 1)
    {
        switch (d)
        {
            case Direction.Up:
                return new Position(X, Y - distance);
            case Direction.Down:
                return new Position(X, Y + distance);
            case Direction.Left:
                return new Position(X - distance, Y);
            default: // Direction.Right
                return new Position(X + distance, Y);
        }
    }

    /// <summary>Vrai si l'autre case touche celle-ci par un côté (pas en diagonale).</summary>
    public bool IsAdjacentTo(Position other)
    {
        int manhattan = Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
        return manhattan == 1;
    }

    /// <summary>
    /// Distance "en carré" : le plus grand écart entre les colonnes ou entre les lignes.
    /// Une distance &lt;= 3 veut dire "dans le carré de 7 × 7 cases autour de moi".
    /// </summary>
    public int DistanceTo(Position other)
    {
        return Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));
    }

    /// <summary>Deux positions sont égales si elles ont le même X et le même Y.</summary>
    public override bool Equals(object? obj)
    {
        if (obj is Position other)
        {
            return X == other.X && Y == other.Y;
        }
        return false;
    }

    /// <summary>Code utilisé par HashSet : il doit être le même pour deux positions égales.</summary>
    public override int GetHashCode()
    {
        return X * 1000 + Y;
    }

    /// <summary>Texte lisible, pratique pour le débogage : "(3, 5)".</summary>
    public override string ToString()
    {
        return $"({X}, {Y})";
    }

    /// <summary>Permet d'écrire a == b entre deux positions.</summary>
    public static bool operator ==(Position a, Position b)
    {
        return a.Equals(b);
    }

    /// <summary>Permet d'écrire a != b entre deux positions.</summary>
    public static bool operator !=(Position a, Position b)
    {
        return !a.Equals(b);
    }
}
