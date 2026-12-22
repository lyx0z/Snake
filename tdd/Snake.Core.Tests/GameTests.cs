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
    public class Move
    {
        [Fact]
        public void SnakeMovesToNextColumn()
        {
            var board = new Board(1, 2);
            var game = new Game(board, start: new Position(0, 0));

            game.Move();

            Assert.Equal(Cell.Snake, board.GetBoard()[0, 1]);
        }
    }
}