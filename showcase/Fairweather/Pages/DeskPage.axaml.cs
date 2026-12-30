using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Primitives;
using Fairweather.Controls;
using Fairweather.Data;
using Fairweather.Sky;
using Button = AvaloniaControls.Kit.Controls.Button;

namespace Fairweather.Pages;

public partial class DeskPage : SkyPage
{
    private static readonly Message[] LatePost =
    [
        new("Dune Rail", "DR", "Leaves on the line", "We ordered an autumn. We did not order all of it at once.", "Just now", true, "leaf"),
        new("Night Garden Trust", "NG", "One star too many", "The visitors have counted. Please collect the extra one, it hums.", "Just now", true, "star"),
        new("Tomasz Adeyemi", "TA", "The breeze has opinions", "It keeps closing the door after I have said goodbye. Is that a setting?", "Just now", true, "wind"),
    ];

    private readonly SelectionSheet _colleagues = new() { Title = "Forward to", Detent = SheetDetent.Content };
    private readonly Sheet _rota = new() { Title = "This week's rota" };
    private Message? _open;
    private int _late;

    public DeskPage()
    {
        InitializeComponent();
        foreach (var message in Records.Mail) Letters.Items.Add(Row(message));
        Letters.SelectionChanged += (_, _) => { if (Letters.SelectedItem is ListItem { Tag: Message message } row) { row.Classes.Remove("unread"); Read(message); Count(); } };
        Letters.SelectedIndex = 0; Count();

        Pile.RefreshRequested += async (_, _) =>
        {
            Coming.IsVisible = true; await Task.Delay(1300); Coming.IsVisible = false;
            Letters.Items.Insert(0, Row(LatePost[_late++ % LatePost.Length])); Count(); Pile.CompleteRefresh();
        };
        FetchPost.Click += (_, _) => Pile.RequestRefresh();
        RingBell.Click += (_, _) => Shell.Current?.Say("Ding. Nobody came, but somebody looked up.", AlertSeverity.Info);
        CallCloud.Click += (_, _) => { Weather.Current.Cloud = Math.Min(1, Weather.Current.Cloud + .3); Shell.Current?.Say("It is on its way over.", AlertSeverity.Info); };
        Notice.ActionInvoked += (_, _) => { Weather.Current.Wind = .9; Shell.Current?.Say("The east wind is keen. Perhaps too keen."); };

        // There is no room for the captions under the steps on a phone.
        var captions = Counter.Items.OfType<StepItem>().ToDictionary(step => step, step => step.Description);
        SizeChanged += (_, e) => { foreach (var (step, caption) in captions) step.Description = e.NewSize.Width < 720 ? null : caption; };

        BuildAnswer();
        BuildCounter();
        BuildCrew();
    }

    private ListItem Row(Message message)
    {
        var row = new ListItem { Classes = { "letter" }, Tag = message };
        if (message.IsUnread) row.Classes.Add("unread");
        var face = new Grid { ColumnDefinitions = new("Auto,*,Auto"), ColumnSpacing = 14 };
        face.Children.Add(new Avatar { Initials = message.Initials, AutoColor = true, ColorSeed = message.From, Diameter = 40 });
        var words = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center, Children = { new TextBlock { Text = message.From, Classes = { "from" }, TextTrimming = TextTrimming.CharacterEllipsis }, new TextBlock { Text = message.Subject, Classes = { "muted", "small" }, TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis } } };
        Grid.SetColumn(words, 1); face.Children.Add(words);
        var time = new TextBlock { Text = message.Time, Classes = { "muted", "small" }, VerticalAlignment = VerticalAlignment.Center }; Grid.SetColumn(time, 2); face.Children.Add(time);

        var keep = new Button { Content = "Keep unread", Variant = ButtonVariant.Text, VerticalAlignment = VerticalAlignment.Stretch };
        var bin = new Button { Content = "To the wind", Variant = ButtonVariant.Danger, VerticalAlignment = VerticalAlignment.Stretch };
        var swipe = new SwipeActionRow { Content = new Border { Classes = { "face" }, Child = face }, LeadingActions = keep, TrailingActions = bin };
        keep.Click += (_, _) => { if (!row.Classes.Contains("unread")) row.Classes.Add("unread"); swipe.CloseActions(); Count(); };
        bin.Click += (_, _) => Discard(row, "Thrown to the wind.");
        row.Content = swipe;
        Avalonia.Automation.AutomationProperties.SetName(row, $"{message.From}: {message.Subject}");
        return row;
    }

    private void Count()
    {
        Waiting.Count = Letters.Items.OfType<ListItem>().Count(item => item.Classes.Contains("unread"));
        AllDone.IsVisible = Letters.Items.Count == 0;
    }

    private void Discard(ListItem row, string words)
    {
        var at = Letters.Items.IndexOf(row); if (at < 0) return;
        Letters.Items.RemoveAt(at); Count();
        if (Letters.Items.Count > 0) Letters.SelectedIndex = Math.Min(at, Letters.Items.Count - 1); else Read(null);
        Shell.Current?.Say(words, AlertSeverity.Success, "Bring it back", () => { ((SwipeActionRow)row.Content!).CloseActions(); Letters.Items.Insert(Math.Min(at, Letters.Items.Count), row); Letters.SelectedItem = row; Count(); });
    }

    private void Read(Message? message)
    {
        _open = message; NoLetter.IsVisible = message is null; Letter.IsVisible = message is not null;
        if (message is null) return;
        (Face.Initials, Face.ColorSeed, From.Text, When.Text, Subject.Text, Body.Text) = (message.Initials, message.From, message.From, message.Time, message.Subject, message.Body);
        Answer.ClearDocument(); Answer.ErrorText = null; Enclosures.Files.Clear();
    }

    private void BuildAnswer()
    {
        View.SelectionChanged += (_, _) => Answer.SetMode((RichTextEditorMode)View.SelectedIndex);
        // Files must at least sound like weather.
        Enclosures.ValidateFile = file => !file.Name.Contains("beige", StringComparison.OrdinalIgnoreCase);
        Enclosures.FileRejected += (_, _) => Shell.Current?.Say("That one was not accepted. Eight megabytes at most, three at a time, nothing beige.", AlertSeverity.Warning);
        Send.Click += async (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(Answer.Text)) { Answer.ErrorText = "Write something first. \"Noted\" is acceptable."; Answer.FocusEditor(); return; }
            Answer.ErrorText = null; Send.IsLoading = true; await Task.Delay(900); Send.IsLoading = false;
            if (Letters.SelectedItem is ListItem row) Discard(row, $"Sent to {_open?.From}. The gull knows the way, mostly.");
        };
        void Drop(string words) { if (Letters.SelectedItem is ListItem row) Discard(row, words); }
        ToArchive.Click += (_, _) => Drop("Archived."); ToWind.Click += (_, _) => Drop("Thrown to the wind.");

        _colleagues.ItemsSource = Staff.Select(s => s.Name).ToList();
        _colleagues.SelectionCommitted += (_, _) => Drop($"Forwarded to {_colleagues.SelectedItem}.");
        Shell.Current?.Adopt(_colleagues);
        Forward.Click += (_, _) => _colleagues.Open();
    }

    private void BuildCounter()
    {
        var model = new HierarchyModel { SelectionMode = HierarchySelectionMode.Leaf };
        foreach (var (area, topics) in new[] { ("Wet", new[] { "Too wet", "Not wet enough", "Wet in one place" }), ("Loud", ["Thunder, uninvited", "Humming"]), ("Lost", ["Umbrellas", "Hats", "A sense of proportion"]) })
        {
            var node = new HierarchyNode(area, area); foreach (var topic in topics) node.Children.Add(new HierarchyNode(topic, topic));
            model.Roots.Add(node); model.ExpandedKeys.Add(area);
        }
        Concern.Model = model;

        Counter.CanMoveTo = index => index == 0 || (Visitor.Text?.Trim().Length > 0 && model.SelectedKeys.Count > 0 && (index == 1 || Code.Text == "1234"));
        void Refresh()
        {
            Counter.RefreshNavigation(); var last = Counter.SelectedIndex == 2;
            StepBack.IsEnabled = Counter.CanGoBack; StepNext.Content = last ? "Next, please" : "Continue"; StepNext.IsEnabled = last || Counter.CanGoNext;
            Verdict.Text = $"{Visitor.Text} came about: {model.SelectedKeys.FirstOrDefault()?.ToString()?.ToLowerInvariant()}. We nodded for a long time and gave them a sticker.";
        }
        Visitor.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) Refresh(); };
        model.SelectionChanged += (_, _) => Refresh();
        Counter.SelectionChanged += (_, _) => Refresh();
        Code.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) { Code.HasError = StepTicket.HasError = Code.IsComplete && Code.Text != "1234"; CodeNote.Text = Code.HasError ? "That umbrella is not one of ours." : null; Refresh(); } };
        StepBack.Click += (_, _) => Counter.Back();
        StepNext.Click += (_, _) =>
        {
            if (Counter.SelectedIndex < 2) { Counter.Next(); return; }
            Visitor.Text = null; Code.ClearCode(false); model.SelectedKeys.Clear(); Counter.Reset(); Refresh();
        };
        Manner.HoverChanged += (_, _) => Took(); Manner.RatingCommitted += (_, _) => Took(); Took(); Refresh();
    }

    private void Took() => MannerNote.Text = (Manner.HoverValue ?? Manner.Value) switch { >= 4.5 => "Left whistling.", >= 3.5 => "Left smiling.", >= 2 => "Left.", _ => "Has not left." };

    private static readonly (string Name, string Initials, string Work, AvatarStatus Status)[] Staff =
    [
        ("Odalys Finch", "OF", "Clouds, large", AvatarStatus.Success), ("Bram Achterberg", "BA", "Clouds, small", AvatarStatus.Success), ("Suki Marlowe", "SM", "Thunder", AvatarStatus.Danger),
        ("Ferdy Osei", "FO", "Dew", AvatarStatus.Warning), ("Noor Vasquez", "NV", "Complaints", AvatarStatus.Success), ("Wren Tallis", "WT", "Sunsets", AvatarStatus.Success), ("Ike Pemberton", "IP", "Biscuits", AvatarStatus.Success),
    ];

    private void BuildCrew()
    {
        foreach (var (name, initials, work, status) in Staff)
        {
            var face = new Avatar { Initials = initials, AutoColor = true, ColorSeed = name, Diameter = 52, Status = status };
            new Tooltip { Content = $"{name}, {work.ToLowerInvariant()}", ShowArrow = true }.AttachTo(face, 200, PlacementMode.Top);
            Crew.Items.Add(face);
        }
        var list = new StackPanel();
        foreach (var (name, initials, work, status) in Staff)
            list.Children.Add(new ListItem { Content = name, SupportingText = work, LeadingContent = new Avatar { Initials = initials, AutoColor = true, ColorSeed = name, Diameter = 36 }, Value = status switch { AvatarStatus.Danger => "Raging", AvatarStatus.Warning => "Asleep", _ => "Here" } });
        _rota.Content = new ScrollViewer { Content = list };
        Shell.Current?.Adopt(_rota);
        Rota.Click += (_, _) => _rota.Open();
    }
}
