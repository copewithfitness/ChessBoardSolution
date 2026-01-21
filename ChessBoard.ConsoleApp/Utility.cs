using ChessBoard.Core.Models;

namespace ChessBoard.ConsoleApp;

internal static class Utility
{
    internal static void PrintBoard(BoardModel board)
    {
        Console.WriteLine();
        Console.Write("    ");
        for (int c = 0; c < board.Size; c++) Console.Write($"{c}   ");
        Console.WriteLine();
        Console.WriteLine("  +" + new string('-', board.Size * 4 - 1) + "+");

        for (int r = 0; r < board.Size; r++)
        {
            Console.Write($"{r} | ");
            for (int c = 0; c < board.Size; c++)
            {
                var cell = board.Grid[r, c];

                // X = occupied, * = legal move, . = empty
                string symbol =
                    !string.IsNullOrWhiteSpace(cell.PieceOccupyingCell) ? "X" :
                    cell.IsLegalNextMove ? "*" : ".";

                Console.Write($"{symbol} | ");
            }
            Console.WriteLine();
            Console.WriteLine("  +" + new string('-', board.Size * 4 - 1) + "+");
        }

        Console.WriteLine("Legend: X = selected piece, * = legal next move, . = empty");
        Console.WriteLine();
    }

    internal static (int row, int col) GetRowAndCol(int boardSize)
    {
        int row = ReadIntInRange($"Enter ROW (0 to {boardSize - 1}): ", 0, boardSize - 1);
        int col = ReadIntInRange($"Enter COLUMN (0 to {boardSize - 1}): ", 0, boardSize - 1);
        return (row, col);
    }

    private static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Invalid input. Please enter a number from {min} to {max}.");
        }
    }
}
