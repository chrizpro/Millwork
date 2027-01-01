using Avalonia.Controls;
using Avalonia.Interactivity;
using Millwork.Controls;
using Millwork.Validation;
using Mislaid.Data;
using Mislaid.ViewModels;

namespace Mislaid.Views;

public partial class ClaimView : UserControl
{
    private static readonly string[] NotColors = ["see-through", "lost", "loud"];

    public ClaimView()
    {
        InitializeComponent();
        Traits.ItemLabelSelector = item => item.ToString()!;
        Traits.ItemKeySelector = item => item.ToString()!;
        Traits.ItemGroupSelector = item => (item as Trait)?.Group;
        Traits.CanSelectItem = item => item is not Trait { IsAllowed: false };
        Traits.CustomItemFactory = typed => new Trait(char.ToUpper(typed[0]) + typed[1..], "Your words");
        Traits.LoadItemsAsync = (typed, token) => ((ClaimViewModel)DataContext!).FindTraitsAsync(typed, token);
        Colors.CanSelectItem = color => !NotColors.Contains($"{color}".ToLowerInvariant());

        Window.Start.Label = "You last had it"; Window.End.Label = "You noticed";
        foreach (var field in new[] { Window.Start, Window.End }) { field.UseCalendar = true; field.MaxDate = Office.Today; field.Is24Hour = true; field.MinuteIncrement = 5; field.ReferenceValue = Office.Today.AddHours(8); }

        PickUp.MinDate = Office.Today; PickUp.MaxDate = Office.Today.AddDays(45); PickUp.ReferenceValue = Office.Today;
        PickUp.ExcludedDates.Add(Office.Today.AddDays(2));
        PickUp.IsDateUnavailable = day => day.DayOfWeek == DayOfWeek.Sunday;
        PickUp.Shortcuts.Add(new("Tomorrow", () => Office.Today.AddDays(1), true));
        PickUp.Shortcuts.Add(new("In a week", () => Office.Today.AddDays(7), true));
        At.ExcludedTimes.Add(new TimeSpan(12, 30, 0));
        At.IsTimeUnavailable = time => time.Hours == 15;

        Kind.CanSelectItem = item => item is not KindChoice { Name: "Sport" };
        Temper.ValueTextFormatter = value => new[] { "Not at all", "Badly", "Quietly", "Well enough", "Very well", "Suspiciously well" }[(int)value];
        Fondness.ValueTextFormatter = value => value == 0 ? "Then why are we here?" : $"{value:0.##} hearts";
        Photos.ValidateFile = file => !file.Name.Contains("screenshot", StringComparison.OrdinalIgnoreCase);

        Validation.AddRules(Who, new CustomAsyncRule(async (value, token) => { await Task.Delay(180, token); return value is not string name || !name.Contains("nobody", StringComparison.OrdinalIgnoreCase); }, "Nobody has been banned since 1987."));
        Validation.AddRules(Traits, CustomRule.WithContext(_ => Traits.SelectedItems.Count > 0, "Name one thing we could check."));
        Validation.SetName(Traits, "Pockets and marks");
        Claim.PropertyChanged += (_, e) => { if (e.Property == Form.IsDirtyProperty || e.Property == Form.ErrorCountProperty || e.Property == Form.IsValidProperty) Tell(); };
        AddHandler(LostFocusEvent, (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(Tell), RoutingStrategies.Bubble, true);
        AttachedToVisualTree += (_, _) => Tell();
    }

    private void Tell()
    {
        Changed.Text = $"{Claim.DirtyFields.Count}"; Visited.Text = $"{Claim.TouchedFields.Count}"; Wrong.Text = $"{Claim.Problems.Count}";
        Ready.Text = Claim.IsValid ? "Ready to file." : Claim.Problems.FirstOrDefault()?.Message;
    }

    private void OnReveal(object? sender, EventArgs e) => DayBook.Write("Text field", Secret.IsPasswordRevealed ? "Secret showing" : "Secret hidden");
    private void OnKindOpened(object? sender, EventArgs e) => DayBook.Write("Dropdown", Kind.UsesSheet ? "Opened as a sheet" : "Opened as a list");
    private void OnKindClosed(object? sender, EventArgs e) => DayBook.Write("Dropdown closed", $"On {Kind.SelectedItem ?? "nothing"}");
    private void OnKindChosen(object? sender, DropdownSelectionEventArgs e) => DayBook.Write("Dropdown chosen", $"{e.PreviousItem ?? "Nothing"} to {e.Item ?? "nothing"}");
    private void OnNotANumber(object? sender, EventArgs e) => DayBook.Write("Numeric field", "That is not a number in German");
    private void OnWorthChanging(object? sender, NumericValueChangingEventArgs e) { if (e.NewValue > 5000) { e.Cancel = true; DayBook.Write("Numeric field", "Over 5000 needs the station master"); } }
    private void OnWorth(object? sender, EventArgs e) => DayBook.Write("Numeric field", $"Worth {Worth.Value:0.00}");
    private void OnTrait(object? sender, AutocompleteSelectionEventArgs e) => DayBook.Write("Autocomplete", $"{Traits.SelectedItems.Count} chosen");
    private void OnTraitRejected(object? sender, EventArgs e) => DayBook.Write("Autocomplete", "Refused");
    private void OnWindow(object? sender, EventArgs e) => DayBook.Write("Date and time range", $"{Window.Value.Start:d MMM HH:mm} to {Window.Value.End:d MMM HH:mm}");
    private void OnWindowCanceled(object? sender, EventArgs e) => DayBook.Write("Date and time range", "Left as it was");
    private void OnDayValidation(object? sender, SelectionValidationEventArgs e) => DayBook.Write("Date field", $"{e.Reason}");
    private void OnDay(object? sender, EventArgs e) => DayBook.Write("Date chosen", $"{PickUp.SelectedDate:d MMM}");
    private void OnTime(object? sender, PickerValueEventArgs<TimeSpan> e) => DayBook.Write("Time field", $"{e.Value:hh\\:mm}, by {e.Source}");
    private void OnTimeCanceled(object? sender, EventArgs e) => DayBook.Write("Time field", "Left as it was");
    private void OnFondHover(object? sender, EventArgs e) { if (Fondness.HoverValue is { } value) DayBook.Write("Rating hover", $"{value:0.##}"); }
    private void OnFond(object? sender, EventArgs e) => DayBook.Write("Rating", $"{Fondness.Value:0.##}");
    private void OnUnsigned(object? sender, EventArgs e) => DayBook.Write("Slide to confirm", "The ink is gone");

    private async void OnPhotos(object? sender, IReadOnlyList<FileUploadEntry> added)
    {
        foreach (var photo in added)
        {
            photo.Status = FileUploadStatus.Uploading;
            for (var i = 0; i <= 100; i += 20) { photo.Progress = i; await Task.Delay(40); }
            photo.Status = FileUploadStatus.Complete; DayBook.Write("File upload", $"{photo.Name}, {photo.SizeText}");
        }
    }
    private void OnPhotoRefused(object? sender, FileRejectedEventArgs e) => DayBook.Write("File upload", $"{e.Name}: {e.Reason}");
    private void OnPhotoRemoved(object? sender, FileUploadEntry e) => DayBook.Write("File upload", $"{e.Name} taken back");

    private void OnRefused(object? sender, IReadOnlyList<ValidationError> problems) { DayBook.Write("Form", $"{problems.Count} things to put right"); Tell(); }
    private void OnFiled(object? sender, EventArgs e) => DayBook.Write("Form submitted", "Every rule passed");
    private void OnStartOver(object? sender, RoutedEventArgs e) { Claim.Restore(); Tell(); }
    /// <summary>Somebody who was not here when the form was filled in finds something else wrong with it.</summary>
    private void OnAskClerk(object? sender, RoutedEventArgs e)
    {
        var placed = Claim.SetErrors([new("Phone", "The night clerk rang. A bakery answered."), new("Colors", "The night clerk is color-blind.")]);
        DayBook.Write("Form", $"The clerk placed {placed} remarks"); Tell();
    }
}
