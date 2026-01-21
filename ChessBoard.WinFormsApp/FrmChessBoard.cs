using System;
using System.Drawing;
using System.Windows.Forms;
using ChessBoard.Core.Logic;
using ChessBoard.Core.Models;

namespace ChessBoard.WinFormsApp
{
    public class FrmChessBoard : Form
    {
        private readonly BoardModel _board;
        private readonly BoardLogic _logic;
        private readonly Button[,] _buttons;
        private readonly ComboBox _cmbPieces;

        private const int BoardSize = 8;

        public FrmChessBoard()
        {
            Text = "ChessBoard (WinForms)";
            StartPosition = FormStartPosition.CenterScreen;

            _board = new BoardModel(BoardSize);
            _logic = new BoardLogic();
            _buttons = new Button[BoardSize, BoardSize];

            // Piece selector (starter uses Knight)
            _cmbPieces = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Left = 10,
                Top = 10,
                Width = 200
            };
            _cmbPieces.Items.Add("Knight");
            _cmbPieces.SelectedIndex = 0;

            Controls.Add(_cmbPieces);

            SetUpButtons();
            UpdateButtons();
        }

        private void SetUpButtons()
        {
            const int cellSize = 45;
            const int leftOffset = 10;
            const int topOffset = 50; // leave space for combo box

            // Size the form to fit the grid
            ClientSize = new Size(leftOffset + (cellSize * BoardSize) + 10, topOffset + (cellSize * BoardSize) + 10);

            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    var btn = new Button
                    {
                        Width = cellSize,
                        Height = cellSize,
                        Left = leftOffset + (c * cellSize),
                        Top = topOffset + (r * cellSize),
                        Tag = new Point(r, c), // store row/col
                        Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold)
                    };

                    btn.Click += BtnSquareClickEH;

                    _buttons[r, c] = btn;
                    Controls.Add(btn);
                }
            }
        }

        private void BtnSquareClickEH(object? sender, EventArgs e)
        {
            // Safety checks
            if (sender is not Button btn) return;
            if (btn.Tag is not Point p) return;

            // Piece selection (starter template uses Knight)
            string piece = _cmbPieces.SelectedItem?.ToString() ?? "Knight";

            // Get the clicked cell
            int row = p.X;
            int col = p.Y;

            var selectedCell = _board.Grid[row, col];

            // Invoke business logic to mark legal moves
            _logic.MarkLegalMoves(_board, selectedCell, piece);

            // Refresh UI
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            for (int r = 0; r < BoardSize; r++)
            {
                for (int c = 0; c < BoardSize; c++)
                {
                    var cell = _board.Grid[r, c];

                    // X = selected piece, * = legal move, "" = empty
                    string text =
                        !string.IsNullOrWhiteSpace(cell.PieceOccupyingCell) ? "X" :
                        cell.IsLegalNextMove ? "*" :
                        "";

                    _buttons[r, c].Text = text;

                    // Optional: chessboard coloring for clarity
                    _buttons[r, c].BackColor = ((r + c) % 2 == 0) ? Color.WhiteSmoke : Color.Gainsboro;
                }
            }
        }
    }
}
