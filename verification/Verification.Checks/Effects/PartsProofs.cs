using System.Collections;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Calendar = AvaloniaControls.Kit.Controls.Calendar;
using CheckBox = Avalonia.Controls.CheckBox;
using DataGrid = AvaloniaControls.Kit.Controls.DataGrid;
using DataGridCell = AvaloniaControls.Kit.Controls.DataGridCell;
using DataGridColumn = AvaloniaControls.Kit.Controls.DataGridColumn;
using DataGridColumnHeader = AvaloniaControls.Kit.Controls.DataGridColumnHeader;
using DataGridSelectionMode = AvaloniaControls.Kit.Controls.DataGridSelectionMode;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    /// <summary>
    /// Settings that live on something other than a control: a grid column, a chart axis, a tree node. Each is
    /// proved through the control that uses it, and named <c>Type.Property</c>.
    /// </summary>
    public static readonly Type[] PartTypes =
    [
        typeof(DataGridColumn), typeof(DataGridProgressColumn), typeof(DataGridColumnGroup), typeof(DataGridGroupDescriptor), typeof(DataGridSummaryRow),
        typeof(ChartSeries), typeof(ChartAxis), typeof(MeterItem), typeof(CalendarMarker), typeof(FileUploadEntry), typeof(HierarchyNode), typeof(HierarchyModel),
        typeof(DataCollectionModel),
    ];

    private static IReadOnlyList<Proof>? _parts;
    public static IReadOnlyList<Proof> Parts => _parts ??=
    [
        // ---- grid columns -------------------------------------------------------------------
        Column("Header", c => c.Header = "Person", see: s => s.Text()),
        Column("HeaderTemplate", c => c.HeaderTemplate = Marked(), see: s => s.Text()),
        Column("Binding", c => c.Binding = new Binding("Group"), see: s => s.Text()),
        Column("ValueSelector", c => c.ValueSelector = r => "row " + ((SampleRow)r).Name, see: s => s.Text()),
        Column("CellTemplate", c => c.CellTemplate = Marked(), see: s => s.Text()),
        Column("Comparer", c => c.Comparer = new ByLastLetter(), given: g => g.Sort(g.Columns[0], DataGridSortDirection.Ascending), see: s => s.Control.View),
        Column("Width", c => c.Width = 90),
        Column("Flex", c => c.Flex = 4),
        Column("MinWidth", c => c.MinWidth = 400),
        Column("MaxWidth", c => c.MaxWidth = 90),
        Column("Alignment", c => c.Alignment = HorizontalAlignment.Right),
        Column("Format", c => c.Format = "{0} esq.", see: s => s.Text()),
        Column("IsVisible", c => c.IsVisible = false, see: s => s.Text()),
        Column("IsSortable", c => c.IsSortable = false, when: s => s.Click(Header(s, 0)), see: s => s.Control.SortDirection),
        Column("IsResizable", c => c.IsResizable = false, see: s => s.All<Control>().Count(c => c.Name == "PART_Resize")),
        Column("IsSearchable", c => c.IsSearchable = false, given: g => g.FilterText = "Alpha", see: s => s.Control.View.Count),
        Column("Filter", c => c.Filter = v => v as string == "Beta", see: s => s.Control.View.Count),
        Column("FilterText", c => c.FilterText = "Bet", see: s => s.Control.View.Count),
        Column("FilterCriteria", c => c.FilterCriteria = new ColumnFilter(FilterJoin.And, [new FilterRule(FilterOperator.StartsWith, new FilterValue(FilterValueKind.Text, "G"))]), see: s => s.Control.View.Count),
        Column("FrozenPosition", c => c.FrozenPosition = DataGridFrozenPosition.Right, see: s => s.All<DataGridColumnHeader>().OrderBy(h => s.BoundsOf(h).X).Select(h => h.Column!.Header)),
        Column("IsRowExpander", c => c.IsRowExpander = true, given: g => g.RowDetailsTemplate = Marked()),
        Column("SelectionControl", c => c.SelectionControl = DataGridSelectionControl.CheckBox, given: g => g.SelectionMode = DataGridSelectionMode.Multiple, see: s => s.All<CheckBox>().Count()),
        Column("Aggregate", c => c.Aggregate = DataGridAggregate.Count, given: Summed, see: s => s.Text()),
        Column("AggregateCalculator", c => c.AggregateCalculator = rows => rows.Count * 100, given: g => { Summed(g); g.Columns[0].Aggregate = DataGridAggregate.Custom; }, see: s => s.Text()),
        Column("AggregateFormat", c => c.AggregateFormat = "{0} people", given: g => { Summed(g); g.Columns[0].Aggregate = DataGridAggregate.Count; }, see: s => s.Text()),
        Column("Key", c => c.Key = "person", given: g => g.Tag = new List<string>(), when: s =>
            {
                s.Control.DataSource = (query, _) => { s.Note(string.Join(",", query.Sorts.Select(sort => sort.ColumnKey))); return Task.FromResult(new DataGridPage([new SampleRow("Alpha", 1, "A")], 1)); };
                s.Wait(40); s.Control.Sort(s.Control.Columns[0], DataGridSortDirection.Ascending); s.Wait(40);
            }, see: s => s.Notes),
        Column("IsReadOnly", c => c.IsReadOnly = true, given: People, when: s => s.Note(s.Control.BeginEdit(s.Control.View[0], s.Control.Columns[0])), see: s => s.Notes),
        Column("EditTemplate", c => c.EditTemplate = Marked(), given: People, when: s => { s.Control.BeginEdit(s.Control.View[0], s.Control.Columns[0]); s.Settle(); }, see: s => s.Text().Contains('◆')),
        Column("ValueSetter", c => c.ValueSetter = (p, v) => ((Person)p).Name = "Dr " + v, given: People, when: s => { var person = (Person)s.Control.View[0]; Edit(s, "Grace"); s.Control.CommitEdit(); s.Note(person.Name); }, see: s => s.Notes),
        Column("EditValidator", c => c.EditValidator = (_, _) => "Not allowed", given: People, when: s => { Edit(s, "Grace"); s.Note(s.Control.CommitEdit()); }, see: s => s.Notes),
        Column("PasteParser", c => c.PasteParser = text => text.ToUpperInvariant(), given: People, when: s => { s.Control.SetActiveCell(0, 0); s.Control.PasteCells("grace"); s.Note(((Person)s.Control.View[0]).Name); }, see: s => s.Notes),
        Column("EditValueCopy", c => c.EditValueCopy = v => v + " (copy)", given: People, when: s => { var editor = s.Control.CreateRowEditor(s.Control.View[0]); editor.Session!.BeginEdit(); s.Note(string.Join(",", ((DataGridRowDraft)editor.Session.Draft!).Values.Values)); }, see: s => s.Notes),
        P<ColumnFilterEditor>("DataGridColumn.FilterValueKind", c => c.Column!.FilterValueKind = FilterValueKind.Boolean, c => c.Column = new DataGridColumn { Header = "Paid" }),
        P<ColumnFilterEditor>("DataGridColumn.FilterChoices", c => c.Column!.FilterChoices = [new("Paid in full", new FilterValue(FilterValueKind.Text, "paid"))], c => c.Column = new DataGridColumn { Header = "State" },
            s => { foreach (var box in s.All<ComboBox>().ToArray()) s.Note(string.Join(",", box.Items.OfType<object>().Select(i => i is FilterChoice choice ? choice.Label : ""))); }, s => s.Notes),
        R<DataGrid>("DataGridColumn.ActualWidth", g => g.Columns[0].ActualWidth, s => s.Control.Columns[0].Width = 90),
        R<DataGrid>("DataGridColumn.SortDirection", g => g.Columns[0].SortDirection, s => s.Click(Header(s, 0))),

        Bars("Variant", c => c.Variant = ProgressVariant.Segmented),
        Bars("Minimum", c => c.Minimum = 15),
        Bars("Maximum", c => c.Maximum = 400),
        Bars("ShowValue", c => c.ShowValue = false),
        Bars("ValueFormat", c => c.ValueFormat = "{0:0} of 100", see: s => s.Text()),
        Bars("Diameter", c => c.Diameter = 18, ProgressVariant.Circular),
        Bars("SegmentCount", c => c.SegmentCount = 9, ProgressVariant.Segmented),

        Group("Header", g => g.Header = "Everyone"),
        Group("HeaderTemplate", g => g.HeaderTemplate = Marked()),
        P<DataGrid>("DataGridColumnGroup.Columns", c => c.HeaderGroups[0].Columns.RemoveAt(1), Spanned),
        P<DataGrid>("DataGridColumnGroup.Groups", c => { var inner = new DataGridColumnGroup { Header = "Inner" }; inner.Columns.Add(c.Columns[0]); c.HeaderGroups[0].Groups.Add(inner); }, c => { Spanned(c); c.HeaderGroups[0].Columns.RemoveAt(0); }, see: s => s.Text()),

        Grouping("KeySelector", g => g.KeySelector = r => ((SampleRow)r).Name.Length),
        Grouping("Header", g => g.Header = "Team"),
        Grouping("Comparer", g => g.Comparer = new ByLastLetter(backwards: true), g => g.SortDirection = DataGridSortDirection.Ascending),
        Grouping("SortDirection", g => g.SortDirection = DataGridSortDirection.Descending),

        Summary("Header", r => r.Header = "In total"),
        Summary("Scope", r => r.Scope = DataGridSummaryScope.CurrentPage, g => g.PageSize = 2),
        Summary("ValueSelector", r => r.ValueSelector = (_, rows) => rows.Count + " rows"),

        // ---- charts -------------------------------------------------------------------------
        Series("Values", s => s.Values = [9, 1, 4]),
        Series("Brush", s => s.Brush = Brushes.Magenta),
        Series("IsVisible", s => s.IsVisible = false),
        Series("Label", s => s.Label = "North", see: s => string.Join(",", s.Control.GetAccessibleData().Select(i => i.SeriesId + i.Label)) + AutomationProperties.GetHelpText(s.Control)),
        Series("Id", s => s.Id = "north", see: s => s.Control.GetAccessibleData().Select(i => i.SeriesId)),
        P<AreaChart>("ChartSeries.Fill", c => c.Series![0].Fill = Brushes.Magenta, TwoSeries),
        P<ComposedChart>("ChartSeries.Kind", c => c.Series![0].Kind = ChartSeriesKind.Bar, TwoSeries),
        P<ComposedChart>("ChartSeries.Axis", c => c.Series![1].Axis = new ChartAxis { TickCount = 3, Label = "Litres" }, c => { TwoSeries(c); c.ShowAxisLabels = true; c.PlotPadding = new Thickness(50); }),
        Axis("Label", a => a.Label = "Kilograms"),
        Axis("LabelFormatter", a => a.LabelFormatter = v => $"{v:0}kg"),
        Axis("TickCount", a => a.TickCount = 3),
        Axis("Ticks", a => a.Ticks = [2, 9]),
        Axis("IsLogarithmic", a => a.IsLogarithmic = true),

        // ---- items and entries --------------------------------------------------------------
        P<MeterGroup>("MeterItem.Label", c => c.Items[0].Label = "Taken", see: s => s.Text()),
        P<MeterGroup>("MeterItem.Value", c => c.Items[0].Value = 5),
        P<MeterGroup>("MeterItem.Brush", c => c.Items[0].Brush = Brushes.Magenta),
        P<Calendar>("CalendarMarker.Date", c => c.Markers[0].Date = c.Markers[0].Date.AddDays(3)),
        P<Calendar>("CalendarMarker.Brush", c => c.Markers[0].Brush = Brushes.Magenta),
        P<Calendar>("CalendarMarker.Label", c => c.Markers[0].Label = "Dentist", see: s => string.Join("|", s.All<Border>().Select(AutomationProperties.GetName).Where(n => n?.Contains("Dentist") == true))),
        P<FileUpload>("FileUploadEntry.Status", c => c.Files[0].Status = FileUploadStatus.Complete, OneFile, see: s => s.Text()),
        P<FileUpload>("FileUploadEntry.Progress", c => c.Files[0].Progress = 70, c => { OneFile(c); c.Files[0].Status = FileUploadStatus.Uploading; }),
        P<FileUpload>("FileUploadEntry.Error", c => c.Files[0].Error = "Too slow", c => { OneFile(c); c.Files[0].Status = FileUploadStatus.Failed; }, see: s => s.Text()),
        R<FileUpload>("FileUploadEntry.StatusText", c => c.Files[0].StatusText, s => s.Control.Files[0].Status = FileUploadStatus.Complete, OneFile),
        R<FileUpload>("FileUploadEntry.IsUploading", c => c.Files[0].IsUploading, s => s.Control.Files[0].Status = FileUploadStatus.Uploading, OneFile),
        R<FileUpload>("FileUploadEntry.IsFailed", c => c.Files[0].IsFailed, s => s.Control.Files[0].Status = FileUploadStatus.Failed, OneFile),

        // ---- hierarchies --------------------------------------------------------------------
        Node("Label", n => n.Label = "Renamed", see: s => s.Text()),
        Node("IsSelectable", n => n.IsSelectable = false, when: s => s.Note(s.Control.Model!.Select(s.Control.Model.Roots[0])), see: s => s.Notes),
        P<HierarchicalTree>("HierarchyNode.HasUnloadedChildren", c => Leaf(c).HasUnloadedChildren = true, Unfolded),
        P<HierarchicalTree>("HierarchyNode.Children", c => c.Model!.Roots[0].Children.Add(new HierarchyNode("new", "Added")), Unfolded, see: s => s.Text()),
        P<HierarchicalTree>("HierarchyNode.LoadChildrenAsync", c => Leaf(c).LoadChildrenAsync = (_, _) => Task.FromResult<IReadOnlyList<HierarchyNode>>([new HierarchyNode("late", "Fetched")]),
            c => { Unfolded(c); Leaf(c).HasUnloadedChildren = true; }, s => { _ = s.Control.Model!.SetExpandedAsync(Leaf(s.Control), true); s.Wait(60); }, s => s.Text()),
        R<HierarchicalTree>("HierarchyNode.IsLoading", c => Leaf(c).IsLoading, s => _ = s.Control.Model!.SetExpandedAsync(Leaf(s.Control), true),
            c => { Unfolded(c); Leaf(c).HasUnloadedChildren = true; Leaf(c).LoadChildrenAsync = async (_, t) => { await Task.Delay(3000, t); return []; }; }),
        R<HierarchicalTree>("HierarchyNode.LoadError", c => Leaf(c).LoadError, s => { _ = s.Control.Model!.SetExpandedAsync(Leaf(s.Control), true); s.Wait(60); },
            c => { Unfolded(c); Leaf(c).HasUnloadedChildren = true; Leaf(c).LoadChildrenAsync = (_, _) => throw new InvalidOperationException("Offline"); }),
        R<HierarchicalTree>("HierarchyNode.CanExpand", c => Leaf(c).CanExpand, s => Leaf(s.Control).Children.Add(new HierarchyNode("new", "Added")), Unfolded),
        Model("SelectionMode", m => m.SelectionMode = HierarchySelectionMode.Independent, when: s => { foreach (var node in s.Control.Model!.Roots[0].Children) s.Control.Model.Select(node); }, see: s => s.Control.Model!.SelectedKeys.Count),
        Model("SearchText", m => m.SearchText = "Alp", see: s => s.Text()),
        Model("SearchPredicate", m => m.SearchPredicate = (node, text) => node.Label == "Beta", given: m => m.SearchText = "Alp", see: s => s.Control.Model!.Rows.Count + s.Text()),
        Model("FilterPredicate", m => m.FilterPredicate = node => node.Label == "Beta", see: s => s.Control.Model!.Rows.Count + s.Text()),
        Model("Comparison", m => m.Comparison = (a, b) => string.CompareOrdinal(b.Label, a.Label)),
        Model("IsReadOnly", m => m.IsReadOnly = true, when: s => s.Note(s.Control.Model!.Select(s.Control.Model.Roots[0])), see: s => s.Notes),
        Model("SelectedKeys", m => m.SelectedKeys.Add("a")),
        Model("ExpandedKeys", m => m.ExpandedKeys.Clear(), see: s => s.Text()),
        Model("ExcludedKeys", m => m.ExcludedKeys.Add("a"), given: m => { m.SelectionMode = HierarchySelectionMode.Subtree; m.SelectedKeys.Add("root"); }),
        Model("Roots", m => m.Roots.Add(new HierarchyNode("more", "Second root")), see: s => s.Text()),
        R<HierarchicalTree>("HierarchyModel.Rows", c => c.Model!.Rows.Count, s => s.Control.Model!.ExpandedKeys.Clear(), Unfolded),

        // ---- collection model ---------------------------------------------------------------
        Data("ItemsSource", m => m.ItemsSource = new[] { new SampleRow("Only", 1, "A") }),
        Data("SearchText", m => m.SearchText = "Alp"),
        Data("PageSize", m => m.PageSize = 2),
        Data("PageIndex", m => m.PageIndex = 1, m => m.PageSize = 2),
        Data("Sorts", m => m.Sorts.Add(new DataGridQuerySort("Amount", DataGridSortDirection.Descending))),
        Data("Filters", m => m.Filters.Add(new DataGridQueryFilter("Name", "Bet"))),
        Data("SearchTextSelector", m => m.SearchTextSelector = r => ((SampleRow)r).Group, m => m.SearchText = "Group A", reload: true),
        Data("ValueSelector", m => m.ValueSelector = (r, _) => ((SampleRow)r).Name, m => m.Sorts.Add(new DataGridQuerySort("Amount", DataGridSortDirection.Ascending)), reload: true),
        Data("DataSource", m => m.DataSource = (_, _) => Task.FromResult(new DataGridPage([new SampleRow("Remote", 1, "R")], 1)), reload: true),
        P<DataView>("DataCollectionModel.SelectedKeys", c => c.Model!.SelectedKeys.Add(c.Model.ItemKeySelector(c.Model.Items[0]))),
        P<DataView>("DataCollectionModel.ItemKeySelector", c => c.Model!.ItemKeySelector = r => ((SampleRow)r).Name, when: s => s.Click(s.Labelled(s.Control.Model!.Items[0].ToString()!)), see: s => s.Control.Model!.SelectedKeys),
        R<DataView>("DataCollectionModel.Items", c => c.Model!.Items.Count, s => { s.Control.Model!.SearchText = "Alp"; s.Wait(40); }),
        R<DataView>("DataCollectionModel.TotalCount", c => c.Model!.TotalCount, s => { s.Control.Model!.SearchText = "Alp"; s.Wait(40); }),
        R<DataView>("DataCollectionModel.HasNextPage", c => c.Model!.HasNextPage, s => { s.Control.Model!.PageSize = 2; s.Wait(40); }),
        R<DataView>("DataCollectionModel.HasPreviousPage", c => c.Model!.HasPreviousPage, s => { s.Control.Model!.PageSize = 2; s.Control.Model.PageIndex = 1; s.Wait(40); }),
        R<DataView>("DataCollectionModel.IsExhausted", c => c.Model!.IsExhausted, s => { s.Control.Model!.PageSize = 2; s.Wait(40); }),
        R<DataView>("DataCollectionModel.IsLoading", c => c.Model!.IsLoading, s => { s.Control.Model!.DataSource = async (_, t) => { await Task.Delay(3000, t); return new DataGridPage([], 0); }; _ = s.Control.Model.ReloadAsync(); s.Wait(20); }),
        R<DataView>("DataCollectionModel.LoadError", c => c.Model!.LoadError, s => { s.Control.Model!.DataSource = (_, _) => throw new InvalidOperationException("Offline"); _ = s.Control.Model.ReloadAsync(); s.Wait(40); }),
    ];

    private static Proof Column(string name, Action<DataGridColumn> set, Action<DataGrid>? given = null, Action<Scene<DataGrid>>? when = null, Func<Scene<DataGrid>, object?>? see = null) =>
        P("DataGridColumn." + name, c => set(c.Columns[0]), given, when, see);
    private static Proof Bars(string name, Action<DataGridProgressColumn> set, ProgressVariant variant = ProgressVariant.Linear, Func<Scene<DataGrid>, object?>? see = null) =>
        P<DataGrid>("DataGridProgressColumn." + name, c => set((DataGridProgressColumn)c.Columns[2]),
            c => c.Columns.Add(new DataGridProgressColumn { Header = "Share", Binding = new Binding("Amount"), Variant = variant }), see: see);
    private static Proof Group(string name, Action<DataGridColumnGroup> set) => P<DataGrid>("DataGridColumnGroup." + name, c => set(c.HeaderGroups[0]), Spanned, see: s => s.Text());
    private static Proof Grouping(string name, Action<DataGridGroupDescriptor> set, Action<DataGridGroupDescriptor>? given = null) =>
        P<DataGrid>("DataGridGroupDescriptor." + name, c => set(c.GroupDescriptions[0]), c => { Grouped(c); given?.Invoke(c.GroupDescriptions[0]); }, see: s => s.Text());
    private static Proof Summary(string name, Action<DataGridSummaryRow> set, Action<DataGrid>? given = null) =>
        P<DataGrid>("DataGridSummaryRow." + name, c => set(c.SummaryRows[0]), c => { Summed(c); c.Columns[1].Aggregate = DataGridAggregate.Sum; given?.Invoke(c); }, see: s => s.Text());
    private static Proof Series(string name, Action<ChartSeries> set, Func<Scene<BarChart>, object?>? see = null) => P("ChartSeries." + name, c => set(c.Series![0]), TwoSeries, see: see);
    private static Proof Axis(string name, Action<ChartAxis> set) =>
        P<BarChart>("ChartAxis." + name, c => set(c.ValueAxis!), c => { c.ValueAxis = new ChartAxis(); c.ShowAxisLabels = true; c.Minimum = 1; c.PlotPadding = new Thickness(60); });
    private static Proof Node(string name, Action<HierarchyNode> set, Action<Scene<HierarchicalTree>>? when = null, Func<Scene<HierarchicalTree>, object?>? see = null) =>
        P("HierarchyNode." + name, c => set(c.Model!.Roots[0]), Unfolded, when, see);
    private static Proof Model(string name, Action<HierarchyModel> set, Action<HierarchyModel>? given = null, Action<Scene<HierarchicalTree>>? when = null, Func<Scene<HierarchicalTree>, object?>? see = null) =>
        P("HierarchyModel." + name, c => set(c.Model!), c => { Unfolded(c); given?.Invoke(c.Model!); }, when, see);
    private static Proof Data(string name, Action<DataCollectionModel> set, Action<DataCollectionModel>? given = null, bool reload = false) =>
        P<DataView>("DataCollectionModel." + name, c => set(c.Model!), c => given?.Invoke(c.Model!), s => { if (reload) _ = s.Control.Model!.ReloadAsync(); s.Wait(40); }, s => string.Join(",", s.Control.Model!.Items.Cast<SampleRow>().Select(r => r.Name)));

    private static void Summed(DataGrid grid) => grid.SummaryRows.Add(new DataGridSummaryRow { Header = "Sum" });
    private static void Spanned(DataGrid grid) { var group = new DataGridColumnGroup { Header = "Both" }; foreach (var column in grid.Columns) group.Columns.Add(column); grid.HeaderGroups.Add(group); }
    private static void TwoSeries(CategoryChartBase chart) => chart.Series = [new ChartSeries { Label = "First", Values = [2, 8, 5] }, new ChartSeries { Label = "Second", Values = [4, 3, 7] }];
    private static void OneFile(FileUpload upload) => upload.Files.Add(new FileUploadEntry("report.pdf", 1200));
    private static void Unfolded(HierarchicalTree tree) => tree.Model!.ExpandedKeys.Add("root");
    private static HierarchyNode Leaf(HierarchicalTree tree) => tree.Model!.Roots[0].Children[0];

    private sealed class ByLastLetter(bool backwards = false) : IComparer
    {
        public int Compare(object? x, object? y) => string.CompareOrdinal(Last(x), Last(y)) * (backwards ? -1 : 1);
        private static string Last(object? value) => value?.ToString() is { Length: > 0 } text ? text[^1..] : "";
    }
}
