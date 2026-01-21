namespace ChessBoard.Core.Models;

public class CellModel
{
    public int Row { get; private set; }
    public int Column { get; private set; }

    public string PieceOccupyingCell { get; set; } = string.Empty;
    public bool IsLegalNextMove { get; set; } = false;

    public CellModel(int row, int column)
    {
        Row = row;
        Column = column;
    }
}
