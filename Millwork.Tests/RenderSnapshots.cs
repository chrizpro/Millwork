using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using MillworkButton = Millwork.Controls.Button;
using Millwork.Controls;
using Millwork.Primitives;
using Avalonia.Styling;
using Xunit;

namespace Millwork.Tests;

/// <summary>
/// Renders the library to PNG files under <c>artifacts/snapshots</c>. These are not assertions -
/// they are a way to look at every variant in both theme variants without launching a UI, which is
/// how the control themes get reviewed.
/// </summary>
public class RenderSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Buttons(string variant)
    {
        SnapshotHarness.CaptureFigure($"buttons-{variant.ToLowerInvariant()}", variant, 900, 290, Row(
            Line(
                new MillworkButton { Content = "Filled", Variant = ButtonVariant.Filled },
                new MillworkButton { Content = "Tonal", Variant = ButtonVariant.Tonal },
                new MillworkButton { Content = "Outlined", Variant = ButtonVariant.Outlined },
                new MillworkButton { Content = "Text", Variant = ButtonVariant.Text },
                new MillworkButton { Content = "Danger", Variant = ButtonVariant.Danger },
                new MillworkButton { Content = "Danger outlined", Variant = ButtonVariant.DangerOutlined }),
            Line(
                new MillworkButton { Content = "Small", Size = ControlSize.Small },
                new MillworkButton { Content = "Medium", Size = ControlSize.Medium },
                new MillworkButton { Content = "Large", Size = ControlSize.Large },
                new MillworkButton { Content = "Pill", Shape = ButtonShape.Pill, Variant = ButtonVariant.Tonal },
                new MillworkButton { Content = "Square", Shape = ButtonShape.Square, Variant = ButtonVariant.Outlined }),
            Line(
                new MillworkButton { Content = "Icon left", Icon = "\u2605" },
                new MillworkButton { Content = "Icon right", Icon = "\u2192", IconPlacement = IconPlacement.Right, Variant = ButtonVariant.Outlined },
                new MillworkButton { Icon = "\u2605", Variant = ButtonVariant.Tonal },
                new MillworkButton { Content = "Loading", IsLoading = true },
                new MillworkButton { Content = "Disabled", IsEnabled = false }),
            Line(
                new Progress { Variant = ProgressVariant.Circular, IsIndeterminate = true, Diameter = 16 },
                new Progress { Variant = ProgressVariant.Circular, IsIndeterminate = true, Diameter = 24, StrokeThickness = 3 },
                new Skeleton { Width = 160, Height = 14 },
                new Skeleton { Width = 90, Height = 14 })));
    }

    private static StackPanel Row(params Control[] lines)
    {
        var panel = new StackPanel { Spacing = 20, Margin = new Thickness(28) };
        foreach (var line in lines)
        {
            panel.Children.Add(line);
        }

        return panel;
    }

    private static StackPanel Line(params Control[] items)
    {
        var panel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            VerticalAlignment = VerticalAlignment.Center,
        };

        foreach (var item in items)
        {
            panel.Children.Add(item);
        }

        return panel;
    }

}
