namespace ChessBoard.Core.Models;

public class BoardModel
{
    public int Size { get; private set; }
    public CellModel[,] Grid { get; private set; }

    public BoardModel(int size)
    {
        Size = size;
        Grid = new CellModel[size, size];
        InitializeBoard();
    }

    private void InitializeBoard()
    {
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                Grid[r, c] = new CellModel(r, c);
            }
        }
    }
}
