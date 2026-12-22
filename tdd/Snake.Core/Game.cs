namespace Snake.Core;

public class Game
{
    private Position snake;
    private Board board;

    public Game(Board board, Position start)
    {
        board.SetCell(start, Cell.Snake);
        this.board = board;
        snake = start;
    }

    public void Move()
    {
        board.SetCell(snake, Cell.Empty);
        var newSnake = new Position(snake.Row, snake.Col + 1);
        board.SetCell(newSnake, Cell.Snake);
        snake = newSnake;
    }

}