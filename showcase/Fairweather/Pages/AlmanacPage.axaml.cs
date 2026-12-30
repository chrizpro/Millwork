using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.Input;
using Fairweather.Controls;
using Fairweather.Data;
using Fairweather.Sky;
using Fairweather.Themes;
using Button = AvaloniaControls.Kit.Controls.Button;
using MenuItem = AvaloniaControls.Kit.Controls.MenuItem;

namespace Fairweather.Pages;

public partial class AlmanacPage : SkyPage
{
    private readonly DataCollectionModel _model = new() { PageSize = 12, SearchTextSelector = c => $"{((CloudKind)c).Name} {((CloudKind)c).Latin} {((CloudKind)c).Family}", ItemKeySelector = c => ((CloudKind)c).Name };
    private readonly HierarchyModel _families = new() { SelectionMode = HierarchySelectionMode.Single };
    private string? _family;
    private double _cardWidth = 236;

    public AlmanacPage()
    {
        InitializeComponent();

        foreach (var kind in new[] { 4, 9, 0 }.Select(i => Records.Clouds[i])) Picks.Items.Add(Poster(kind));

        var all = new HierarchyNode("all", "All clouds");
        foreach (var family in Records.Clouds.GroupBy(c => c.Family))
        {
            var node = new HierarchyNode(family.Key, family.Key);
            foreach (var cloud in family) node.Children.Add(new HierarchyNode(cloud.Name, cloud.Name, cloud));
            all.Children.Add(node);
        }
        _families.Roots.Add(all); _families.ExpandedKeys.Add("all"); _families.ExpandedKeys.Add("Puffs"); _families.Refresh();
        Families.Model = _families;
        _families.SelectionChanged += (_, _) =>
        {
            if (_families.SelectedKeys.FirstOrDefault() is not string key) return;
            if (_families.Find(key)?.Data is CloudKind cloud) { Open(cloud); return; }
            _family = key == "all" ? null : key; Filter(); Pages.PopToRoot(); Walk();
        };

        Filter();
        Pages.Root = Shelf();
        Pages.Navigated += (_, _) => Walk();
        Trail.ItemInvoked += (_, e) => { if (e.Index == 0) { _family = null; Filter(); Pages.PopToRoot(); } else if (e.Index == 1) Pages.PopToRoot(); Walk(); };
        Walk();
        BuildLineage();
        Pages.SizeChanged += (_, e) => FitCards(e.NewSize.Width - Pages.Padding.Left - Pages.Padding.Right);
        SizeChanged += (_, e) => { var narrow = e.NewSize.Width < 720; Split.FirstMinSize = narrow ? 0 : 180; Split.IsFirstCollapsed = narrow; Pages.Margin = new Thickness(narrow ? 0 : 16, 0, 0, 0); };
    }

    /// <summary>As many cards side by side as fit, and no gap left over at the end of the line.</summary>
    private void FitCards(double width)
    {
        _cardWidth = Math.Floor((width - 6) / Math.Max(1, Math.Floor((width - 6) / 216))) - 16;
        foreach (var card in Pages.GetVisualDescendants().OfType<Card>().Where(c => c.Tag is CloudKind)) card.Width = _cardWidth;
    }

    private void Filter() => _model.ItemsSource = Records.Clouds.Where(c => _family is null || c.Family == _family).ToList();

    private void Walk()
    {
        Trail.Items.Clear(); Trail.Items.Add("Clouds");
        if (_family is not null) Trail.Items.Add(_family);
        if (Pages.CurrentPage is Control { Tag: CloudKind cloud }) { if (_family is null) Trail.Items.Add(cloud.Family); Trail.Items.Add(cloud.Name); }
    }

    private void Open(CloudKind cloud) { if (Pages.CurrentPage is Control { Tag: CloudKind }) Pages.Replace(Detail(cloud)); else Pages.Push(Detail(cloud)); }

    private Control Shelf() => new DataView
    {
        Model = _model, Layout = DataViewLayout.Tiles, IsReadOnly = true,
        ItemTemplate = new FuncDataTemplate<CloudKind>((cloud, _) =>
        {
            if (cloud is null) return null;
            var card = new Card
            {
                Width = _cardWidth, Margin = new Thickness(0, 0, 16, 16), Variant = CardVariant.Filled, IsClickable = true, Padding = default, MediaSize = 136, Tag = cloud,
                Media = new SkyStill { Recipe = cloud.Recipe, Seed = cloud.Seed, Height = 136 }, Title = cloud.Name, Subtitle = cloud.Altitude, Command = new RelayCommand(() => Open(cloud)),
            };
            card.AttachedToVisualTree += (_, _) => card.Width = _cardWidth;
            card.ContextMenu = new AvaloniaControls.Kit.Controls.ContextMenu
            {
                Items =
                {
                    new MenuItem { Header = "Put it in the sky", Icon = new Glyph { Kind = "cloud-sun" }, Command = new RelayCommand(() => Shell.Current?.Release(cloud.Recipe)) },
                    new MenuItem { Header = "Copy the Latin", Icon = new Glyph { Kind = "copy" }, Command = new AsyncRelayCommand(async () => { if (TopLevel.GetTopLevel(this)?.Clipboard is { } c) await c.SetTextAsync(cloud.Latin); Shell.Current?.Say($"{cloud.Latin}, copied."); }) },
                    new Separator(),
                    new MenuItem { Header = "Strike from the record", IsDestructive = true, Icon = new Glyph { Kind = "trash-2" }, Command = new RelayCommand(() => Shell.Current?.Say($"{cloud.Name} has a lawyer.", AlertSeverity.Warning)) },
                },
            };
            return card;
        }),
    };

    private Control Detail(CloudKind cloud)
    {
        var back = new Button { Content = "All clouds", Variant = ButtonVariant.Text, Icon = new Glyph { Kind = "arrow-left", Size = 16 }, HorizontalAlignment = HorizontalAlignment.Left, Command = Pages.BackCommand };
        var release = new Button { Content = "Put it in the sky", Icon = new Glyph { Kind = "cloud-sun", Size = 17 }, Command = new RelayCommand(() => Shell.Current?.Release(cloud.Recipe)) };
        var similar = new TagsInput { Placeholder = "Add a mood", AllowCustomText = true, MaximumSelections = 6, ItemsSource = new[] { "Slow", "Sulky", "Edible-looking", "Good for naps", "Dramatic", "Reliable", "Judgmental" } };
        similar.SelectedItems.Add("Slow"); similar.SelectedItems.Add("Good for naps");
        var notes = new Accordion { Variant = AccordionVariant.Plain, AllowMultiple = true, ExpandedIndex = 0 };
        notes.Items.Add(new AccordionItem { Header = "Where to stand", Subtitle = "And what to bring", Content = Words("Face away from the wind with a warm drink. If it leaves without you, that is normal and not a comment on you.") });
        notes.Items.Add(new AccordionItem { Header = "Care", Content = Words("Keep above 200 meters. Do not iron. Fold only along the front.") });
        notes.Items.Add(new AccordionItem { Header = "Known incidents", Content = Words("One picnic. It was mostly sandwiches.") });
        return new ScrollViewer
        {
            Tag = cloud,
            Content = new StackPanel
            {
                Spacing = 18, Margin = new Thickness(0, 0, 14, 20),
                Children =
                {
                    back, new SkyStill { Recipe = cloud.Recipe, Seed = cloud.Seed, Height = 260, CornerRadius = new CornerRadius(24) },
                    new Row { Weights = "3,1", Gap = 16, StackBelow = 460, Children = { new StackPanel { Spacing = 4, Children = { new TextBlock { Text = cloud.Name, Classes = { "h2" }, FontSize = 34 }, new TextBlock { Text = cloud.Latin, FontStyle = FontStyle.Italic, Classes = { "muted" } } } }, new Rating { Value = cloud.Rating, AllowHalf = true, SymbolGeometry = Glyph.Find("cloud")!, IsReadOnly = true, VerticalAlignment = VerticalAlignment.Center } } },
                    Words(cloud.Note), similar, release, notes,
                },
            },
        };
    }

    private static TextBlock Words(string text) => new() { Text = text, TextWrapping = TextWrapping.Wrap, MaxWidth = 560, HorizontalAlignment = HorizontalAlignment.Left, LineHeight = 23 };

    private static Control Poster(CloudKind kind) => new Panel
    {
        Children =
        {
            new SkyStill { Recipe = kind.Recipe, Seed = kind.Seed + 3, CornerRadius = new CornerRadius(28) },
            new Border
            {
                VerticalAlignment = VerticalAlignment.Bottom, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(56, 0, 56, 36), Padding = new Thickness(22, 16), MaxWidth = 460, Classes = { "console" },
                Child = new StackPanel { Spacing = 6, Children = { new TextBlock { Text = kind.Name, Classes = { "h2" }, FontSize = 30 }, new TextBlock { Text = kind.Note, Classes = { "muted" } } } },
            },
        },
    };

    private sealed record Kin(string Epithet, int Meters, double Mood);

    private void BuildLineage()
    {
        static HierarchyNode Node(string name, string epithet, int meters, double mood, params HierarchyNode[] children) { var node = new HierarchyNode(name, name, new Kin(epithet, meters, mood)); foreach (var c in children) node.Children.Add(c); return node; }
        var model = new HierarchyModel { SelectionMode = HierarchySelectionMode.Subtree };
        model.Roots.Add(Node("Great-aunt Nimbus", "Never without a reason", 2100, 20,
            Node("Old Grudge", "Has it in writing", 900, 8, Node("Coal Scuttle", "Follows in the family trade", 1100, 15), Node("The Understudy", "Would rather act", 1000, 62)),
            Node("Violet Hour", "The artistic one", 3100, 88)));
        model.Roots.Add(Node("Captain Cirrus", "Has seen the curve of the earth", 8200, 74, Node("Lace Curtain", "Easily embarrassed", 8000, 55), Node("Second Wind", "Late to the wedding", 7200, 91), Node("Peppermint Front", "By the second marriage", 6700, 80)));
        foreach (var key in new[] { "Great-aunt Nimbus", "Old Grudge", "Captain Cirrus" }) model.ExpandedKeys.Add(key);
        model.Refresh();
        static Kin Of(object row) => (Kin)((HierarchyNode)row).Data!;
        Lineage.Columns.Add(new DataGridColumn { Header = "Known for", Flex = 2, MinWidth = 180, ValueSelector = row => Of(row).Epithet });
        Lineage.Columns.Add(new DataGridColumn { Header = "Lives at", Width = 120, Alignment = HorizontalAlignment.Right, ValueSelector = row => Of(row).Meters, Format = "{0:N0} m" });
        Lineage.Columns.Add(new DataGridProgressColumn { Header = "Temper", Width = 190, ValueSelector = row => Of(row).Mood, ShowValue = true });
        Lineage.Model = model;
    }
}
