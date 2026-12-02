using Snake.Core;

namespace Snake.WebUI.Services;

public class InputReader : IInputReader
{
    public Direction ReadDirection(Direction currentDirection)
    {
        return Direction.Right;
    }

    public bool ReadKeyGameOver()
    {
        return false;
    }
}