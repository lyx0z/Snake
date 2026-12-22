using Snake.Core;

namespace Snake.Tests;

public abstract class SnakeUnitTests
{
    public class IsEating
    {
        [Fact]
        public void TrueWhen_NextHead_IsOnApple()
        {
            // Arrange
            var nextHead = new Position(Row: 0, Col: 0);
            var apple = new Position(Row: 0, Col: 0);

            // Act
            var isEating = Core.Snake.IsEating(nextHead, apple);

            // Assert
            Assert.True(isEating);
        }

        [Fact]
        public void FalseWhen_NextHead_IsNotOnApple()
        {
            // Arrange
            var nextHead = new Position(Row: 0, Col: 0);
            var apple = new Position(Row: 1, Col: 1);

            // Act
            var isEating = Core.Snake.IsEating(nextHead, apple);

            // Assert
            Assert.False(isEating);
        }
    }

    public class Grow
    {
        [Fact]
        public void When_SnakeEats()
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
    }

    public class IsEatingSelf
    {
        [Fact]
        public void TrueWhen_Head_IsOnBody()
        {
            // Arrange
            var snake = new Core.Snake(
                new Position(Row: 1, Col: 1),
                [new Position(Row: 1, Col: 0)]
            );
            var nextHead = new Position(Row: 1, Col: 0);

            // Act
            var isEatingSelf = snake.IsEatingSelf(nextHead);

            // Assert
            Assert.True(isEatingSelf);
        }

        [Fact]
        public void FalseWhen_Head_IsNotOnBody()
        {
            // Arrange
            var snake = new Core.Snake(
                new Position(Row: 1, Col: 1),
                [new Position(Row: 1, Col: 0)]
            );
            var nextHead = new Position(Row: 1, Col: 2);

            // Act
            var isEatingSelf = snake.IsEatingSelf(nextHead);

            // Assert
            Assert.False(isEatingSelf);
        }
    }

    public class MoveTo
    {
        [Fact]
        public void NextColWhen_DirectionIsRight()
        {
            // Arrange
            var snake = GetSnake();

            // Act
            snake.MoveTo(snake.GetNextHead(Direction.Right));

            // Assert
            Assert.Equal([new Position(Row: 1, Col: 2)], snake.GetPositions());
        }

        [Fact]
        public void LastColWhen_DirectionIsLeft()
        {
            // Arrange
            var snake = GetSnake();

            // Act
            snake.MoveTo(snake.GetNextHead(Direction.Left));

            // Assert
            Assert.Equal([new Position(Row: 1, Col: 0)], snake.GetPositions());
        }

        [Fact]
        public void LastRowWhen_DirectionIsUp()
        {
            // Arrange
            var snake = GetSnake();

            // Act
            snake.MoveTo(snake.GetNextHead(Direction.Up));

            // Assert
            Assert.Equal([new Position(Row: 0, Col: 1)], snake.GetPositions());
        }

        [Fact]
        public void NextRowWhen_DirectionIsDown()
        {
            // Arrange
            var snake = GetSnake();

            // Act
            snake.MoveTo(snake.GetNextHead(Direction.Down));

            // Assert
            Assert.Equal([new Position(Row: 2, Col: 1)], snake.GetPositions());
        }
    }

    public class GetNextHead
    {
        public static TheoryData<Direction, Position> NextHeadCases =>
            new()
            {
                { Direction.Right, new Position(Row: 1, Col: 2) },
                { Direction.Left, new Position(Row: 1, Col: 0) },
                { Direction.Up, new Position(Row: 0, Col: 1) },
                { Direction.Down, new Position(Row: 2, Col: 1) },
            };

        [Theory, MemberData(nameof(NextHeadCases))]
        public void Returns_CorrectPosition(Direction direction, Position expected)
        {
            // Arrange
            var snake = GetSnake();

            // Act
            var nextHead = snake.GetNextHead(direction);

            // Assert
            Assert.Equal(expected, nextHead);
        }
    }

    internal static Core.Snake GetSnake(int headRow = 1, int headCol = 1)
    {
        return new Core.Snake(new Position(headRow, headCol), []);
    }
}
