namespace Snake.Core;

public class Board(int row, int col)
{
    private Cell[,] board = new Cell[row, col];

    public Cell[,] GetBoard() => board;

    public void SetCell(int row, int col, Cell cell)
    {
        board[row, col] = cell;
    }
}