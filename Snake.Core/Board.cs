namespace Snake.Core;

public class Board
{
    private readonly Random random = new();
    private int Rows { get; }
    private int Cols { get; }
    public Position applePosition { get; private set; }

    public Board(int rows, int cols, IReadOnlyList<Position> snake)
    {
        Rows = rows;
        Cols = cols;
        SpawnApple(snake);
    }

    internal List<Position> FindValidPos(IReadOnlyList<Position> snake)
    {
        var validPositions = new List<Position>();
        for (var row = 0; row < Rows; row++)
        {
            for (var col = 0; col < Cols; col++)
            {
                var position = new Position(row, col);
                if (!snake.Contains(position))
                {
                    validPositions.Add(position);
                }
            }
        }
        return validPositions;
    }

    private Position PickRandomCell(IReadOnlyList<Position> snake)
    {
        var validPositions = FindValidPos(snake);
        return validPositions[random.Next(0, validPositions.Count)];
    }

    public void SpawnApple(IReadOnlyList<Position> snake)
    {
        applePosition = PickRandomCell(snake);
    }

    public bool IsOutOfBounds(Position nextHead)
    {
        var isRowInside = nextHead.Row >= 0 && nextHead.Row < Rows;
        var isColInside = nextHead.Col >= 0 && nextHead.Col < Cols;

        return !isRowInside || !isColInside;
    }

    public Cell[,] GenerateNextFrame(IReadOnlyList<Position> snake)
    {
        var nextBoard = new Cell[Rows, Cols];
        nextBoard[applePosition.Row, applePosition.Col] = Cell.Apple;
        foreach (var part in snake)
        {
            nextBoard[part.Row, part.Col] = Cell.Snake;
        }

        return nextBoard;
    }
}
