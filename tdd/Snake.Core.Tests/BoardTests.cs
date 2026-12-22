namespace Snake.Core.Tests;

public abstract class BoardTests
{
    public class Constructor
    {
        [Fact]
        public void CreatesEmptyBoard()
        {
            var board = new Board(1, 1);
            
            Assert.Equal(Cell.Empty, board.GetBoard()[0, 0]);
        }

        [Fact]
        public void UnevenBoardDimensionsAreCorrectlySet()
        {
            var board = new Board(row: 2, col: 3);

            Assert.Equal(Cell.Empty, board.GetBoard()[1, 2]);
        }
    }
}
