using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using DataGrid = AvaloniaControls.Kit.Controls.DataGrid;
using DataGridCell = AvaloniaControls.Kit.Controls.DataGridCell;
using DataGridColumn = AvaloniaControls.Kit.Controls.DataGridColumn;
using DataGridColumnHeader = AvaloniaControls.Kit.Controls.DataGridColumnHeader;
using DataGridSelectionMode = AvaloniaControls.Kit.Controls.DataGridSelectionMode;
using TextBox = Avalonia.Controls.TextBox;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    /// <summary>An editable row, since the shared sample rows cannot change.</summary>
    private sealed class Person(string name, double amount) { public string Name { get; set; } = name; public double Amount { get; set; } = amount; public override string ToString() => Name; }

    private static IEnumerable<Proof> Grids() =>
    [
        P<DataGrid>("CanUserSort", c => c.CanUserSort = false, when: s => s.Click(Header(s, 0)), see: s => s.Control.SortDirection),
        P<DataGrid>("CanUserMultiSort", c => c.CanUserMultiSort = !c.CanUserMultiSort, when: s => { s.Click(Header(s, 0)); s.ClickAt(s.At(Header(s, 1)), RawInputModifiers.Control); }, see: s => s.Control.SortDescriptions.Count),
        P<DataGrid>("CanUserEdit", c => c.CanUserEdit = false, People, s => { s.Note(s.Control.BeginEdit(s.Control.View[0], s.Control.Columns[0])); }, s => s.Notes),
        P<DataGrid>("CanSelectRow", c => c.CanSelectRow = r => ((SampleRow)r).Name != "Alpha", when: s => s.Click(s.Labelled("Alpha")), see: s => s.Control.SelectedItem),
        P<DataGrid>("CommitEditOnLostFocus", c => c.CommitEditOnLostFocus = !c.CommitEditOnLostFocus, c => { People(c); c.CanUserEdit = true; }, make: BesideGrid,
            when: s => { var person = (Person)s.Control.View[0]; Edit(s, "Changed"); s.Focus((InputElement)((StackPanel)s.Control.Parent!).Children[1]); s.Wait(60); s.Note(person.Name); }, see: s => s.Notes),
        P<DataGrid>("DataSource", c => c.DataSource = (_, _) => Task.FromResult(new DataGridPage([new SampleRow("Remote", 1, "R")], 1)), when: s => s.Wait(60), see: s => s.Text()),
        P<DataGrid>("CacheRemotePages", c => c.CacheRemotePages = false, c => { c.PageSize = 1; c.Tag = 0; c.DataSource = (q, _) => { c.Tag = (int)c.Tag! + 1; return Task.FromResult(new DataGridPage([new SampleRow("Page " + q.PageIndex, 1, "R")], 3)); }; },
            s => { s.Wait(40); s.Control.NextPage(); s.Wait(40); s.Control.PreviousPage(); s.Wait(40); }, s => s.Control.Tag),
        P<DataGrid>("EmptyContent", c => c.EmptyContent = "No rows for you", c => c.ItemsSource = Array.Empty<object>(), see: s => s.Text()),
        P<DataGrid>("GroupHeaderTemplate", c => c.GroupHeaderTemplate = Marked(), Grouped, see: s => s.Text()),
        P<DataGrid>("GroupFooterTemplate", c => c.GroupFooterTemplate = Marked(), c => { Grouped(c); c.ShowGroupFooters = true; }, see: s => s.Text()),
        P<DataGrid>("ShowGroupFooters", c => c.ShowGroupFooters = true, Grouped),
        P<DataGrid>("GroupDescriptions", Grouped, see: s => s.Text()),
        P<DataGrid>("HeaderGroups", c => { var g = new DataGridColumnGroup { Header = "Both" }; foreach (var column in c.Columns) g.Columns.Add(column); c.HeaderGroups.Add(g); }, see: s => s.Text()),
        P<DataGrid>("IsStriped", c => c.IsStriped = !c.IsStriped),
        P<DataGrid>("PageIndex", c => c.PageIndex = 1, c => c.PageSize = 2, see: s => s.Text()),
        P<DataGrid>("PageSize", c => c.PageSize = 2, see: s => s.Text()),
        P<DataGrid>("RowDetailsTemplate", c => c.RowDetailsTemplate = Marked(), when: s => { s.Control.ExpandRow(s.Control.View[0]); s.Settle(); }, see: s => s.Text()),
        P<DataGrid>("ExpandedItems", c => c.ExpandedItems.Add(((IEnumerable<SampleRow>)c.ItemsSource!).First()), c => c.RowDetailsTemplate = Marked(), see: s => s.Text()),
        P<DataGrid>("RowHeightSelector", c => c.RowHeightSelector = _ => 70),
        P<DataGrid>("RowKeySelector", c => c.RowKeySelector = r => ((SampleRow)r).Name, when: s => { s.Click(s.Labelled("Alpha")); }, see: s => s.Control.SelectedRowKeys),
        P<DataGrid>("SaveEditAsync", c => c.SaveEditAsync = (_, _) => Task.FromResult<string?>("Refused"), c => { People(c); c.CanUserEdit = true; }, s => { Edit(s, "Changed"); _ = s.Control.CommitEditAsync(); s.Wait(60); }, s => s.Control.EditContext is null),
        P<DataGrid>("SaveRowAsync", c => c.SaveRowAsync = (d, _) => Task.FromResult<string?>("Refused"), c => { People(c); c.CanUserEdit = true; },
            s => { var editor = s.Control.CreateRowEditor(s.Control.View[0]); editor.Session!.BeginEdit(); _ = editor.Session.SaveAsync(); s.Wait(60); s.Note(editor.Session.Error); }, s => s.Notes),
        P<DataGrid>("SelectedItem", c => c.SelectedItem = ((IEnumerable<SampleRow>)c.ItemsSource!).ElementAt(1)),
        P<DataGrid>("SelectionMode", c => c.SelectionMode = DataGridSelectionMode.None, when: s => s.Click(s.Labelled("Alpha")), see: s => s.Control.SelectedItem),
        P<DataGrid>("SummaryRows", c => c.SummaryRows.Add(new DataGridSummaryRow { Header = "All together" }), see: s => s.Text()),
        P<DataGrid>("SummaryTemplate", c => c.SummaryTemplate = Marked(), c => c.SummaryRows.Add(new DataGridSummaryRow()), see: s => s.Text()),
        P<DataGrid>("UseExternalFiltering", c => c.UseExternalFiltering = true, c => c.FilterText = "Alpha", see: s => s.Control.View.Count),
        P<DataGrid>("UseExternalSorting", c => c.UseExternalSorting = true, when: s => { s.Control.Sort(s.Control.Columns[1], DataGridSortDirection.Ascending); s.Settle(); }, see: s => s.Control.View[0]),
        P<DataGrid>("Columns", c => c.Columns.RemoveAt(0), see: s => s.Text()),
        R<DataGrid>("ActiveCell", c => c.ActiveCell, s => s.Control.SetActiveCell(1, 1)),
        R<DataGrid>("SelectionAnchor", c => c.SelectionAnchor, s => s.Control.SetActiveCell(1, 1)),
        R<DataGrid>("AreAllMatchingRowsSelected", c => c.AreAllMatchingRowsSelected, s => s.Control.SelectAllMatchingRows(), c => { c.SelectionMode = DataGridSelectionMode.Multiple; c.RowKeySelector = r => ((SampleRow)r).Name; }),
        R<DataGrid>("SelectedRowKeys", c => c.SelectedRowKeys.Count, s => s.Click(s.Labelled("Alpha")), c => c.RowKeySelector = r => ((SampleRow)r).Name),
        R<DataGrid>("ExcludedRowKeys", c => c.ExcludedRowKeys.Count, s => { s.Control.SelectAllMatchingRows(); s.Control.SetRowSelected(s.Control.View[0], false); s.Settle(); }, c => { c.SelectionMode = DataGridSelectionMode.Multiple; c.RowKeySelector = r => ((SampleRow)r).Name; }),
        R<DataGrid>("EditContext", c => c.EditContext is null, s => s.Control.BeginEdit(s.Control.View[0], s.Control.Columns[0]), c => { People(c); c.CanUserEdit = true; }),
        R<DataGrid>("IsSaving", c => c.IsSaving, s => { Edit(s, "Changed"); _ = s.Control.CommitEditAsync(); s.Wait(20); }, c => { People(c); c.CanUserEdit = true; c.SaveEditAsync = async (_, t) => { await Task.Delay(3000, t); return null; }; }),
        R<DataGrid>("ItemCount", c => c.ItemCount, s => { s.Control.FilterText = "Alpha"; s.Settle(); }),
        R<DataGrid>("LastClipboardError", c => c.LastClipboardError, s => { s.Control.SetActiveCell(0, 1); s.Control.PasteCells("not a number"); }, c => { People(c); c.CanUserEdit = true; }),
        R<DataGrid>("LoadError", c => c.LoadError, s => { s.Control.DataSource = (_, _) => throw new InvalidOperationException("Offline"); s.Wait(60); }),
        R<DataGrid>("PageCount", c => c.PageCount, s => s.Control.PageSize = 2),
        R<DataGrid>("PageSummary", c => c.PageSummary, s => s.Control.PageSize = 2),
        R<DataGrid>("RowGroups", c => c.RowGroups.Count, s => { Grouped(s.Control); s.Settle(); }),
        R<DataGrid>("SelectedItems", c => c.SelectedItems.Count, s => s.Click(s.Labelled("Alpha"))),
        R<DataGrid>("SortColumn", c => c.SortColumn?.Header, s => s.Click(Header(s, 0))),
        R<DataGrid>("SortDescriptions", c => c.SortDescriptions.Count, s => s.Click(Header(s, 0))),
        R<DataGrid>("SortDirection", c => c.SortDirection, s => s.Click(Header(s, 0))),
        R<DataGrid>("Summaries", c => c.Summaries.Count, s => { s.Control.SummaryRows.Add(new DataGridSummaryRow()); s.Settle(); }),
        R<DataGrid>("View", c => c.View.Count, s => { s.Control.FilterText = "Alpha"; s.Settle(); }),

        P<TreeGrid>("Model", c => c.Model = OtherTree(), see: s => s.Text()),
        P<TreeGrid>("Columns", c => c.Columns.Add(new DataGridColumn { Header = "Key", ValueSelector = n => ((HierarchyNode)n).Key }), see: s => s.Text()),
        R<TreeGrid>("Grid", c => c.Grid.Columns.Count, s => { s.Control.Columns.Add(new DataGridColumn { Header = "Key", ValueSelector = n => ((HierarchyNode)n).Key }); s.Settle(); }),
    ];

    private static void People(DataGrid grid)
    {
        grid.Columns.Clear();
        grid.Columns.Add(new DataGridColumn { Header = "Name", Key = "Name", IsReadOnly = false, Binding = new Binding("Name"), ValueSelector = p => ((Person)p).Name, ValueSetter = (p, v) => ((Person)p).Name = v as string ?? "" });
        grid.Columns.Add(new DataGridColumn
        {
            Header = "Amount", Key = "Amount", IsReadOnly = false, Binding = new Binding("Amount"), ValueSelector = p => ((Person)p).Amount, ValueSetter = (p, v) => ((Person)p).Amount = (double)v!,
            PasteParser = text => double.TryParse(text, out var number) ? number : throw new FormatException("Not a number"),
        });
        grid.ItemsSource = new List<Person> { new("Ada", 3), new("Bo", 5) };
    }
    private static void Grouped(DataGrid grid) => grid.GroupDescriptions.Add(new DataGridGroupDescriptor { KeySelector = r => ((SampleRow)r).Group });
    private static Visual Header(Scene<DataGrid> scene, int index) => scene.All<DataGridColumnHeader>().ElementAt(index);
    private static void Edit(Scene<DataGrid> scene, string text)
    {
        scene.Control.BeginEdit(scene.Control.View[0], scene.Control.Columns[0]);
        scene.Settle();
        var box = scene.Find<TextBox>();
        scene.Focus(box);
        box.Text = text;
        scene.Settle();
    }
    private static DataGrid BesideGrid()
    {
        var grid = new DataGrid { Height = 280 };
        grid.Columns.Add(new DataGridColumn { Header = "Name", IsReadOnly = false, Binding = new Binding("Name") });
        _ = new StackPanel { Children = { grid, new Avalonia.Controls.Button { Name = "Page", Content = "Page" } } };
        return grid;
    }
}
