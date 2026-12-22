namespace Snake.Core.Tests;

public abstract class GameTests
{
    public class Constructor
    {
        [Fact]
        public void SpawnsSnake()
        {
            var board = new Board(1, 2);
            new Game(board, start: new Position(0, 1));

            Assert.Equal(Cell.Snake, board.GetBoard()[0, 1]);
        }
    }
}