using Microsoft.AspNetCore.Components.Web;
using Snake.Core;

namespace Snake.WebUI.Services;

public class InputReader : IInputReader
{
    private string? lastKey;

    public void HandleKeyDown(KeyboardEventArgs e)
    {
        lastKey = e.Key;
    }

    public Direction ReadDirection(Direction currentDirection)
    {
        var key = lastKey;
        lastKey = null;
        return key is null ? currentDirection : GetDirection(key, currentDirection);
    }

    public bool ReadKeyGameOver()
    {
        return false;
    }

    private static Direction GetDirection(string key, Direction current) =>
        key switch
        {
            "ArrowUp" or "w" when current != Direction.Down => Direction.Up,
            "ArrowDown" or "s" when current != Direction.Up => Direction.Down,
            "ArrowLeft" or "a" when current != Direction.Right => Direction.Left,
            "ArrowRight" or "d" when current != Direction.Left => Direction.Right,
            _ => current,
        };
}
