namespace Snake.Core;

public class Board(int row, int col)
{
    private Cell[,] board = new Cell[row, col];

    public Cell[,] GetBoard() => board;
}