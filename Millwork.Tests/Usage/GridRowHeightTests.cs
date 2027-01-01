using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Millwork.Adaptive;
using Millwork.Controls;
using Xunit;
using Button = Millwork.Controls.Button;

namespace Millwork.Tests.Usage;

/// <summary>A column of checkboxes or arrows does not decide how tall the rows are. Size does.</summary>
public class GridRowHeightTests
{
    private static DataGrid Grid(ControlSize size) => new()
    {
        Size = size, SelectionMode = DataGridSelectionMode.Multiple, ItemsSource = new[] { "Oslo", "Porto" }, Height = 300,
        RowDetailsTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<string>((name, _) => new TextBlock { Text = name }),
        Columns =
        {
            new DataGridColumn { Width = 46, MinWidth = 40, SelectionControl = DataGridSelectionControl.CheckBox },
            new DataGridColumn { Width = 44, MinWidth = 40, IsRowExpander = true },
            new DataGridColumn { Header = "Name", ValueSelector = item => item },
        },
    };

    [AvaloniaTheory]
    [InlineData(ControlSize.Small, 32)]
    [InlineData(ControlSize.Medium, 40)]
    [InlineData(ControlSize.Large, 52)]
    public void Rows_are_as_tall_as_Size_says(ControlSize size, double height)
    {
        using var person = new Person(Grid(size));
        Assert.Equal(height, person.Find<DataGridRow>().Bounds.Height);
    }

    [AvaloniaFact]
    public void Rows_follow_a_change_of_Size()
    {
        var grid = Grid(ControlSize.Large);
        using var person = new Person(grid);
        grid.Size = ControlSize.Small; Person.Settle();
        Assert.Equal(32, person.Find<DataGridRow>().Bounds.Height);
    }

    /// <summary>A compact window gives buttons more padding, which used to squeeze the arrow out of its column.</summary>
    [AvaloniaTheory]
    [InlineData(FormFactor.Compact)]
    [InlineData(FormFactor.Expanded)]
    public void The_arrow_that_opens_a_row_fits_in_its_column(FormFactor window)
    {
        var grid = Grid(ControlSize.Small); MillworkAdaptive.SetFormFactor(grid, window);
        using var person = new Person(grid);
        var button = person.Find<Button>(b => b.Icon is "›");
        var arrow = person.Find<TextBlock>(text => text.Text == "›");
        Assert.True(arrow.Bounds.Width >= arrow.DesiredSize.Width && arrow.DesiredSize.Width > 3, $"The arrow is {arrow.Bounds.Width} wide and wants {arrow.DesiredSize.Width}.");
        Assert.True(person.Center(button).X is > 46 and < 90);
        person.Press(button);
        Assert.True(grid.IsRowExpanded("Oslo"));
        Assert.Equal("⌄", button.Icon);
    }
}
