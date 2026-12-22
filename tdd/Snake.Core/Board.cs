namespace Snake.Core;

public class Board(int x, int y)
{
    private Cell[,] board = new Cell[x, y];

    public Cell[,] GetBoard()
    {
        return board;
    }
}