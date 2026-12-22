namespace Snake.Core.Tests;

public abstract class SnakeTests
{
    public class Constructor
    {
        [Fact]
        public void PlacesBodyLeftOfHead()
        {
            var expected = new List<Position> { new(0, 3), new(0, 2), new(0, 1) };

            var snake = new Snake(start: new Position(0, 3), length: 3);

            Assert.Equal(expected, snake.GetSnake());
        }
    }

    public class Move
    {
        [Fact]
        public void SnakeToNextColumnIfDirectionIsRight()
        {
            var snake = new Snake(start: new Position(0, 0), length: 1);
            var expected = new List<Position> {new(0, 1)};
            
            snake.Move(Direction.Right);
            
            Assert.Equal(expected, snake.GetSnake());
        }
    }
}