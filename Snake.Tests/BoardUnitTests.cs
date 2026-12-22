using Snake.Core;

namespace Snake.Tests;

public abstract class BoardUnitTests
{
    public class IsOutOfBounds
    {
        public static TheoryData<Position> OutOfBoundsPositions =>
            [
                new Position(Row: -1, Col: 0),
                new Position(Row: 16, Col: 0),
                new Position(Row: 0, Col: -1),
                new Position(Row: 0, Col: 16),
            ];

        public static TheoryData<Position> InBoundsPositions =>
            [
                new Position(Row: 0, Col: 0),
                new Position(Row: 0, Col: 15),
                new Position(Row: 15, Col: 0),
                new Position(Row: 15, Col: 15),
            ];

        [Theory, MemberData(nameof(OutOfBoundsPositions))]
        public void ReturnsTrue_WhenPositionIsOutsideBoard(Position position)
        {
            // Arrange
            var board = new Board(rows: 16, cols: 16, []);

            // Act
            var result = board.IsOutOfBounds(position);

            // Assert
            Assert.True(result);
        }

        [Theory, MemberData(nameof(InBoundsPositions))]
        public void ReturnsFalse_WhenPositionIsInsideBoard(Position position)
        {
            // Arrange
            var board = new Board(rows: 16, cols: 16, []);

            // Act
            var result = board.IsOutOfBounds(position);

            // Assert
            Assert.False(result);
        }
    }

    public class FindValidPos
    {
        [Fact]
        public void ReturnsFreePosition_WhenSnakeIsOnBoard()
        {
            // Arrange
            var expectedPosition = new Position(Row: 0, Col: 1);
            var snake = new Core.Snake(new Position(Row: 0, Col: 0), []);
            var board = new Board(rows: 1, cols: 2, snake.GetPositions());

            // Act
            var validPositions = board.FindValidPos(snake.GetPositions());

            // Assert
            Assert.Single(validPositions, expectedPosition);
        }
    }

    public class GenerateNextFrame
    {
        [Fact]
        public void PlacesAppleOnEmptyCell_WhenOnlyOneCellIsFree()
        {
            // Arrange
            var expected = new Position(Row: 0, Col: 1);
            var snake = new Core.Snake(new Position(Row: 0, Col: 0), []);
            var board = new Board(rows: 1, cols: 2, snake.GetPositions());

            // Act
            var frame = board.GenerateNextFrame(snake.GetPositions());

            // Assert
            Assert.Equal(Cell.Apple, frame[expected.Row, expected.Col]);
        }
    }
}
