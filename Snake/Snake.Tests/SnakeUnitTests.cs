using Snake.Core;

namespace Snake.Tests;

public class SnakeUnitTests
{
    [Fact]
    public void TestValidPositions()
    {
        //arrange
        var position = new Position(Row: 0, Col: 1);
        var snake = new Core.Snake(
            new Position(Row: 0, Col: 0),
            body: [new Position(Row: 0, Col: 0)]
        );
        var board = new Board(rows: 1, cols: 2, snake.GetPositions());

        //act
        var validPositions = board.FindValidPos(snake.GetPositions());

        //assert
        Assert.Contains(position, validPositions);
        Assert.Equal(
            Cell.Apple,
            board.GenerateNextFrame(snake.GetPositions())[position.Row, position.Col]
        );
    }

    [Theory]
    [InlineData(Direction.Right, 6, 15, 6, 13, 6, 14)]
    [InlineData(Direction.Left, 6, 0, 6, 2, 6, 1)]
    [InlineData(Direction.Up, 0, 8, 2, 8, 1, 8)]
    [InlineData(Direction.Down, 15, 8, 13, 8, 14, 8)]
    public void SnakeDiesOnWallCollision(
        Direction direction,
        int headRow,
        int headCol,
        int tailRow,
        int tailCol,
        int midRow,
        int midCol
    )
    {
        //arrange
        var head = new Position(headRow, headCol);
        var snake = new Core.Snake(
            head,
            [new Position(tailRow, tailCol), new Position(midRow, midCol)]
        );
        var board = new Board(16, 16, snake.GetPositions());

        //act
        var nextHead = snake.GetNextHead(direction);

        //assert
        Assert.False(board.IsOutOfBounds(head));
        Assert.True(board.IsOutOfBounds(nextHead));
    }

    [Fact]
    public void WhenSnakeEatsItGrows()
    {
        //arrange
        var snake = new Core.Snake(new Position(6, 9), [new Position(6, 7), new Position(6, 8)]);
        var beforeLength = snake.GetPositions().Count;

        //act
        snake.Grow();
        snake.MoveTo(snake.GetNextHead(Direction.Right));

        //assert
        Assert.Equal(beforeLength + 1, snake.GetPositions().Count);
    }

    [Fact]
    public void SnakeDiesWhenEatsItself()
    {
        //arrange
        var snake = new Core.Snake(new Position(6, 9), [new Position(6, 7), new Position(6, 8)]);
        var nextHead = new Position(6, 8);

        //act
        var isEatingSelf = snake.IsEatingSelf(nextHead);

        //assert
        Assert.True(isEatingSelf);
    }

    [Theory]
    [InlineData(Direction.Right, 6, 9, 6, 7, 6, 8, 6, 10)]
    [InlineData(Direction.Left, 6, 7, 6, 9, 6, 8, 6, 6)]
    [InlineData(Direction.Up, 5, 8, 7, 8, 6, 8, 4, 8)]
    [InlineData(Direction.Down, 7, 8, 5, 8, 6, 8, 8, 8)]
    public void SnakeMovesInDirection(
        Direction direction,
        int headRow,
        int headCol,
        int tailRow,
        int tailCol,
        int midRow,
        int midCol,
        int newHeadRow,
        int newHeadCol
    )
    {
        //arrange
        var snake = new Core.Snake(
            new Position(headRow, headCol),
            [new Position(tailRow, tailCol), new Position(midRow, midCol)]
        );

        //act
        snake.MoveTo(snake.GetNextHead(direction));

        //assert
        Assert.Equal(
            [
                new Position(midRow, midCol),
                new Position(headRow, headCol),
                new Position(newHeadRow, newHeadCol),
            ],
            snake.GetPositions()
        );
    }

    [Theory]
    [InlineData(Direction.Right, 6, 10)]
    [InlineData(Direction.Left, 6, 8)]
    [InlineData(Direction.Up, 5, 9)]
    [InlineData(Direction.Down, 7, 9)]
    public void GetNextHeadReturnsExpectedPosition(
        Direction direction,
        int expectedRow,
        int expectedCol
    )
    {
        //arrange
        var snake = new Core.Snake(new Position(6, 9), [new Position(6, 7), new Position(6, 8)]);

        //act
        var nextHead = snake.GetNextHead(direction);

        //assert
        Assert.Equal(new Position(expectedRow, expectedCol), nextHead);
    }

    [Theory]
    [InlineData(6, 10, 6, 10, true)]
    [InlineData(6, 10, 3, 3, false)]
    public void IsEatingChecksAppleOverlap(
        int headRow,
        int headCol,
        int appleRow,
        int appleCol,
        bool expected
    )
    {
        //arrange
        var nextHead = new Position(headRow, headCol);
        var apple = new Position(appleRow, appleCol);

        //act
        var isEating = Core.Snake.IsEating(nextHead, apple);

        //assert
        Assert.Equal(expected, isEating);
    }
}
