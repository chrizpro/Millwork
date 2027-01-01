using Avalonia.Controls;
using Avalonia.Interactivity;
using Millwork.Controls;
using Mislaid.Data;
using Mislaid.ViewModels;

namespace Mislaid.Views;

public partial class CounterView : UserControl
{
    private CounterViewModel? Model => DataContext as CounterViewModel;

    public CounterView()
    {
        InitializeComponent();
        // The button keeps its words at the top of the page and gives up the room once you scroll.
        Page.ScrollChanged += (_, _) => HandIn.IsExtended = Page.Offset.Y < 80;
        AttachedToVisualTree += (_, _) => Model?.Start();
    }

    private void OnTagComplete(object? sender, EventArgs e) => DayBook.Write("Board", "Every flap is filled");
    private void OnTagSubmitted(object? sender, EventArgs e) => DayBook.Write("Board submitted", Board.Text ?? "");
    private void OnRefreshed(object? sender, EventArgs e) => DayBook.Write("Pull to refresh done", "The list is up to date");
    private void OnFoundExpanded(object? sender, RoutedEventArgs e) => DayBook.Write("Card", "Showing its history");
    private void OnFoundCollapsing(object? sender, System.ComponentModel.CancelEventArgs e) => DayBook.Write("Card", "Folding its history away");
    private void OnFeeClosing(object? sender, AlertClosingEventArgs e) => DayBook.Write("Alert", $"Closing: {e.Reason}");
    private void OnFeeClosed(object? sender, EventArgs e) => DayBook.Write("Alert closed", $"{Fee.LastCloseReason}");
    private void OnShelvedClosed(object? sender, EventArgs e) => DayBook.Write("Snackbar closed", $"{ShelvedBar.LastCloseReason}");
    private void OnMoreLoaded(object? sender, EventArgs e) => DayBook.Write("Feed", "Loaded more");
    private void OnReunionChanged(object? sender, IndexSelectionChangedEventArgs e) => DayBook.Write("Carousel", $"Story {e.Index + 1}");
    private void OnStepChosen(object? sender, IndexSelectionChangedEventArgs e) => DayBook.Write("Page indicator", $"Step {e.PreviousIndex + 1} to {e.Index + 1}");
    private void OnRowRevealed(object? sender, EventArgs e) => DayBook.Write("Swipe row", $"{((SwipeActionRow)sender!).RevealSide}");
    private void OnRowLoaded(object? sender, RoutedEventArgs e)
    {
        var row = (SwipeActionRow)sender!;
        row.CanRevealSide = side => side != SwipeRevealSide.Trailing || row.DataContext is not Arrival { Item.IsFragile: true };
    }

    private void OnHandIn(object? sender, RoutedEventArgs e) => HandInSheet.Open();
    private void OnHandInCleared(object? sender, EventArgs e) => DayBook.Write("Text field", "Cleared");
    // Words already typed are not thrown away by a slip of the finger.
    private void OnHandInClosing(object? sender, SheetClosingEventArgs e) => e.Cancel = e.Reason == SheetCloseReason.ScrimPressed && Model?.HandInWhat.Length > 0;
    private void OnHandInClosed(object? sender, SheetClosedEventArgs e) => DayBook.Write("Sheet", $"Closed: {e.Reason}");
}
