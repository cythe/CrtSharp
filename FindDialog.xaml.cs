using System.Windows;
using System.Windows.Input;
using CrtSharp.Controls;

namespace CrtSharp;

public partial class FindDialog : Window
{
    private readonly TerminalView _terminal;

    public FindDialog(TerminalView terminal)
    {
        _terminal = terminal;
        InitializeComponent();
        _terminal.SearchResultsChanged += OnSearchResultsChanged;
        Loaded += (_, _) => FocusSearchBox();
        Closed += (_, _) =>
        {
            _terminal.SearchResultsChanged -= OnSearchResultsChanged;
            _ = _terminal.ClearSearchAsync();
            _ = _terminal.FocusTerminalAsync();
        };
    }

    public void FocusSearchBox()
    {
        SearchBox.Focus();
        SearchBox.SelectAll();
    }

    private async Task FindAsync(bool previous, bool incremental)
    {
        var query = SearchBox.Text;
        if (string.IsNullOrEmpty(query))
        {
            ResultText.Text = string.Empty;
            await _terminal.ClearSearchAsync();
            return;
        }

        await _terminal.FindAsync(
            query,
            MatchCaseBox.IsChecked == true,
            previous,
            incremental);
    }

    private async void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) =>
        await FindAsync(previous: false, incremental: true);

    private async void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            await FindAsync(
                previous: Keyboard.Modifiers.HasFlag(ModifierKeys.Shift),
                incremental: false);
        }
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            Close();
        }
    }

    private async void SearchPrevious_Click(object sender, RoutedEventArgs e) =>
        await FindAsync(previous: true, incremental: false);

    private async void SearchNext_Click(object sender, RoutedEventArgs e) =>
        await FindAsync(previous: false, incremental: false);

    private async void MatchCaseBox_Click(object sender, RoutedEventArgs e) =>
        await FindAsync(previous: false, incremental: true);

    private void OnSearchResultsChanged(object? sender, TerminalSearchResultEventArgs e)
    {
        if (!IsLoaded)
        {
            return;
        }

        ResultText.Text = e.Count == 0
            ? "无结果"
            : e.Index >= 0 ? $"{e.Index + 1}/{e.Count}" : $"{e.Count}+";
    }
}
