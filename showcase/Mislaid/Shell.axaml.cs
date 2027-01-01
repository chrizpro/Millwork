using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using Millwork;
using Millwork.Adaptive;
using Millwork.Controls;
using Mislaid.Data;
using Mislaid.ViewModels;

namespace Mislaid;

public partial class Shell : UserControl
{
    private Dialog? _finder;
    public ToastHost ToastHost => Toasts;
    /// <summary>Where a page puts what has to cover the whole window.</summary>
    public Panel Upstairs => Overlays;
    public static Shell? Current { get; private set; }

    public Shell()
    {
        InitializeComponent();
        Current = this;
        Toasts.CanShowToast = toast => !Toasts.IsShowing(toast.Content);
        SizeChanged += (_, e) => Fit(e.NewSize.Width);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is not ShellViewModel model) return;
        model.PropertyChanged += (_, change) => { if (change.PropertyName is nameof(model.IsNight) or nameof(model.IsTouch) or nameof(model.IsCalm)) Dress(model); };
        model.FindRequested += OpenFinder;
        Dress(model);
    }

    private void Dress(ShellViewModel model)
    {
        if (Application.Current is { } app) app.RequestedThemeVariant = model.IsNight ? ThemeVariant.Dark : ThemeVariant.Light;
        MillworkAdaptive.SetInputMode(this, model.IsTouch ? InputMode.Touch : null);
        MillworkPreferences.SetReduceMotion(this, model.IsCalm);
    }

    private void Fit(double width)
    {
        var phone = width <= MillworkAdaptive.CompactMaxWidth;
        if (DataContext is ShellViewModel model) model.FindText = phone ? null : "Find  Ctrl K";
    }

    private void OpenFinder()
    {
        if (DataContext is not ShellViewModel model) return;
        if (_finder is null)
        {
            var palette = new CommandPalette { Score = Rank };
            foreach (var page in model.Pages)
                palette.Commands.Add(new CommandEntry(page.Key, page.Title, Group: "Rooms", Keywords: page.Short, ExecuteAsync: (_, _) => { model.Open(page.Key); return Task.CompletedTask; }));
            foreach (var item in Office.Items.Take(60))
                palette.Commands.Add(new CommandEntry(item.Tag, item.What, Group: "Things", Keywords: item.Tag, ExecuteAsync: (_, _) => { model.Show(item); return Task.CompletedTask; }));
            palette.Executed += (_, e) => DayBook.Write("Command palette", $"Went to {e.Entry.Label}");
            _finder = palette.CreateDialog("Find a room or a thing");
            Overlays.Children.Add(_finder);
        }
        _finder.Open();
    }

    /// <summary>A tag number typed exactly goes first; everything else is ranked the usual way.</summary>
    private static double Rank(CommandEntry entry, string typed) =>
        entry.Key is string key && typed.Length > 2 && key.StartsWith(typed.Trim(), StringComparison.OrdinalIgnoreCase) ? 1000 : CommandPalette.DefaultScore(entry, typed);

    private void OnPageChosen(object? sender, IndexSelectionChangedEventArgs e) => DayBook.Write("Tabs", $"Page {e.PreviousIndex + 1} to page {e.Index + 1}");
    private void OnMoreChosen(object? sender, ActionSheetInvokedEventArgs e) => DayBook.Write("Action sheet", $"{e.Item.Content}");
    private void OnDrawerClosing(object? sender, System.ComponentModel.CancelEventArgs e) => DayBook.Write("Navigation drawer", "About to close");
    private void OnDrawerClosed(object? sender, EventArgs e) => DayBook.Write("Navigation drawer", "Closed");
    private void OnToastQueued(object? sender, ToastEventArgs e) => DayBook.Write("Toast queue", $"{Toasts.PendingCount} waiting");
    private void OnToastPresented(object? sender, ToastEventArgs e) => DayBook.Write("Toast", $"Showing “{e.Toast.Content}”");
    private void OnToastDismissed(object? sender, ToastDismissedEventArgs e) => DayBook.Write("Toast gone", $"“{e.Toast.Content}”: {e.Reason}");
}

internal static class ToastExtensions
{
    public static bool IsShowing(this ToastHost host, object? message) => host.Items.OfType<ToastItem>().Any(toast => Equals(toast.Content, message));
}
