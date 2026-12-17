using System.Windows;
using CrtSharp.Controls;

namespace CrtSharp;

public partial class MainWindow
{
    private FindDialog? _findDialog;
    private TerminalView? _findDialogTerminal;

    private void FindTerminal_Click(object sender, RoutedEventArgs e)
    {
        if (GetSelectedSession() is { } active)
        {
            OpenFindDialog(active.Terminal);
        }
        else
        {
            StatusText.Text = "请先打开或选择一个终端标签";
        }
    }

    private void OpenFindDialog(TerminalView terminal)
    {
        if (_findDialog is not null && ReferenceEquals(_findDialogTerminal, terminal))
        {
            _findDialog.Activate();
            _findDialog.FocusSearchBox();
            return;
        }

        _findDialog?.Close();
        var dialog = new FindDialog(terminal) { Owner = this };
        dialog.WindowStartupLocation = WindowStartupLocation.Manual;
        dialog.Left = Math.Max(
            SystemParameters.VirtualScreenLeft,
            Left + ActualWidth - dialog.Width - 40);
        dialog.Top = Math.Max(SystemParameters.VirtualScreenTop, Top + 90);
        _findDialog = dialog;
        _findDialogTerminal = terminal;
        dialog.Closed += (_, _) =>
        {
            if (ReferenceEquals(_findDialog, dialog))
            {
                _findDialog = null;
                _findDialogTerminal = null;
            }
        };
        dialog.Show();
        dialog.FocusSearchBox();
    }
}
