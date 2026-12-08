namespace Snake.Core;

using System.Timers;

public class Game(IBoardPrinter boardPrinter, IInputReader inputReader)
{
    private Direction direction = Direction.Right;
    private bool running = true;
    private Snake snake = null!;
    private Board board = null!;
    private Timer? timer;

    public void Start()
    {
        timer?.Dispose();
        snake = new Snake();
        board = new Board(snake.GetPositions());
        direction = Direction.Right;

        timer = new Timer(400);
        timer.Elapsed += Tick;
        timer.Start(); 
    }

    private void GameOver()
    {
        timer?.Stop();
        boardPrinter.PrintGameOver();
        if (inputReader.ReadKeyGameOver())
        {
            direction = Direction.Right;
            Start();
        }
    }

    private void Tick(object? sender, ElapsedEventArgs elapsedEventArgs)
    {
        direction = inputReader.ReadDirection(direction);
        var nextHead = snake.GetNextHead(direction);

        if (board.IsOutOfBounds(nextHead) || snake.IsEatingSelf(nextHead))
        {
            GameOver();
            return;
        }

        if (Snake.IsEating(nextHead, board.applePosition))
        {
            snake.Grow();
            board.SpawnApple(snake.GetPositions());
        }

        snake.MoveTo(nextHead);
        boardPrinter.Print(board.GenerateNextFrame(snake.GetPositions()));
    }
}
