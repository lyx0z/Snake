using Snake.Core;

namespace Snake.Tests;

public class BoardUnitTests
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
}
