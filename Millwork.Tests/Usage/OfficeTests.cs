using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;

namespace Millwork.Tests.Usage;

/// <summary>What the back office of the Mislaid sample ran into.</summary>
public class OfficeTests
{
    [AvaloniaFact]
    public void The_line_between_vertical_steps_reaches_the_next_one_however_long_the_text_is()
    {
        var steps = new Steps { IsVertical = true };
        steps.Items.Add(new StepItem { Header = "Short" });
        steps.Items.Add(new StepItem { Header = "Long", Description = "It will say it has not eaten. Do not believe it, and do not look into its eyes for long.", IsOptional = true, MaxWidth = 200 });
        steps.Items.Add(new StepItem { Header = "Last" });
        using var person = new Person(steps);
        foreach (var item in steps.Items.OfType<StepItem>().Take(2))
        {
            var line = item.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_Connector");
            var end = line.TranslatePoint(new Point(0, line.Bounds.Height), item)!.Value.Y; var start = line.TranslatePoint(default, item)!.Value.Y;
            Assert.InRange(start, 30, 36); Assert.InRange(item.Bounds.Height - end, 0, 6);
        }
    }

    [AvaloniaTheory]
    [InlineData(360)]
    [InlineData(800)]
    public void The_content_of_vertical_steps_stays_in_sight(double width)
    {
        var button = new Millwork.Controls.Button { Content = "Counted", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left };
        var steps = new Steps { IsVertical = true };
        steps.Items.Add(new StepItem { Header = "Count", Description = "Twice, if there are more of them than there were this morning, and three times if there are fewer.", Content = button });
        steps.Items.Add(new StepItem { Header = "Lock" });
        using var person = new Person(steps, width);
        var at = button.TranslatePoint(default, steps)!.Value;
        Assert.True(at.X + button.Bounds.Width <= steps.Bounds.Width, $"{at} {button.Bounds.Width}");
        Assert.Equal(width < 480, at.X < 30);
    }

    [AvaloniaFact]
    public void A_back_button_bound_to_the_stack_leaves_no_gap_on_the_first_page()
    {
        var stack = AvaloniaRuntimeXamlLoader.Parse<NavigationStack>("""
            <mw:NavigationStack xmlns="https://github.com/avaloniaui" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" xmlns:mw="urn:millwork">
              <mw:NavigationStack.PageTemplate>
                <DataTemplate>
                  <mw:TopAppBar>
                    <mw:TopAppBar.NavigationContent><mw:Button Content="Back" IsVisible="{Binding $parent[mw:NavigationStack].CanGoBack}" /></mw:TopAppBar.NavigationContent>
                    <TextBlock Text="{Binding}" />
                  </mw:TopAppBar>
                </DataTemplate>
              </mw:NavigationStack.PageTemplate>
            </mw:NavigationStack>
            """);
        stack.Root = "Cover"; using var person = new Person(stack);
        double Left(string title) => stack.GetVisualDescendants().OfType<TextBlock>().Last(t => t.Text == title).TranslatePoint(default, stack)!.Value.X;
        Assert.Equal(16, Left("Cover"));
        stack.Push("Two"); Person.Wait(500); Assert.True(Left("Two") >= 64, $"{Left("Two")}");
    }

    [AvaloniaFact]
    public void A_hidden_back_button_leaves_no_gap_before_the_title()
    {
        var back = new Millwork.Controls.Button { Content = "Back", IsVisible = false }; var title = new TextBlock { Text = "Handbook" };
        var bar = new TopAppBar { NavigationContent = back, Content = title };
        using var person = new Person(bar);
        double Left() => title.TranslatePoint(default, bar)!.Value.X;
        Assert.Equal(16, Left());
        back.IsVisible = true; Person.Settle(); Assert.True(Left() >= 64, $"{Left()}");
        back.IsVisible = false; Person.Settle(); Assert.Equal(16, Left());
    }
}
