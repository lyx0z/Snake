namespace Snake.Core;

public class Game
{
    public Game(Board board, Position start)
    {
        board.SetCell(start.Row, start.Col, Cell.Snake);
    }
}