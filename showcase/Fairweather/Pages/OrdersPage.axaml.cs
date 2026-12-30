using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.Input;
using Fairweather.Controls;
using Fairweather.Data;
using Button = AvaloniaControls.Kit.Controls.Button;

namespace Fairweather.Pages;

public partial class OrdersPage : SkyPage
{
    private readonly ObservableCollection<WeatherOrder> _orders = new(Records.Orders());
    private readonly DataGridColumn _price;
    private readonly NewOrderDialog _new;
    private readonly AlertDialog _confirm;

    public OrdersPage()
    {
        InitializeComponent();
        Tools.SizeChanged += (_, e) => Find.Width = e.NewSize.Width < 520 ? e.NewSize.Width - 12 : 280;

        static WeatherOrder Of(object row) => (WeatherOrder)row;
        static IDataTemplate Cell(Func<WeatherOrder, Control> build) => new FuncDataTemplate<WeatherOrder>((order, _) => order is null ? null : build(order));
        static TextBlock Text(string text) => new() { Text = text, Classes = { "cell" } };

        var pick = new DataGridColumn { Key = "pick", Width = 52, MinWidth = 40, IsResizable = false, IsSortable = false, SelectionControl = DataGridSelectionControl.CheckBox, FrozenPosition = DataGridFrozenPosition.Left };
        var open = new DataGridColumn { Key = "open", Width = 44, MinWidth = 40, IsResizable = false, IsSortable = false, IsRowExpander = true, FrozenPosition = DataGridFrozenPosition.Left };
        var number = new DataGridColumn { Key = "number", Header = "Order", Width = 84, ValueSelector = row => Of(row).Number, FrozenPosition = DataGridFrozenPosition.Left };
        var weather = new DataGridColumn
        {
            Key = "weather", Header = "Weather", Flex = 1.3, MinWidth = 170, ValueSelector = row => Of(row).Weather,
            CellTemplate = Cell(o => new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center, Children = { new Glyph { Kind = o.Glyph, Size = 20, Foreground = Themes.Wardrobe.Current.Brush("KitBrushPrimaryText") }, Text(o.Weather) } }),
        };
        var client = new DataGridColumn
        {
            Key = "client", Header = "Client", Flex = 1.8, MinWidth = 220, ValueSelector = row => Of(row).Client.Name,
            CellTemplate = Cell(o => new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center, Children = { new Avatar { Initials = o.Client.Initials, AutoColor = true, ColorSeed = o.Client.Name, Diameter = 28 }, Text(o.Client.Name) } }),
        };
        var place = new DataGridColumn
        {
            Key = "place", Header = "Falls on", Flex = 1.2, MinWidth = 150, IsReadOnly = false, ValueSelector = row => Of(row).Place, ValueSetter = (row, value) => Of(row).Place = (string)value!,
            EditValidator = (_, value) => string.IsNullOrWhiteSpace(value as string) ? "Weather has to land somewhere." : null,
        };
        var due = new DataGridColumn { Key = "due", Header = "Due", Width = 132, ValueSelector = row => Of(row).Due, Format = "d MMM, HH:mm", FilterValueKind = FilterValueKind.Timestamp };
        _price = new DataGridColumn
        {
            Key = "price", Header = "Price", Width = 112, Alignment = HorizontalAlignment.Right, Format = "N0", AggregateFormat = "N0", Aggregate = DataGridAggregate.Sum, FilterValueKind = FilterValueKind.Number, IsReadOnly = false,
            ValueSelector = row => Of(row).Price, ValueSetter = (row, value) => Of(row).Price = System.Convert.ToDecimal(value),
            EditValidator = (_, value) => value is null || System.Convert.ToDecimal(value) < 20 ? "Even a breeze costs 20." : null,
        };
        var drama = new DataGridColumn
        {
            Key = "drama", Header = "Drama", Width = 132, ValueSelector = row => Of(row).Drama, Aggregate = DataGridAggregate.Average, AggregateFormat = "0.0",
            CellTemplate = Cell(o => { var rating = new Rating { Value = o.Drama, AllowHalf = true, Size = ControlSize.Small, VerticalAlignment = VerticalAlignment.Center, SymbolGeometry = Glyph.Find("zap") ?? Avalonia.Media.Geometry.Parse("") }; rating.RatingCommitted += (_, _) => o.Drama = rating.Value; return rating; }),
        };
        var pressure = new DataGridColumn
        {
            Key = "pressure", Header = "Pressure", Width = 118, IsSortable = false, IsSearchable = false, ValueSelector = row => Of(row).Pressure[^1],
            CellTemplate = Cell(o => new Sparkline { Values = o.Pressure, Kind = SparklineKind.Area, ShowLastPoint = true, Height = 26, Margin = new Thickness(0, 0, 12, 0) }),
        };
        var progress = new DataGridProgressColumn { Key = "progress", Header = "Progress", Width = 128, MinWidth = 90, ValueSelector = row => Of(row).Progress, ShowValue = true, ValueFormat = "{0:0}%", Aggregate = DataGridAggregate.Average, AggregateFormat = "0'%'" };
        var status = new DataGridColumn
        {
            Key = "status", Header = "Status", Width = 124, FrozenPosition = DataGridFrozenPosition.Right, ValueSelector = row => Of(row).StatusText,
            CellTemplate = Cell(o =>
            {
                var badge = new Badge { Appearance = Appearance.Subtle, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left };
                void Show() { badge.Content = o.StatusText; badge.Variant = VariantOf(o.Status); }
                badge.AttachedToVisualTree += (_, _) => { o.PropertyChanged += Changed; Show(); };
                badge.DetachedFromVisualTree += (_, _) => o.PropertyChanged -= Changed;
                void Changed(object? sender, System.ComponentModel.PropertyChangedEventArgs e) { if (e.PropertyName == nameof(WeatherOrder.StatusText)) Show(); }
                return badge;
            }),
        };
        Grid.Columns.AddRange([pick, open, number, weather, client, place, due, _price, drama, pressure, progress, status]);
        Grid.HeaderGroups.Add(new DataGridColumnGroup { Header = "What and who", Columns = { weather, client } });
        Grid.HeaderGroups.Add(new DataGridColumnGroup { Header = "Delivery", Columns = { place, due } });
        Grid.HeaderGroups.Add(new DataGridColumnGroup { Header = "How it is going", Columns = { drama, pressure, progress } });
        Grid.RowKeySelector = row => Of(row).Number;
        Grid.CanSelectRow = row => Of(row).Status != OrderStatus.Called_off;
        Grid.SummaryRows.Add(new DataGridSummaryRow { Header = "All" });
        Grid.SummaryRows.Add(new DataGridSummaryRow { Header = "Picked", Scope = DataGridSummaryScope.SelectedRows });
        Grid.ItemsSource = _orders;
        Grid.Sort(due, DataGridSortDirection.Ascending, append: false);
        Grid.ExpandedItems.Add(Grid.View[1]);
        Grid.SelectionChanged += (_, _) => ShowPicked();
        Grid.CellEditCommitted += (_, e) => Shell.Current?.Say($"Order {((WeatherOrder)e.Context.Item).Number} changed.", actionText: "Undo", action: () =>
        {
            e.Context.Column.ValueSetter?.Invoke(e.Context.Item, e.Context.OriginalValue); Grid.Refresh();
        });

        Find.TextChanged += (_, _) => Grid.FilterText = Find.Text;
        GroupBy.SelectionChanged += (_, _) =>
        {
            Grid.GroupDescriptions.Clear();
            if (GroupBy.SelectedIndex == 1) Grid.GroupDescriptions.Add(new DataGridGroupDescriptor { Header = "Status", KeySelector = row => Of(row).StatusText });
            if (GroupBy.SelectedIndex == 2) Grid.GroupDescriptions.Add(new DataGridGroupDescriptor { Header = "Weather", KeySelector = row => Of(row).Weather });
            Grid.ShowGroupFooters = GroupBy.SelectedIndex > 0;
        };
        var columns = new Button { Content = "Columns", Icon = new Glyph { Kind = "columns-3", Size = 16 } };
        var filter = new Button { Content = "Price", Icon = new Glyph { Kind = "funnel", Size = 16 } };
        var export = new Button { Content = "Copy as CSV", Icon = new Glyph { Kind = "copy", Size = 16 } };
        columns.Click += (_, _) => new Popover { Content = new Border { Padding = new Thickness(6), Child = Grid.CreateColumnChooser() }, Placement = PlacementMode.BottomEdgeAlignedLeft }.OpenFor(columns);
        filter.Click += (_, _) =>
        {
            var editor = Grid.CreateFilterEditor(_price); var popover = new Popover { Content = new Border { Padding = new Thickness(6), MinWidth = 300, Child = editor }, Placement = PlacementMode.BottomEdgeAlignedLeft };
            editor.Applied += (_, _) => popover.Hide(); editor.Cleared += (_, _) => popover.Hide(); popover.OpenFor(filter);
        };
        export.Click += async (_, _) =>
        {
            if (TopLevel.GetTopLevel(this)?.Clipboard is not { } clipboard) return;
            await clipboard.SetTextAsync(Grid.ExportCsv(true, true, false)); Shell.Current?.Say($"{Grid.ItemCount} orders copied.");
        };
        foreach (var tool in new[] { columns, filter, export }) GridTools.Items.Add(tool);

        Deliver.Click += (_, _) => { foreach (var order in Chosen) { order.Status = OrderStatus.Delivered; order.Progress = 100; } Finish("delivered"); };
        _confirm = new AlertDialog { Title = "Call off this weather?", Size = DialogSize.Small };
        var no = new Button { Content = "Keep it", Variant = ButtonVariant.Text }; var yes = new Button { Content = "Call it off", Variant = ButtonVariant.Danger };
        no.Click += (_, _) => _confirm.Close(); yes.Click += (_, _) => { foreach (var order in Chosen) { order.Status = OrderStatus.Called_off; order.Progress = 0; } _confirm.Close(); Finish("called off"); };
        _confirm.Footer = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { no, yes } };
        _confirm.InitialFocusControl = no;
        CallOff.Click += (_, _) => { _confirm.Content = new TextBlock { Text = $"{Chosen.Count} {(Chosen.Count == 1 ? "sky goes" : "skies go")} back to whatever it was doing. Clients are told by pigeon.", TextWrapping = Avalonia.Media.TextWrapping.Wrap }; _confirm.Open(); };

        _new = new NewOrderDialog(order => { _orders.Insert(0, order); Shell.Current?.Say($"Order {order.Number} is in the pot.", actionText: "Look up", action: () => { Shell.Current.GoTo("sky"); Sky.Weather.Current.Apply(order.Recipe); }); CountMix(); });
        Shell.Current?.Adopt(_confirm); Shell.Current?.Adopt(_new);
        New.Click += (_, _) => _new.Open();
        CountMix();
        // On a phone the grid keeps what matters and lets go of its fixed columns.
        SizeChanged += (_, e) =>
        {
            var narrow = e.NewSize.Width < 720;
            pick.IsVisible = number.IsVisible = drama.IsVisible = pressure.IsVisible = progress.IsVisible = !narrow;
            status.FrozenPosition = narrow ? DataGridFrozenPosition.None : DataGridFrozenPosition.Right;
        };
    }

    private List<WeatherOrder> Chosen => Grid.SelectedItems.OfType<WeatherOrder>().ToList();

    private static BadgeVariant VariantOf(OrderStatus status) => status switch
    {
        OrderStatus.Delivered => BadgeVariant.Success, OrderStatus.Aloft => BadgeVariant.Primary, OrderStatus.Overdue => BadgeVariant.Danger, OrderStatus.Brewing => BadgeVariant.Warning, _ => BadgeVariant.Neutral,
    };

    private void ShowPicked()
    {
        var chosen = Chosen; Picked.IsOpen = chosen.Count > 0;
        Picked.Content = chosen.Count == 1 ? $"Order {chosen[0].Number} picked, worth {chosen[0].Price:N0}." : $"{chosen.Count} orders picked, worth {chosen.Sum(o => o.Price):N0}.";
    }

    private void Finish(string what)
    {
        var count = Chosen.Count; Grid.ClearRowSelection(); Grid.Refresh(); CountMix();
        Shell.Current?.Say($"{count} {(count == 1 ? "order" : "orders")} {what}.");
    }

    private void CountMix()
    {
        var wardrobe = Themes.Wardrobe.Current; Mix.Items.Clear();
        foreach (var (status, brush) in new[] { (OrderStatus.Delivered, "SkyTeal"), (OrderStatus.Aloft, "KitBrushPrimary"), (OrderStatus.Brewing, "SkyAmber"), (OrderStatus.Overdue, "SkyRose"), (OrderStatus.Called_off, "KitBrushOutlineStrong") })
            Mix.Items.Add(new MeterItem(status.ToString().Replace('_', ' '), _orders.Count(o => o.Status == status), wardrobe.Brush(brush)));
        Mix.Maximum = _orders.Count;
    }
}
