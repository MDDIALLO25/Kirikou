namespace Kirikou.Models;

public class InvalidMoveException : Exception
{
    public InvalidMoveException(string message) : base(message) { }
}

public class InvalidActionException : Exception
{
    public InvalidActionException(string message) : base(message) { }
}
