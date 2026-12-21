using Snake.Core;

namespace Snake.Tests;

public class SnakeUnitTests
{
    [Theory]
    [InlineData(Direction.Right, 0, 15, 0, 14)]
    [InlineData(Direction.Left, 0, 0, 0, 1)]
    [InlineData(Direction.Up, 0, 0, 1, 0)]
    [InlineData(Direction.Down, 15, 0, 14, 0)]
    public void SnakeDiesOnWallCollision(
        Direction direction,
        int headRow,
        int headCol,
        int tailRow,
        int tailCol
    )
    {
        // Arrange
        var head = new Position(headRow, headCol);
        var snake = GetSnake(headRow, headCol, tailRow, tailCol);
        var board = new Board(16, 16, snake.GetPositions());

        // Act
        var nextHead = snake.GetNextHead(direction);

        // Assert
        Assert.False(board.IsOutOfBounds(head));
        Assert.True(board.IsOutOfBounds(nextHead));
    }

    [Fact]
    public void WhenSnakeEatsItGrows()
    {
        // Arrange
        var snake = GetSnake();
        var lengthBeforeGrowing = snake.GetPositions().Count;

        // Act
        snake.Grow();
        snake.MoveTo(snake.GetNextHead(Direction.Right));

        // Assert
        Assert.Equal(lengthBeforeGrowing + 1, snake.GetPositions().Count);
    }

    [Fact]
    public void SnakeDiesWhenEatsItself()
    {
        // Arrange
        var snake = GetSnake();
        var nextHead = new Position(1, 0);

        // Act
        var isEatingSelf = snake.IsEatingSelf(nextHead);

        // Assert
        Assert.True(isEatingSelf);
    }

    [Fact]
    public void SnakeDoesntDieWhenNotEatingSelf()
    {
        // Arrange
        var snake = GetSnake();
        var nextHead = new Position(1, 2);

        // Act
        var isEatingSelf = snake.IsEatingSelf(nextHead);

        // Assert
        Assert.False(isEatingSelf);
    }

    [Theory]
    [InlineData(Direction.Right, 1, 1, 1, 0, 1, 2)]
    [InlineData(Direction.Left, 1, 1, 1, 2, 1, 0)]
    [InlineData(Direction.Up, 1, 1, 2, 1, 0, 1)]
    [InlineData(Direction.Down, 1, 1, 0, 1, 2, 1)]
    public void SnakeMovesInDirection(
        Direction direction,
        int headRow,
        int headCol,
        int tailRow,
        int tailCol,
        int newHeadRow,
        int newHeadCol
    )
    {
        // Arrange
        var snake = GetSnake(headRow, headCol, tailRow, tailCol);

        // Act
        snake.MoveTo(snake.GetNextHead(direction));

        // Assert
        Assert.Equal(
            [new Position(headRow, headCol), new Position(newHeadRow, newHeadCol)],
            snake.GetPositions()
        );
    }

    [Theory]
    [InlineData(Direction.Right, 1, 2)]
    [InlineData(Direction.Left, 1, 0)]
    [InlineData(Direction.Up, 0, 1)]
    [InlineData(Direction.Down, 2, 1)]
    public void GetNextHeadReturnsExpectedPosition(
        Direction direction,
        int expectedRow,
        int expectedCol
    )
    {
        // Arrange
        var snake = GetSnake();

        // Act
        var nextHead = snake.GetNextHead(direction);

        // Assert
        Assert.Equal(new Position(expectedRow, expectedCol), nextHead);
    }

    [Fact]
    public void IsEatingTrueWhenNextHeadIsOnApple()
    {
        // Arrange
        var nextHead = new Position(0, 0);
        var apple = new Position(0, 0);

        // Act
        var isEating = Core.Snake.IsEating(nextHead, apple);

        // Assert
        Assert.True(isEating);
    }

    [Fact]
    public void IsEatingFalseWhenNextHeadIsNotOnApple()
    {
        // Arrange
        var nextHead = new Position(0, 0);
        var apple = new Position(1, 1);

        // Act
        var isEating = Core.Snake.IsEating(nextHead, apple);

        // Assert
        Assert.False(isEating);
    }

    private static Core.Snake GetSnake(
        int headRow = 1,
        int headCol = 1,
        int tailRow = 1,
        int tailCol = 0
    )
    {
        return new Core.Snake(new Position(headRow, headCol), [new Position(tailRow, tailCol)]);
    }
}
