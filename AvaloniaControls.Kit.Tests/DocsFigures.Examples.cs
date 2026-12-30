using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Tests.Documentation;
using MyApp;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>The classes from the "Build on the Kit" pages.</summary>
public partial class DocsFigures
{
    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Own_chart_figure(string theme) => Figure("own-chart", theme, 720, () => Row(60,
        Example("LollipopChart", At(new LollipopChart
        {
            Height = 220, ShowAxisLabels = true, PlotPadding = new Thickness(36, 14, 12, 28),
            Values = [12, 19, 8, 24, 17], CategoryLabels = ["Mon", "Tue", "Wed", "Thu", "Fri"],
        }, 340)),
        Example("WaffleChart", At(new WaffleChart { Height = 220, Values = [48, 27, 17, 8], CategoryLabels = ["Rent", "Food", "Travel", "Fun"] }, 220))));

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Own_field_figure(string theme) => Figure("own-field", theme, 720, () =>
    {
        var row = Row(60,
            At(new PriorityField { Label = "Priority", HelperText = "How soon it is needed", Value = Priority.Normal }, 280),
            At(new PriorityField { Label = "Priority", ErrorText = "Choose a priority." }, 280));
        row.Resources.MergedDictionaries.Add(ExampleTests.PriorityTheme());
        return row;
    });

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Filter_editor_figure(string theme) => Figure("filter-editor", theme, 720, () =>
    {
        Control Editor(DataGridColumn column)
        {
            var grid = new DataGrid(); grid.Columns.Add(column);
            return At(grid.CreateFilterEditor(column), 300);
        }
        return Row(48,
            Example("A number column", Editor(new DataGridColumn
            {
                Key = "budget", Header = "Budget", FilterValueKind = FilterValueKind.Number,
                FilterCriteria = new(FilterJoin.And, [new(FilterOperator.Between, FilterValue.Parse(FilterValueKind.Number, "100"), FilterValue.Parse(FilterValueKind.Number, "500"))]),
            })),
            Example("A text column", Editor(new DataGridColumn
            {
                Key = "name", Header = "Name",
                FilterCriteria = new(FilterJoin.Or, [new(FilterOperator.StartsWith, FilterValue.Parse(FilterValueKind.Text, "North")), new(FilterOperator.Contains, FilterValue.Parse(FilterValueKind.Text, "coast"))]),
            })));
    });
}
