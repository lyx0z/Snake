using Snake.Core;

namespace Snake.WebUI.Services;

public class WebPrint : IBoardPrinter
{
    private string[,] Colors { get; set; } = new string[0, 0];

    public void Print(Cell[,] board)
    {
        var nextColors = new string[board.GetLength(0), board.GetLength(1)];

        for (var row = 0; row < board.GetLength(0); row++)
        {
            for (var col = 0; col < board.GetLength(1); col++)
            {
                nextColors[row, col] = ChooseColor(board[row, col]);
            }
        }

        Colors = nextColors;
    }

    private static string ChooseColor(Cell cell) =>
        cell switch
        {
            Cell.Snake => "color:MediumSeaGreen;",
            Cell.Apple => "color:Tomato;",
            Cell.Empty => "color:LightGray;",
            _ => throw new ArgumentOutOfRangeException(nameof(cell), cell, null),
        };

    public void PrintGameOver()
    {
    }
}