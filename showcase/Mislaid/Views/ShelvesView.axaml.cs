using Avalonia.Controls;
using Avalonia.Interactivity;
using Millwork.Controls;
using Mislaid.Data;
using Mislaid.ViewModels;

namespace Mislaid.Views;

public partial class ShelvesView : UserControl
{
    private ShelvesViewModel Model => (ShelvesViewModel)DataContext!;
    private DataGridColumn Column(string key) => Register.Columns.First(column => column.Key == key);

    public ShelvesView()
    {
        InitializeComponent();
        Register.RowKeySelector = row => ((LostItem)row).Tag;
        Register.RowHeightSelector = row => ((LostItem)row).IsFragile ? 48 : double.NaN;

        var what = Column("what"); what.IsReadOnly = false; what.ValueSetter = (row, value) => ((LostItem)row).What = (string)value!;
        what.EditValidator = (_, value) => string.IsNullOrWhiteSpace(value as string) ? "It has to be something." : null;
        var worth = Column("worth"); worth.IsReadOnly = false; worth.ValueSetter = (row, value) => ((LostItem)row).Worth = decimal.Parse($"{value}");
        worth.EditValidator = (_, value) => decimal.TryParse($"{value}", out var amount) && amount >= 0 ? null : "A number, zero or more.";

        WorthEditor.Content = Register.CreateFilterEditor(worth); Chooser.Content = Register.CreateColumnChooser();
        ((ColumnFilterEditor)WorthEditor.Content).Applied += (_, _) => DayBook.Write("Filter editor", "Put on the Worth column");
        ((ColumnFilterEditor)WorthEditor.Content).Cleared += (_, _) => DayBook.Write("Filter editor", "Taken off the Worth column");
        Register.HeaderGroups.Add(new DataGridColumnGroup { Header = "Found", Columns = { Column("where"), Column("found") } });
        Register.PropertyChanged += (_, change) => { if (change.Property == DataGrid.LoadErrorProperty) { Broken.Content = Register.LoadError; Broken.IsOpen = Register.LoadError is not null; } };
        DataContextChanged += (_, _) => { if (DataContext is not ShelvesViewModel model) return; Register.SaveEditAsync = model.SaveAsync; Register.DataSource = model.LoadAsync; _ = Register.ReloadAsync(); };
    }

    private async void OnRetry(object? sender, RoutedEventArgs e) { Model.IsLineCut = false; await Register.ReloadAsync(); }
    private void OnSearchCleared(object? sender, EventArgs e) => DayBook.Write("Search bar", "Cleared");
    private void OnRowActivated(object? sender, DataGridRowEventArgs e) => DayBook.Write("Row activated", ((LostItem)e.Item).Tag);
    private void OnRowOpened(object? sender, DataGridRowEventArgs e) => DayBook.Write("Row details", $"Opened {((LostItem)e.Item).Tag}");
    private void OnRowClosed(object? sender, DataGridRowEventArgs e) => DayBook.Write("Row details", $"Closed {((LostItem)e.Item).Tag}");
    private void OnSorted(object? sender, EventArgs e) => DayBook.Write("Sorted by", string.Join(", then ", Register.SortDescriptions.Select(sort => $"{sort.Column.Header} {sort.Direction}")));
    private void OnColumns(object? sender, EventArgs e) => DayBook.Write("Columns", $"{Register.Columns.Count(column => column.IsVisible)} showing");
    // What has been given back is no longer ours to describe.
    private void OnEditStarting(object? sender, DataGridCellEditEventArgs e) { if (((LostItem)e.Context.Item).Fate == Fate.Returned) { e.Cancel = true; DayBook.Write("Edit refused", $"{((LostItem)e.Context.Item).Tag} has gone home"); } }
    private void OnEdited(object? sender, DataGridCellEditEventArgs e) => DayBook.Write("Edit", $"{e.Context.OriginalValue} became {e.Context.Value}");
    private void OnEditCanceled(object? sender, DataGridCellEditEventArgs e) => DayBook.Write("Edit", "Left as it was");
    private void OnChosen(object? sender, EventArgs e)
    {
        var count = Register.AreAllMatchingRowsSelected ? Register.ItemCount - Register.ExcludedRowKeys.Count : Register.SelectedRowKeys.Count;
        // The line is always there: if it came and went, the rows would move away from under the pointer.
        ChooseNone.IsEnabled = count > 0; ChosenText.Text = count == 0 ? "Nothing chosen" : count == 1 ? "1 thing chosen" : $"{count} things chosen";
    }
    private void OnChooseAll(object? sender, RoutedEventArgs e) => Register.SelectAllMatchingRows();
    private void OnChooseNone(object? sender, RoutedEventArgs e) => Register.ClearRowSelection();
    private void OnKeep(object? sender, RoutedEventArgs e) { Model.Saved = Register.ExportViewStateJson(); DayBook.Write("View", $"Kept, {Model.Saved.Length} characters"); }
    private void OnRestore(object? sender, RoutedEventArgs e) { if (Model.Saved is { } saved) { Register.ImportViewStateJson(saved); DayBook.Write("View", "Brought back"); } }
    private async void OnExport(object? sender, RoutedEventArgs e) { var text = Register.ExportCsv(); if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard) await clipboard.SetTextAsync(text); DayBook.Write("Export", $"{text.Split('\n').Length} lines"); }
    private async void OnCopyCells(object? sender, RoutedEventArgs e) { var text = Register.CopySelectedCells(); if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard) await clipboard.SetTextAsync(text); DayBook.Write("Cells copied", text.Length > 40 ? text[..40] : text); }
    private void OnClearAll(object? sender, RoutedEventArgs e) { Register.ClearFilters(); Register.ClearSort(); Model.Search = null; }
}
