using System;
using System.Windows.Forms;

namespace ChessBoard.WinFormsApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FrmChessBoard());
    }
}
