using ChessBoard.Core.Models;

namespace ChessBoard.Core.Logic;

public class BoardLogic
{
    public BoardModel ResetBoard(BoardModel board)
    {
        for (int r = 0; r < board.Size; r++)
        {
            for (int c = 0; c < board.Size; c++)
            {
                board.Grid[r, c].IsLegalNextMove = false;
                board.Grid[r, c].PieceOccupyingCell = string.Empty;
            }
        }

        return board;
    }

    public BoardModel MarkLegalMoves(BoardModel board, CellModel currentCell, string piece)
    {
        ResetBoard(board);

        // Helpful for display purposes
        board.Grid[currentCell.Row, currentCell.Column].PieceOccupyingCell = piece;

        // Start with Knight (common baseline for this activity)
        if (piece.Equals("Knight", StringComparison.OrdinalIgnoreCase))
        {
            MarkValidKnightMoves(board, currentCell);
        }

        return board;
    }

    private BoardModel MarkValidKnightMoves(BoardModel board, CellModel currentCell)
    {
        int r = currentCell.Row;
        int c = currentCell.Column;

        int[,] moves =
        {
            { -2, -1 }, { -2,  1 },
            { -1, -2 }, { -1,  2 },
            {  1, -2 }, {  1,  2 },
            {  2, -1 }, {  2,  1 }
        };

        for (int i = 0; i < moves.GetLength(0); i++)
        {
            int newR = r + moves[i, 0];
            int newC = c + moves[i, 1];

            if (IsOnBoard(board, newR, newC))
            {
                board.Grid[newR, newC].IsLegalNextMove = true;
            }
        }

        return board;
    }

    private bool IsOnBoard(BoardModel board, int row, int column)
    {
        return row >= 0 && row < board.Size && column >= 0 && column < board.Size;
    }
}
