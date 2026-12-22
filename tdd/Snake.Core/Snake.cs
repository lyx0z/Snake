namespace Snake.Core;

public class Snake
{
    private readonly List<Position> snake = [];

    public Snake(Position start, int length)
    {
        for (var i = 0; i < length; i++)
        {
            snake.Add(start with { Col = start.Col - i });
        }
    }

    public IReadOnlyList<Position> GetSnake() => snake;
}
