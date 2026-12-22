using Kirikou.Models;

namespace Kirikou.Services;

public enum GameStatus { NotStarted, Playing, Paused, Won, Lost }


public class GameService
{
    public const int ProtectionLength = 3;

    public event Action<GameStatus>? GameEnded;

    public string PlayerName { get; set; } = "";

    public Character? Hero { get; private set; }

    public Level? Level { get; private set; }

    public GameStatus Status { get; private set; } = GameStatus.NotStarted;

    public int RemainingSeconds { get; private set; }

    public int ProtectionMoves { get; private set; }

    public string Message { get; private set; } = "";

    public bool IsOver => Status == GameStatus.Won || Status == GameStatus.Lost;

    public int ItemsCollected
    {
        get
        {
            if (Level == null)
            {
                return 0;
            }

            int count = 0;
            foreach (Collectible item in Level.Items)
            {
                if (item.IsCollected)
                {
                    count++;
                }
            }
            return count;
        }
    }

    public int ItemsPoints
    {
        get
        {
            if (Level == null)
            {
                return 0;
            }

            int total = 0;
            foreach (Collectible item in Level.Items)
            {
                if (item.IsCollected)
                {
                    total += item.Points;
                }
            }
            return total;
        }
    }

    public int MissionBonus => Status == GameStatus.Won ? 100 : 0;

    public int TimeBonus => Status == GameStatus.Won ? 2 * RemainingSeconds : 0;

    public int LivesBonus => Status == GameStatus.Won && Hero != null ? 30 * Hero.Lives : 0;

    public int Score => ItemsPoints + MissionBonus + TimeBonus + LivesBonus;

    public int TimeUsed => Level == null ? 0 : Level.TimeLimitSeconds - RemainingSeconds;


    public void StartGame(Character hero, Level level)
    {
        if (hero == null)
        {
            throw new ArgumentNullException(nameof(hero));
        }
        if (level == null)
        {
            throw new ArgumentNullException(nameof(level));
        }

        if (Hero != null)
        {
            Hero.LifeLost -= OnHeroLifeLost;
        }
        hero.LifeLost += OnHeroLifeLost;

        Hero = hero;
        Level = level;
        Status = GameStatus.Playing;
        RemainingSeconds = level.TimeLimitSeconds;
        ProtectionMoves = 0;
        Message = "C'est parti ! " + level.Mission;
    }

    
    public void MoveHero(Direction d)
    {
        EnsurePlaying();
        if (Hero == null || Level == null)
        {
            return; }

        Position target = Hero.Position.Step(d);
        if (!Hero.Move(d, Level.Map))
        {
            throw new InvalidMoveException(BlockedMessage(target));
        }

        Message = "";
        AfterHeroMoved();
    }

    
    public AbilityResult UseAbility()
    {
        EnsurePlaying();
        if (Hero == null || Level == null)
        {
            return AbilityResult.Fail("Aucune partie en cours.");
        }

        Position old = Hero.Position;
        AbilityResult result = Hero.UseAbility(Level);

        Message = "";
        if (Hero.Position != old)
        {
            AfterHeroMoved();
        }

        
        if (Message == "")
        {
            Message = result.Message;
        }
        else
        {
            Message = result.Message + " " + Message;
        }
        return result;
    }

    public void TogglePause()
    {
        if (Status == GameStatus.Playing)
        {
            Status = GameStatus.Paused;
            Message = "Jeu en pause.";
        }
        else if (Status == GameStatus.Paused)
        {
            Status = GameStatus.Playing;
            Message = "C'est reparti !";
        }
        else if (Status == GameStatus.NotStarted)
        {
            throw new InvalidActionException("Aucune partie en cours.");
        }
        else
        {
            throw new InvalidActionException("La partie est terminée.");
        }
    }

    public void Tick()
    {
        if (Status != GameStatus.Playing)
        {
            return;
        }

        RemainingSeconds--;
        if (RemainingSeconds <= 0)
        {
            RemainingSeconds = 0;
            EndGame(GameStatus.Lost, "Le temps est écoulé… Karaba a gagné cette fois.");
        }
    }

    private void EnsurePlaying()
    {
        if (Hero == null || Level == null || Status == GameStatus.NotStarted)
        {
            throw new InvalidActionException("Aucune partie en cours.");
        }
        if (Status == GameStatus.Paused)
        {
            throw new InvalidActionException("Le jeu est en pause : appuie sur P.");
        }
        if (IsOver)
        {
            throw new InvalidActionException("La partie est terminée.");
        }
    }

    private void EndGame(GameStatus status, string message)
    {
        Status = status;
        Message = message;
        GameEnded?.Invoke(status);
    }

    private void OnHeroLifeLost(int livesLeft)
    {
        if (Status != GameStatus.Playing)
        {
            return;
        }

        if (livesLeft == 0)
        {
            EndGame(GameStatus.Lost, "Tu n'as plus de vie… Karaba a gagné cette fois.");
        }
        else
        {
            Message = $"Aïe ! Un fétiche errant t'a touché : tu perds une vie (il t'en reste {livesLeft}).";
        }
    }

    private string BlockedMessage(Position target)
    {
        if (Level == null)
        {
            return "Le chemin est bloqué.";
        }

        GameMap map = Level.Map;
        if (Level.GetGuardAt(target) != null)
        {
            return "Un fétiche gardien bloque le chemin. Appuie sur Espace pour utiliser ta capacité.";
        }
        if (map.IsDoor(target) && !map.DoorsOpen)
        {
            return "Ce passage est fermé : il faut d'abord ramasser la clé.";
        }
        if (map.IsExit(target) && !map.IsExitOpen)
        {
            return "La sortie est fermée : ramasse d'abord tous les objets.";
        }
        if (map.IsWall(target))
        {
            return "Un mur bloque le chemin.";
        }
        return "Le chemin est bloqué.";
    }

    private void AfterHeroMoved()
    {
        if (Hero == null || Level == null)
        {
            return;
        }

        GameMap map = Level.Map;

        Collectible? item = Level.GetItemAt(Hero.Position);
        if (item != null)
        {
            item.Collect();
            Message = $"Tu as ramassé : {item.Name} {item.Emoji} (+{item.Points} points).";

            if (item.IsKey)
            {
                map.OpenDoors();
                Message += " La clé ouvre les passages fermés !";
            }

            if (Level.IsMissionComplete() && !map.IsExitOpen)
            {
                map.OpenExit();
                Message += " Tous les objets sont ramassés : la sortie Z est ouverte !";
            }
        }

        CheckContact();

        if (Status == GameStatus.Playing && Hero.Position == map.Exit && map.IsExitOpen)
        {
            EndGame(GameStatus.Won, "Bravo, mission réussie ! Le village te remercie.");
            return;
        }

        if (Status == GameStatus.Playing)
        {
            foreach (Fetish fetish in Level.Fetishes)
            {
                if (fetish.IsActive)
                {
                    fetish.OnTurn(map, Hero);
                }
            }
        }

        CheckContact();
        if (ProtectionMoves > 0)
        {
            ProtectionMoves--;
        }
    }

    private void CheckContact()
    {
        if (Hero == null || Level == null)
        {
            return;
        }
        if (Status != GameStatus.Playing || ProtectionMoves > 0)
        {
            return;
        }

        bool touched = false;
        foreach (Fetish fetish in Level.Fetishes)
        {
            if (fetish.IsActive && fetish.HurtsOnContact && fetish.Position == Hero.Position)
            {
                touched = true;
                break;
            }
        }

        if (touched)
        {
            ProtectionMoves = ProtectionLength;
            Hero.LoseLife(); // déclenche l'événement LifeLost → OnHeroLifeLost
        }
    }
}
