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

    public class SetCell
    {
        [Fact]
        public void UpdatesCell()
        {
            var board = new Board(1, 1);
            var snake = new Position(0, 0);
            
            board.SetCell(snake, Cell.Snake);
            
            Assert.Equal(Cell.Snake, board.GetBoard()[0, 0]);
        }

        [Fact]
        public void UpdatesCorrectCellInUnevenBoard()
        {
            var board = new Board(row: 2, col: 3);
            var snake = new Position(1, 2);

            board.SetCell(snake, Cell.Snake);

            Assert.Equal(Cell.Snake, board.GetBoard()[1,2]);
            Assert.Equal(Cell.Empty, board.GetBoard()[0,0]);
        }
    }
}
