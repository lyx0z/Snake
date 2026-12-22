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
            
            board.SetCell(0, 0, Cell.Snake);
            
            Assert.Equal(Cell.Snake, board.GetBoard()[0, 0]);
        }

        [Fact]
        public void UpdatesCorrectCellInUnevenBoard()
        {
            var board = new Board(row: 2, col: 3);

            board.SetCell(row: 1, col: 2, Cell.Snake);

            Assert.Equal(Cell.Snake, board.GetBoard()[1,2]);
            Assert.Equal(Cell.Empty, board.GetBoard()[0,0]);
        }
    }
}
