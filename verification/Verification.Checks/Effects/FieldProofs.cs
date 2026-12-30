using AvaloniaControls.Kit.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;
using TextBox = Avalonia.Controls.TextBox;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    private static IEnumerable<Proof> Fields() =>
    [
        R<TextField>("CharacterCountText", c => c.CharacterCountText, s => s.Control.Text = "12", c => c.MaxLength = 80),
        P<TextField>("IsPasswordRevealed", c => c.IsPasswordRevealed = true, c => c.IsPassword = true),
        P<TextField>("RequiredMarker", c => c.RequiredMarker = "(needed)", c => c.IsRequired = true),
        P<TextField>("ReserveHelperSpace", c => c.ReserveHelperSpace = true, see: s => s.Shows("PART_HelperRow")),
        P<TextField>("ShowRevealButton", c => c.ShowRevealButton = !c.ShowRevealButton, c => c.IsPassword = true),
        P<NumericField>("SubmitOnEnter", c => c.SubmitOnEnter = !c.SubmitOnEnter, c => c.Value = 12, s => { s.Control.Submitted += (_, _) => s.Note("submitted"); s.Focus().Press(Key.Enter); }, s => s.Notes),
        P<TextField>("SubmitOnEnter", c => c.SubmitOnEnter = !c.SubmitOnEnter, when: s => { s.Control.Submitted += (_, _) => s.Note("submitted"); s.Focus().Press(Key.Enter); }, see: s => s.Notes),
        R<TextField>("UnmaskedText", c => c.UnmaskedText, s => s.Control.Text = "55512", c => c.Mask = "(000) 000-0000"),

        P<TextArea>("AutoSize", c => c.AutoSize = true, c => { c.Text = "one"; c.MinRows = 1; }, see: s => s.Part("PART_Field").Bounds.Height),
        P<TextArea>("MinRows", c => c.MinRows = 6, c => { c.Text = "one"; c.AutoSize = true; }, see: s => s.Part("PART_Field").Bounds.Height),
        P<TextArea>("MaxRows", c => c.MaxRows = 3, c => { c.Text = string.Join('\n', Enumerable.Range(1, 9)); c.AutoSize = true; }, see: s => s.Part("PART_Field").Bounds.Height),

        P<NumericField>("AllowMouseWheel", c => c.AllowMouseWheel = !c.AllowMouseWheel, Number, s => { s.Focus(); s.Wheel(s.Part("PART_Field"), 1); }, s => s.Control.Value),
        P<NumericField>("CanChangeValue", c => c.CanChangeValue = v => v < 11, Number, s => { s.Control.Increase(); s.Control.Increase(); }, s => s.Control.Value),
        P<NumericField>("IsSpinEnabled", c => c.IsSpinEnabled = !c.IsSpinEnabled, Number, s => s.Focus().Press(Key.Up), s => s.Control.Value),
        P<NumericField>("IsTextEditable", c => c.IsTextEditable = false, Number, s => { s.Focus(); s.Type("9"); }, s => s.Control.Text),
        P<NumericField>("LargeStep", c => c.LargeStep = 25, Number, s => s.Focus().Press(Key.Up, RawInputModifiers.Shift), s => s.Control.Value),
        P<NumericField>("Minimum", c => c.Minimum = 9, Number, s => { s.Control.Decrease(); s.Control.Decrease(); }, s => s.Control.Value),
        P<NumericField>("Step", c => c.Step = 4, Number, s => s.Control.Increase(), s => s.Control.Value),
        P<NumericField>("UpdateTrigger", c => c.UpdateTrigger = c.UpdateTrigger == NumericUpdateTrigger.PropertyChanged ? NumericUpdateTrigger.LostFocus : NumericUpdateTrigger.PropertyChanged, Number,
            s => { s.Focus(); s.Control.SelectAll(); s.Type("42"); }, s => s.Control.Value),

        P<OtpField>("AutoSubmit", c => c.AutoSubmit = !c.AutoSubmit, c => { c.Text = ""; c.Length = 4; }, s => { s.Control.Submitted += (_, _) => s.Note("submitted"); s.Focus().Type("1234"); }, s => s.Notes),
        P<OtpField>("BlurOnComplete", c => c.BlurOnComplete = true, c => { c.Text = ""; c.Length = 4; }, s => s.Focus().Type("1234"), s => s.Control.IsFocused),
        P<OtpField>("DigitsOnly", c => c.DigitsOnly = !c.DigitsOnly, c => { c.Text = ""; c.Length = 4; }, s => s.Focus().Type("1a2b"), s => s.Control.Text),
        R<OtpField>("Cells", c => c.Cells.Count(x => x.IsFilled), s => s.Control.Text = "12"),
        R<OtpField>("IsComplete", c => c.IsComplete, s => s.Control.Text = "1234", c => { c.Text = ""; c.Length = 4; }),

        P<Dropdown>("CanSelectItem", c => c.CanSelectItem = i => i as string != "Beta", c => { c.Items.Clear(); c.ItemsSource = new[] { "Alpha", "Beta" }; }, when: s => { s.Control.Open(); s.Settle(); s.Click("Beta"); }, see: s => s.Control.SelectedItem),
        P<Dropdown>("IconTemplate", c => c.IconTemplate = Marked(), c => c.Icon = "icon"),
        P<Dropdown>("IsClearable", c => c.IsClearable = true, c => c.SelectedIndex = 1),
        P<Dropdown>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Click(s.Control), see: s => s.All<SelectionSheet>().Any()),
        P<Dropdown>("Presentation", c => c.Presentation = DropdownPresentation.Popup, when: s => { s.Control.Open(); s.Settle(); }, see: s => s.Control.UsesSheet),
        P<Dropdown>("SheetTitle", c => c.SheetTitle = "Pick a thing", c => c.Presentation = DropdownPresentation.Sheet, s => { s.Control.Open(); s.Settle(); }, s => s.Text()),
        R<Dropdown>("UsesSheet", c => c.UsesSheet, s => s.Control.Presentation = DropdownPresentation.Sheet, c => c.Presentation = DropdownPresentation.Popup),

        .. Searches(),

        P<RichTextEditor>("HelperText", c => c.HelperText = "Markdown works here", see: s => s.Text()),
        P<RichTextEditor>("IsReadOnly", c => c.IsReadOnly = true, when: s => { s.Focus(s.Find<TextBox>()); s.Type("x"); }, see: s => s.Control.Text),
        P<RichTextEditor>("MinLines", c => c.MinLines = 9, c => { c.Height = double.NaN; c.Text = ""; }),
        P<RichTextEditor>("Placeholder", c => c.Placeholder = "Say something", c => c.Text = ""),
        P<RichTextEditor>("Text", c => c.Text = "Another *text*", when: s => s.Wait(250)),
        R<RichTextEditor>("Preview", c => c.Preview?.GetHashCode(), s => { s.Control.Text = "Another *text*"; s.Wait(250); }),
        R<RichTextEditor>("WordCount", c => c.WordCount, s => s.Control.Text = "one two"),

        P<ColorField>("CanSelectColor", c => c.CanSelectColor = v => v.R == 0, when: s => { s.Control.Open(); s.Settle(); s.Control.PreviewColor(Colors.Red); s.Control.AcceptColor(); }, see: s => s.Control.Color),
        P<ColorField>("RequireConfirmation", c => c.RequireConfirmation = !c.RequireConfirmation, when: s => { s.Control.Open(); s.Settle(); s.Control.PreviewColor(Colors.Red); }, see: s => s.Control.Color),
        P<ColorField>("IsOpen", c => c.IsOpen = true, see: s => s.All<ColorPicker>().Any()),
        P<ColorField>("Palette", c => c.Palette = [Colors.Magenta, Colors.Lime], when: s => { s.Control.Open(); s.Settle(); }, see: s => s.All<ColorSwatch>().Select(x => x.Color)),
        R<ColorField>("DraftColor", c => c.DraftColor, s => { s.Control.Open(); s.Settle(); s.Control.PreviewColor(Colors.Red); }, c => c.RequireConfirmation = true),
        R<ColorField>("HexText", c => c.HexText, s => s.Control.Color = Colors.Lime),
        R<ColorField>("PreviewBrush", c => c.PreviewBrush, s => s.Control.Color = Colors.Lime),
        R<ColorField>("UsesSheet", c => c.UsesSheet, s => { s.Window.Width = 1100; s.Settle(); }),
        P<PickerField>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Click(s.All<Avalonia.Controls.Button>().FirstOrDefault() ?? (Visual)s.Control), see: s => s.Picture()),
        R<PickerField>("SupportingText", c => c.SupportingText, s => s.Control.HelperText = "Guidance"),

        P<FileUpload>("AllowDrop", c => c.AllowDrop = !c.AllowDrop, see: s => DragDrop.GetAllowDrop(s.Part("PART_Zone")) || DragDrop.GetAllowDrop(s.Control)),
        P<FileUpload>("AllowMultiple", c => c.AllowMultiple = !c.AllowMultiple, when: s => s.Control.AddEntries([Entry("a.txt"), Entry("b.txt")]), see: s => s.Control.Files.Count),
        P<FileUpload>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Control.AddEntries([Entry("a.txt")]), see: s => s.Control.Files.Count),
        P<FileUpload>("ValidateFile", c => c.ValidateFile = f => f.Name != "a.txt", when: s => s.Control.AddEntries([Entry("a.txt")]), see: s => s.Control.Files.Count),
        R<FileUpload>("Files", c => c.Files.Count, s => s.Control.AddEntries([Entry("a.txt")])),
        R<FileUpload>("Hint", c => c.Hint, s => s.Control.Description = "PDF only"),
        R<FileUpload>("RemoveCommand", c => c.Files.Count, s => s.Control.RemoveCommand.Execute(s.Control.Files[0]), c => c.AddEntries([Entry("a.txt")])),
    ];

    private static FileUploadEntry Entry(string name) => new(name, 1200);
    private static void Number(NumericField field) { field.Value = 10; }

    private static IEnumerable<Proof> Searches() =>
    [
        P<Autocomplete>("AllowCustomText", c => c.AllowCustomText = !c.AllowCustomText, when: s => Search(s, "zzz").Press(Key.Enter), see: Picked),
        P<Autocomplete>("CustomItemFactory", c => c.CustomItemFactory = t => t.ToUpperInvariant(), c => c.AllowCustomText = true, s => Search(s, "zzz").Press(Key.Enter), Picked),
        P<Autocomplete>("AutoHighlight", c => c.AutoHighlight = true, Many, s => Search(s, "be").Press(Key.Enter), Picked),
        P<Autocomplete>("CanSelectItem", c => c.CanSelectItem = i => i as string != "Beta", Many, s => Search(s, "be").Click("Beta"), Picked),
        P<Autocomplete>("ClearOnEscape", c => c.ClearOnEscape = true, Many, s => Search(s, "be").Press(Key.Escape), s => s.Control.QueryText),
        P<Autocomplete>("ClearQueryOnSelection", c => c.ClearQueryOnSelection = false, Many, s => Search(s, "be").Click("Beta"), s => s.Control.QueryText),
        P<Autocomplete>("DebounceDelay", c => c.DebounceDelay = TimeSpan.FromSeconds(5), Loads, s => { Search(s, "be"); s.Wait(350); }, s => s.Control.IsLoading),
        P<Autocomplete>("EmptyText", c => c.EmptyText = "Nobody by that name", Many, s => Search(s, "zzz"), s => s.Text()),
        P<Autocomplete>("LoadingText", c => c.LoadingText = "Asking around…", c => { Loads(c); c.DebounceDelay = TimeSpan.FromSeconds(5); }, s => Search(s, "be"), s => s.Text()),
        P<Autocomplete>("HideSelectedItems", c => c.HideSelectedItems = false, c => { Many(c); c.IsMultiple = true; }, s => { s.Control.Select("Beta"); s.Settle(); Search(s, "be"); }, Results),
        R<Autocomplete>("HighlightedItem", c => c.HighlightedItem, s => Search(s, "be").Press(Key.Down), Many),
        R<Autocomplete>("IsLoading", c => c.IsLoading, s => Search(s, "be"), c => { Loads(c); c.DebounceDelay = TimeSpan.FromSeconds(5); }),
        R<Autocomplete>("LoadError", c => c.LoadError, s => { Search(s, "be"); s.Wait(300); }, c => c.LoadItemsAsync = (_, _) => throw new InvalidOperationException("Offline")),
        P<Autocomplete>("IsMultiple", c => c.IsMultiple = !c.IsMultiple, Many, s => { s.Control.Select("Alpha"); s.Control.Select("Beta"); }, s => s.Control.SelectedItems.Count),
        P<Autocomplete>("ItemFilter", c => c.ItemFilter = (i, q) => i.ToString()!.StartsWith('G'), Many, s => Search(s, "ta"), Results),
        P<Autocomplete>("ItemGroupSelector", c => c.ItemGroupSelector = i => i.ToString()!.Length > 4 ? "Long" : "Short", Many, s => Search(s, "a"), s => s.Text()),
        P<Autocomplete>("ItemKeySelector", c => c.ItemKeySelector = i => i.ToString()![0], c => { Many(c); c.IsMultiple = true; }, s => { s.Control.Select("Beta"); s.Control.Select("Bravo"); }, s => s.Control.SelectedItems.Count),
        P<Autocomplete>("ItemLabelSelector", c => c.ItemLabelSelector = i => "the " + i, Many, s => Search(s, ""), s => s.Text()),
        P<Autocomplete>("ItemsSource", c => c.ItemsSource = new[] { "Kiwi", "Plum" }, Many, s => Search(s, ""), Results),
        P<Autocomplete>("KeepOpenOnSelection", c => c.KeepOpenOnSelection = true, c => { Many(c); c.IsMultiple = false; }, s => Search(s, "be").Click("Beta"), s => s.All<Avalonia.Controls.ListBox>().Any()),
        P<Autocomplete>("LoadItemsAsync", c => { c.DebounceDelay = TimeSpan.Zero; c.LoadItemsAsync = (q, _) => Task.FromResult<IReadOnlyList<object>>([q + "1"]); }, Many, s => { Search(s, "be"); s.Wait(50); }, Results),
        P<Autocomplete>("MaximumSelections", c => c.MaximumSelections = 1, c => { Many(c); c.IsMultiple = true; }, s => { s.Control.Select("Alpha"); s.Control.Select("Beta"); }, s => s.Control.SelectedItems.Count),
        P<Autocomplete>("OpenOnFocus", c => c.OpenOnFocus = false, Many, s => s.Focus(s.Find<TextField>()), s => s.All<Avalonia.Controls.ListBox>().Any()),
        P<Autocomplete>("OptionTemplate", c => c.OptionTemplate = Marked(), Many, s => Search(s, ""), s => s.Text()),
        P<Autocomplete>("SelectOnFocus", c => c.SelectOnFocus = true, c => { Many(c); c.QueryText = "be"; }, s => s.Click(s.Find<TextField>(), .2), s => s.Find<TextField>().SelectedText),
        P<Autocomplete>("SelectOnTab", c => c.SelectOnTab = true, c => { Many(c); c.AutoHighlight = true; }, s => Search(s, "be").Press(Key.Tab), Picked),
        P<Autocomplete>("IsReadOnly", c => c.IsReadOnly = true, Many, s => s.Focus(s.Find<TextField>()).Type("b"), s => s.Control.QueryText),
        P<Autocomplete>("SelectedItem", c => c.SelectedItem = "Beta", c => { Many(c); c.IsMultiple = false; }),
        P<Autocomplete>("SelectedItems", c => c.SelectedItems.Add("Beta"), c => { Many(c); c.IsMultiple = true; }),
        P<Autocomplete>("TokenLimit", c => c.TokenLimit = 1, c => { Many(c); c.IsMultiple = true; foreach (var i in new[] { "Alpha", "Beta", "Gamma" }) c.SelectedItems.Add(i); }),
    ];

    private static void Many(Autocomplete field) => field.ItemsSource = new[] { "Alpha", "Beta", "Bravo", "Gamma", "Delta" };
    private static void Loads(Autocomplete field) { field.LoadItemsAsync = (q, _) => Task.FromResult<IReadOnlyList<object>>([q + "1", q + "2"]); field.DebounceDelay = TimeSpan.Zero; }
    private static Scene<Autocomplete> Search(Scene<Autocomplete> scene, string text) { scene.Focus(scene.Find<TextField>()); return text.Length > 0 ? scene.Type(text) : scene; }
    private static object? Picked(Scene<Autocomplete> scene) => $"{scene.Control.SelectedItem}+{string.Join(',', scene.Control.SelectedItems)}";
    private static object? Results(Scene<Autocomplete> scene) => string.Join(',', scene.All<Avalonia.Controls.ListBox>().FirstOrDefault()?.Items.Cast<object>() ?? []);
}
