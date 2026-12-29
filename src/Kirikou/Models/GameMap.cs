namespace Kirikou.Models;

public class GameMap
{
        private readonly char[,] _tiles;

        private readonly HashSet<Position> _blocked = new HashSet<Position>();

        public GameMap(string[] rows)
    {
        if (rows == null || rows.Length == 0 || rows[0].Length == 0)
        {
            throw new ArgumentException("La carte est vide.");
        }

        Height = rows.Length;
        Width = rows[0].Length;
        _tiles = new char[Width, Height];

        bool hasStart = false;
        bool hasExit = false;

        for (int y = 0; y < Height; y++)
        {
            if (rows[y].Length != Width)
            {
                throw new ArgumentException($"La ligne {y} n'a pas la même longueur que les autres.");
            }

            for (int x = 0; x < Width; x++)
            {
                char symbol = rows[y][x];

                if (symbol == 'A')
                {
                    Start = new Position(x, y);
                    hasStart = true;
                }
                else if (symbol == 'Z')
                {
                    Exit = new Position(x, y);
                    hasExit = true;
                }

                
                if (symbol == '#' || symbol == 'P' || symbol == 'Z')
                {
                    _tiles[x, y] = symbol;
                }
                else
                {
                    _tiles[x, y] = '.';
                }
            }
        }

        if (!hasStart || !hasExit)
        {
            throw new ArgumentException("La carte doit contenir un départ 'A' et une sortie 'Z'.");
        }
    }

        public int Width { get; }

   
    public int Height { get; }

    
    public Position Start { get; }

    
    public Position Exit { get; }

   
    public bool DoorsOpen { get; private set; }

    
    public bool IsExitOpen { get; private set; }

    
    public bool IsInside(Position p)
    {
        return p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height;
    }

    
    public bool IsWall(Position p)
    {
        return !IsInside(p) || _tiles[p.X, p.Y] == '#';
    }

   
    {
        return IsInside(p) && _tiles[p.X, p.Y] == 'P';
    }

    
    public bool IsExit(Position p)
    {
        return IsInside(p) && _tiles[p.X, p.Y] == 'Z';
    }
    public bool IsWalkable(Position p)
    {
        if (IsWall(p))
        {
            return false;
        }
        if (IsDoor(p) && !DoorsOpen)
        {
            return false;
        }
        if (IsExit(p) && !IsExitOpen)
        {
            return false;
        }
        return !_blocked.Contains(p);
    }
    public void OpenDoors()
    {
        DoorsOpen = true;
    }

        public void OpenExit()
    {
        IsExitOpen = true;
    }

      public void Block(Position p)
    {
        _blocked.Add(p);
    }

    
    public void Unblock(Position p)
    {
        _blocked.Remove(p);
    }
}
