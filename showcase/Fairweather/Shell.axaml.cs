using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.Input;
using Fairweather.Controls;
using Fairweather.Data;
using Fairweather.Pages;
using Fairweather.Sky;
using Fairweather.Themes;
using Button = AvaloniaControls.Kit.Controls.Button;

namespace Fairweather;

public sealed record Destination(string Key, string Title, string Glyph, Func<Control> Create);

/// <summary>The frame around every page: the sky, the rail or bottom bar, search, notices and toasts.</summary>
public partial class Shell : UserControl
{
    public static Shell? Current { get; private set; }

    public static IReadOnlyList<Destination> Destinations { get; } =
    [
        new("sky", "Sky", "cloud-sun", () => new HomePage()),
        new("mixer", "Mixer", "sliders-horizontal", () => new MixerPage()),
        new("orders", "Orders", "clipboard-list", () => new OrdersPage()),
        new("readings", "Readings", "chart-spline", () => new ReadingsPage()),
        new("schedule", "Schedule", "calendar-days", () => new SchedulePage()),
        new("almanac", "Almanac", "book-open", () => new AlmanacPage()),
        new("desk", "Front desk", "inbox", () => new DeskPage()),
        new("wardrobe", "Wardrobe", "shirt", () => new WardrobePage()),
    ];

    private readonly Dictionary<string, Control> _pages = [];
    private readonly Dictionary<string, Button> _rail = [];
    private readonly Dialog _palette;
    private readonly CommandPalette _commands = new();
    private Destination _here = Destinations[0];
    private bool _syncing;

    public Shell()
    {
        Current = this;
        InitializeComponent();
        BuildNavigation();
        _palette = _commands.CreateDialog("Where to, or what weather?");
        Overlays.Children.Add(_palette);
        _palette.Opened += (_, _) => _commands.FocusQuery();
        _commands.CloseRequested += (_, _) => _palette.Close();

        Search.Click += (_, _) => _palette.Open();
        OpenDrawer.Click += (_, _) => Drawer.Open();
        CloseDrawer.Click += (_, _) => Drawer.Close();
        Drawer.PropertyChanged += (_, e) => { if (e.Property == NavigationDrawer.IsOpenProperty) { Brand.IsVisible = !Drawer.IsOpen || IsCompact; UpdateWord(); } };
        BuildNotices();
        Weather.Current.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Weather.Name)) UpdateWord(); };
        GoTo(App.StartPage ?? "sky");
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.K && e.KeyModifiers is (KeyModifiers.Control or KeyModifiers.Meta)) { _palette.Open(); e.Handled = true; }
    }

    private void BuildNavigation()
    {
        foreach (var place in Destinations)
        {
            var button = new Button
            {
                Classes = { "rail" }, Command = new RelayCommand(() => GoTo(place.Key)),
                Content = new StackPanel { Spacing = 5, Children = { new Glyph { Kind = place.Glyph, Size = 22, HorizontalAlignment = HorizontalAlignment.Center }, new TextBlock { Text = place.Title, FontSize = 11.5, HorizontalAlignment = HorizontalAlignment.Center } } },
            };
            AutomationProperties.SetName(button, place.Title);
            _rail[place.Key] = button; Rail.Children.Add(button);
            Menu.Items.Add(new ListItem { Content = place.Title, LeadingContent = new Glyph { Kind = place.Glyph }, Tag = place.Key });
            _commands.Commands.Add(new CommandEntry(place.Key, place.Title, new RelayCommand(() => GoTo(place.Key)), Group: "Go to"));
        }
        Menu.SelectionChanged += (_, _) => { if (!_syncing && Menu.SelectedItem is ListItem { Tag: string key }) { GoTo(key); Drawer.Close(); } };

        foreach (var key in new[] { "sky", "mixer", "orders", "readings" })
        {
            var place = Destinations.First(d => d.Key == key);
            Bottom.Items.Add(new BottomNavigationItem { Icon = new Glyph { Kind = place.Glyph, Size = 20 }, Label = place.Title, Tag = key });
        }
        Bottom.Items.Add(new BottomNavigationItem { Icon = new Glyph { Kind = "ellipsis", Size = 20 }, Label = "More", Tag = "more" });
        // "More" opens a sheet and is never itself the page you are on.
        Bottom.CanSelectIndex = index => index != 4;
        ((BottomNavigationItem)Bottom.Items[4]!).Tapped += (_, _) => More.Open();
        Bottom.SelectionCommitted += (_, e) => { if (!_syncing && Bottom.Items[e.Index] is BottomNavigationItem { Tag: string key }) GoTo(key); };
        foreach (var place in Destinations.Skip(4))
            MoreItems.Children.Add(new ActionSheetItem { Icon = new Glyph { Kind = place.Glyph }, Content = place.Title, Command = new RelayCommand(() => GoTo(place.Key)) });

        foreach (var recipe in WeatherRecipe.House)
            _commands.Commands.Add(new CommandEntry("weather:" + recipe.Name, recipe.Name, new RelayCommand(() => Release(recipe)), Group: "Release weather", Keywords: recipe.Rain > 0 ? "wet rain" : "dry"));
        _commands.Commands.Add(new CommandEntry("surprise", "Surprise me", new RelayCommand(() => Release(WeatherRecipe.Random())), Group: "Release weather", Keywords: "random"));
        _commands.Commands.Add(new CommandEntry("strike", "Strike lightning once", new RelayCommand(Weather.Current.Strike), Group: "Mischief"));
        _commands.Commands.Add(new CommandEntry("pause", "Hold or release the sky", new RelayCommand(() => Weather.Current.IsPaused = !Weather.Current.IsPaused), Group: "Mischief", Keywords: "pause motion stop"));
        // A command that takes a while, so the palette can show that it is busy.
        _commands.Commands.Add(new CommandEntry("count", "Count the raindrops", Group: "Mischief", Keywords: "slow",
            ExecuteAsync: async (_, token) => { await Task.Delay(1800, token); Say("Four. They keep moving.", AlertSeverity.Info); }));
    }

    private void BuildNotices()
    {
        var list = new StackPanel { Width = 320, Spacing = 4 };
        list.Children.Add(new TextBlock { Text = "Notices", Classes = { "h2" }, Margin = new Thickness(8, 4, 8, 8) });
        foreach (var (glyph, title, text) in new[]
                 {
                     ("wind", "The west wind is running late", "Expected after lunch."), ("umbrella", "Umbrella amnesty ends Friday", "Return them, no questions."),
                     ("bird", "Geese have filed a flight plan", "It is mostly shouting."),
                 })
            list.Children.Add(new ListItem { Content = title, SupportingText = text, LeadingContent = new Glyph { Kind = glyph } });
        var clear = new Button { Content = "Mark all as read", Variant = ButtonVariant.Tonal, IsFullWidth = true, Margin = new Thickness(0, 8, 0, 0) };
        list.Children.Add(clear);
        var popover = new Popover { Content = list, Placement = PlacementMode.BottomEdgeAlignedRight };
        clear.Click += (_, _) => { Unread.Count = 0; popover.Hide(); };
        Bell.Click += (_, _) => popover.OpenFor(Bell);
    }

    /// <summary>Hosts a page's dialog over everything, so its scrim covers the rail too.</summary>
    public T Adopt<T>(T overlay) where T : Control { Overlays.Children.Add(overlay); return overlay; }

    /// <summary>Puts weather in the sky and says so, with a way back.</summary>
    public void Release(WeatherRecipe recipe)
    {
        var before = Weather.Current.Capture(Weather.Current.Name);
        Weather.Current.Apply(recipe);
        Toasts.Show($"{Weather.Current.Name} released.", AlertSeverity.Success, actionText: "Put it back", action: () => Weather.Current.Apply(before));
    }

    public void Say(string text, AlertSeverity severity = AlertSeverity.Success, string? actionText = null, Action? action = null) =>
        Toasts.Show(text, severity, actionText: actionText, action: action);

    public void GoTo(string key)
    {
        _here = Destinations.FirstOrDefault(d => d.Key == key) ?? Destinations[0];
        if (!_pages.TryGetValue(_here.Key, out var page))
        {
            _pages[_here.Key] = page = _here.Create();
            if (page is SkyPage sky) { sky.Title = _here.Title; sky.Scrolled += (_, _) => UpdateWord(); sky.TemplateApplied += (_, _) => WatchScroll(); sky.SizeChanged += (_, _) => UpdateWord(); }
        }
        Host.Content = page;
        _syncing = true;
        foreach (var (name, button) in _rail) button.Classes.Set("current", name == _here.Key);
        Menu.SelectedIndex = Destinations.ToList().IndexOf(_here);
        Bottom.SelectedIndex = Bottom.Items.Cast<BottomNavigationItem>().ToList().FindIndex(item => (string?)item.Tag == _here.Key);
        _syncing = false;
        WatchScroll();
        UpdateWord();
    }

    private void WatchScroll()
    {
        Bar.ScrollSource = (Host.Content as SkyPage)?.Scroller;
        Bar.IsElevated = Bar.ScrollSource?.Offset.Y > 1;
        Bar.Opacity = 1; Bar.IsHitTestVisible = true;
    }

    private bool IsCompact => Bounds.Width < KitAdaptive.CompactMaxWidth;

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        var compact = IsCompact;
        Drawer.Mode = compact ? NavigationDrawerMode.Overlay : NavigationDrawerMode.Rail;
        Bottom.IsVisible = compact; Search.Content = compact ? null : SearchHint;
        Toasts.Margin = new Thickness(0, 0, 0, compact ? 76 : 0);
        UpdateWord();
    }

    /// <summary>Tells the sky which word to draw, where, and how much of the sky can be seen.</summary>
    public void UpdateWord()
    {
        var left = IsCompact ? 0 : Drawer.IsOpen ? Drawer.DrawerWidth : Drawer.RailSize; var width = Bounds.Width - left;
        if (width <= 0) return;
        Sky.Strip = left;
        if (Host.Content is SkyPage page)
        {
            var edge = IsCompact ? 18 : 36; var offset = page.Offset;
            Sky.Word = page.Title; Sky.IsHero = false;
            Sky.WordArea = new Rect(left + edge, page.SkyHeight - (IsCompact ? page.Actions is null ? 104 : 158 : 134) - offset * .6, Math.Max(120, width - edge * 2), IsCompact ? 84 : 112);
            Sky.Horizon = Math.Max(0, page.SkyHeight + 34 - offset);
        }
        else if (Host.Content is HomePage home)
        {
            Sky.Word = Weather.Current.Name; Sky.IsHero = true; Sky.Horizon = double.PositiveInfinity;
            var bottom = home.ConsoleTop > 0 ? home.ConsoleTop : Bounds.Height * .6;
            var side = Math.Max(20, width * .06);
            Sky.WordArea = new Rect(left + side, 78, width - side * 2, Math.Max(60, bottom - 78 - 34));
        }
    }

    public SkyView SkyView => Sky;
}

