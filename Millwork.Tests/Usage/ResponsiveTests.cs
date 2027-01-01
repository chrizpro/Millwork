using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Millwork.Adaptive;
using Millwork.Controls;
using Xunit;

namespace Millwork.Tests.Usage;

/// <summary>The parts of a page that make it fit a phone.</summary>
public class ResponsiveTests
{
    private static Window Show(Control content, double width, double height = 600)
    {
        var window = new Window { Width = width, Height = height, Content = content }; window.Show(); window.UpdateLayout(); return window;
    }
    private static void Resize(Window window, double width) { window.Width = width; Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); }

    [AvaloniaTheory]
    [InlineData(1000, 4, 238)] // Four columns of 200 or more, with 16 between them.
    [InlineData(700, 3, 222.67)]
    [InlineData(415, 1, 415)] // One pixel short of two.
    [InlineData(416, 2, 200)]
    [InlineData(150, 1, 150)]
    [InlineData(3000, 5, 587.2)]
    public void A_grid_has_as_many_columns_as_fit(double width, int columns, double each)
    {
        var grid = new ResponsiveGrid { MinColumnWidth = 200, MaxColumns = 5, Width = width }; for (var i = 0; i < 7; i++) grid.Children.Add(new Border { MinHeight = 20 + i * 10 });
        grid.Children[2].IsVisible = false; var window = Show(new Canvas { Children = { grid } }, 3200); var shown = grid.Children.Where(c => c.IsVisible).ToList();
        Assert.Equal(columns, shown.Count(c => c.Bounds.Y == 0)); Assert.All(shown, c => Assert.Equal(each, c.Bounds.Width, 1d));
        Assert.All(shown.GroupBy(c => c.Bounds.Y), row => Assert.Single(row.Select(c => c.Bounds.Height).Distinct()));
        Assert.True(shown.Max(c => c.Bounds.Right) <= width + 1); Assert.Equal(shown.Max(c => c.Bounds.Bottom), grid.Bounds.Height, 1d);
        window.Close();
    }

    [AvaloniaFact]
    public void A_grid_without_a_width_is_one_row()
    {
        var grid = new ResponsiveGrid { MinColumnWidth = 100, ColumnSpacing = 10 }; for (var i = 0; i < 3; i++) grid.Children.Add(new Border { Height = 20 });
        grid.Measure(Size.Infinity); Assert.Equal(new Size(320, 20), grid.DesiredSize); new ResponsiveGrid().Measure(Size.Infinity);
    }

    [AvaloniaTheory]
    [InlineData(SidebarPlacement.Left)]
    [InlineData(SidebarPlacement.Right)]
    public void A_sidebar_goes_under_or_above_when_there_is_no_room(SidebarPlacement placement)
    {
        var side = new Border { Height = 100, Background = Brushes.Red }; var main = new Border { Height = 300 };
        var layout = new SidebarLayout { Sidebar = side, Content = main, SidebarPlacement = placement, SidebarWidth = new(200), Spacing = 20, StackBelow = 600, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top };
        var window = Show(layout, 1000); var isLeft = placement == SidebarPlacement.Left;
        Assert.False(layout.IsStacked); Assert.Equal(200, side.Bounds.Width); Assert.Equal(780, main.Bounds.Width); Assert.Equal(isLeft ? 0 : 800, side.Bounds.X); Assert.Equal(300, layout.Bounds.Height);
        Resize(window, 390);
        Assert.True(layout.IsStacked); Assert.Contains(":stacked", layout.Classes); Assert.Equal(390, side.Bounds.Width); Assert.Equal(390, main.Bounds.Width); Assert.Equal(isLeft ? 0 : 320, side.Bounds.Y); Assert.Equal(420, layout.Bounds.Height);
        side.IsVisible = false; window.UpdateLayout(); Assert.False(layout.IsStacked); Assert.Equal(390, main.Bounds.Width); Assert.Equal(0, main.Bounds.Y); Assert.Equal(300, layout.Bounds.Height);
        window.Close();
    }

    [AvaloniaFact]
    public void A_sidebar_can_have_a_share_or_the_width_it_asks_for()
    {
        var side = new Border { Child = new Border { Width = 130 } }; var main = new Border(); var layout = new SidebarLayout { Sidebar = side, Content = main, SidebarWidth = GridLength.Parse("0.5*"), Spacing = 40 };
        var window = Show(layout, 1000); Assert.Equal(320, side.Bounds.Width); Assert.Equal(640, main.Bounds.Width);
        layout.SidebarWidth = GridLength.Auto; window.UpdateLayout(); Assert.Equal(130, side.Bounds.Width); Assert.Equal(830, main.Bounds.Width);
        layout.Sidebar = null; window.UpdateLayout(); Assert.Equal(1000, main.Bounds.Width); Assert.Null(side.Parent);
        window.Close();
    }

    [AvaloniaFact]
    public void A_control_can_be_shown_only_in_some_windows()
    {
        var wide = new Border(); var phone = new Border(); var own = new Border { IsVisible = false }; var middle = new Border();
        MillworkAdaptive.SetVisibleFrom(wide, FormFactor.Medium); MillworkAdaptive.SetVisibleUpTo(phone, FormFactor.Compact); MillworkAdaptive.SetVisibleFrom(own, FormFactor.Medium);
        MillworkAdaptive.SetVisibleFrom(middle, FormFactor.Medium); MillworkAdaptive.SetVisibleUpTo(middle, FormFactor.Medium);
        var panel = new StackPanel { Children = { wide, phone, own, middle } }; var window = Show(panel, 1200); bool[] Shown() => [wide.IsVisible, phone.IsVisible, own.IsVisible, middle.IsVisible];
        Assert.Equal([true, false, false, false], Shown());
        Resize(window, 800); Assert.Equal([true, false, false, true], Shown());
        Resize(window, 390); Assert.Equal([false, true, false, false], Shown());
        own.IsVisible = true; Assert.False(own.IsVisible); Resize(window, 1200); Assert.True(own.IsVisible);
        MillworkAdaptive.SetFormFactor(panel, FormFactor.Compact); Assert.Equal([false, true, false, false], Shown()); // Forced, as in a preview of a phone.
        MillworkAdaptive.SetFormFactor(panel, null); phone.ClearValue(MillworkAdaptive.VisibleUpToProperty); Assert.Equal([true, true, true, false], Shown());
        window.Close();
    }

    /// <summary>A sidebar that is hidden on a phone leaves its room to the content.</summary>
    [AvaloniaFact]
    public void A_sidebar_can_be_left_out_on_a_phone()
    {
        var side = new Border { Height = 80 }; var main = new Border { Height = 200 }; MillworkAdaptive.SetVisibleFrom(side, FormFactor.Medium); var layout = new SidebarLayout { Sidebar = side, Content = main };
        var window = Show(layout, 1000); Assert.Equal(696, main.Bounds.Width); Resize(window, 390); Assert.Equal(390, main.Bounds.Width); Assert.False(layout.IsStacked); window.Close();
    }
}
