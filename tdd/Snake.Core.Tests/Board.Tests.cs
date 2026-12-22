namespace Snake.Core.Tests;

public abstract class BoardTests
{
    public class Constructor
    {
        [Fact]
        public void CreatesBoardWithGivenDimensions()
        {
            var board = new Board(3, 5).GetBoard();

            Assert.Equal(15, board.Length);
        }

        [Fact]
        public void CreatesEmptyCellBoard()
        {
            var board = new Board(3, 5).GetBoard();

            foreach (var cell in board)
            {
                Assert.Equal(Cell.Empty, cell);
            }
        }
    }
}