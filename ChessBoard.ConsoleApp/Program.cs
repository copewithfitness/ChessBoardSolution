using ChessBoard.Core.Logic;
using ChessBoard.Core.Models;
using ChessBoard.ConsoleApp;

internal class Program
{
    private static void Main()
    {
        const int boardSize = 8;

        var board = new BoardModel(boardSize);
        var logic = new BoardLogic();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ChessBoard (Console) ===");
            Console.WriteLine("Currently supported piece: Knight");
            Utility.PrintBoard(board);

            Console.Write("Enter piece name (Knight) or Q to quit: ");
            string? piece = Console.ReadLine();

            if (string.Equals(piece, "q", StringComparison.OrdinalIgnoreCase))
                break;

            if (!string.Equals(piece, "Knight", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Only 'Knight' is supported in the starter template. Press ENTER to continue.");
                Console.ReadLine();
                continue;
            }

            var (row, col) = Utility.GetRowAndCol(boardSize);
            var selectedCell = board.Grid[row, col];

            logic.MarkLegalMoves(board, selectedCell, piece);

            Console.Clear();
            Console.WriteLine($"Selected: {piece} at ({row}, {col})");
            Utility.PrintBoard(board);

            Console.Write("Press ENTER to try again, or type Q to quit: ");
            string? again = Console.ReadLine();
            if (string.Equals(again, "q", StringComparison.OrdinalIgnoreCase))
                break;
        }
    }
}
