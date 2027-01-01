using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Millwork.Controls;
using Mislaid.Data;
using Mislaid.ViewModels;

namespace Mislaid.Views;

public partial class OfficeView : UserControl
{
    private static readonly SheetDetent[] Detents_ = [SheetDetent.Content, SheetDetent.Half, SheetDetent.Large];
    private ToastItem? _last;
    private int _announced;

    public OfficeView()
    {
        InitializeComponent();
        // A page with a signature line is not left before it is signed.
        Book.NavigationGuard = move => move.Operation is not (NavigationOperation.Pop or NavigationOperation.PopToRoot) || move.FromPage is not Chapter { MustSign: true, IsSigned: false };
        DataContextChanged += (_, _) => { if (DataContext is OfficeViewModel model) model.PropertyChanged += OnModel; };
    }

    private OfficeViewModel Model => (OfficeViewModel)DataContext!;
    private ToastHost? Toasts => Shell.Current?.ToastHost;

    // Not in DataContextChanged: Avalonia is still handing the context down then, and the bindings in there would miss it.
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        Popups.DataContext = DataContext;
        if (Shell.Current is not { } shell || Popups.Parent == shell.Upstairs) return;
        ((Panel?)Popups.Parent)?.Children.Remove(Popups); shell.Upstairs.Children.Add(Popups);
    }

    // The tree cannot be changed while it is being taken apart, so the pop-ups go a moment later.
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (this.GetVisualRoot() is null) (Popups.Parent as Panel)?.Children.Remove(Popups); });
    }

    private void OnModel(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is OfficeViewModel model && e.PropertyName == nameof(model.IsRoomy)) Roster.Size = model.IsRoomy ? ControlSize.Large : ControlSize.Medium;
    }

    // The handbook
    private void OnChapter(object? sender, RoutedEventArgs e) { if (sender is Control { DataContext: Chapter chapter }) Book.Push(chapter); }
    private void OnCover(object? sender, RoutedEventArgs e) => Book.PopToRoot();
    private void OnLeaving(object? sender, NavigationStackEventArgs e) => DayBook.Write("Handbook", $"{e.Operation} from {(e.FromPage as Chapter)?.Title}");
    private void OnTurned(object? sender, NavigationStackEventArgs e) => DayBook.Write("Handbook, turned", $"Now at {(e.ToPage as Chapter)?.Title}");

    // The roster
    private void OnShifts(object? sender, EventArgs e) => ShiftText.Text = Model.Shifts.Count == 0 ? "You are not working at all." : $"You work on {string.Join(", ", Model.Shifts.Order().Select(d => d.ToString("d MMM")))}.";

    // Closing time
    private void OnNextStep(object? sender, RoutedEventArgs e) { Lock.HasError = false; Closing.Next(); }
    private void OnSkipFish(object? sender, RoutedEventArgs e) { Goldfish.IsSkipped = true; Closing.Next(); }
    private void OnStuck(object? sender, RoutedEventArgs e) => Lock.HasError = true;
    private void OnAgain(object? sender, RoutedEventArgs e) { Goldfish.IsSkipped = false; Closing.Reset(); }
    private void OnStep(object? sender, SelectionChangedEventArgs e) { if (e.Source == Closing) DayBook.Write("Steps", $"Step {Closing.SelectedIndex + 1}, furthest {Closing.FurthestIndex + 1}"); }

    // The clerks
    private void OnRing(object? sender, RoutedEventArgs e) => DayBook.Write("Clerks", $"Rang {((sender as Control)?.DataContext as Clerk)?.Name}");
    private void OnSendHome(object? sender, RoutedEventArgs e) => DayBook.Write("Clerks", $"Sent {((sender as Control)?.DataContext as Clerk)?.Name} home");

    // Interruptions
    private void OnOpenRules(object? sender, RoutedEventArgs e) { Rules.Size = (DialogSize)Model.DialogSizeAt; Rules.Placement = (DialogPlacement)Model.DialogPlaceAt; Rules.Open(); }
    private void OnAgree(object? sender, RoutedEventArgs e) => Rules.Close(DialogCloseReason.Programmatic);
    private void OnRulesClosing(object? sender, DialogClosingEventArgs e)
    {
        if (e.Reason != DialogCloseReason.Programmatic || Truly.IsChecked == true) return;
        e.Cancel = true; DayBook.Write("House rules", "Not without a tick");
    }
    private void OnRulesClosed(object? sender, DialogClosedEventArgs e) => DayBook.Write("House rules", $"Closed by {e.Reason}");
    private void OnOpenAuction(object? sender, RoutedEventArgs e) => Auction.Open();
    private void OnKeepTuba(object? sender, RoutedEventArgs e) => Auction.Close(DialogCloseReason.Programmatic);
    private void OnSellTuba(object? sender, RoutedEventArgs e)
    {
        Auction.Close(DialogCloseReason.Programmatic); Model.IsAuctioned = true;
        Toasts?.Show("The tuba is up for auction", AlertSeverity.Success, TimeSpan.FromSeconds(8), "Undo", () => { Model.IsAuctioned = false; DayBook.Write("Auction", "The tuba stays"); });
    }
    private void OnOpenSheet(object? sender, RoutedEventArgs e) { Door.Detent = Detents_[Model.DetentAt]; Door.Open(); }
    private void OnLetIn(object? sender, RoutedEventArgs e) => Door.Close(SheetCloseReason.Programmatic);
    private void OnDoorClosing(object? sender, SheetClosingEventArgs e) { if (Chain.IsChecked != true) return; e.Cancel = true; DayBook.Write("Door", "The chain is on"); }
    private void OnDoorClosed(object? sender, SheetClosedEventArgs e) => DayBook.Write("Door", $"Closed by {e.Reason}");
    private void OnPopoverClosing(object? sender, CancelEventArgs e) { if (Stay.IsChecked != true) return; e.Cancel = true; DayBook.Write("Popover", "Stays open"); }

    // Announcements
    private void OnAnnounce(object? sender, RoutedEventArgs e) => _last = Toasts?.Show($"Announcement {++_announced}: whoever left a goldfish at gate {_announced + 3}, it misses you.");
    private void OnThree(object? sender, RoutedEventArgs e) { OnAnnounce(sender, e); OnAnnounce(sender, e); OnAnnounce(sender, e); }
    private void OnCorrect(object? sender, RoutedEventArgs e) { if (_last is not null && Toasts?.Update(_last, "Correction: it was a decoy duck.", AlertSeverity.Warning) != true) DayBook.Write("Correction", "Too late, it has gone"); }
    private void OnQuiet(object? sender, RoutedEventArgs e) => Toasts?.Clear();

    private void OnPoster(object? sender, IndexSelectionChangedEventArgs e) => DayBook.Write("Posters", $"Poster {e.Index + 1}");
    private void OnBell(object? sender, RoutedEventArgs e) => DayBook.Write("Bell", $"Rang for {(sender as SpeedDialAction)?.Content}");
}
