using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Millwork.Controls;
using Xunit;
using MillworkButton = Millwork.Controls.Button;

namespace Millwork.Tests;

/// <summary>
/// One figure per section of the Button documentation page.
/// </summary>
/// <remarks>
/// Each of these is both the reference image for its section and the poster the interactive example
/// sits behind until someone runs it. That pairing is the point: what you look at before pressing
/// "Try it" and what you get after are painted by the same controls, so the still frame cannot
/// promise something the live one does not do.
/// </remarks>
public class ButtonSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Emphasis(string theme)
    {
        SnapshotHarness.CaptureFigure($"button-emphasis-{theme.ToLowerInvariant()}", theme, 575, 170, Stack(
            Labeled("Highest emphasis",
                new MillworkButton { Content = "Save changes", Variant = ButtonVariant.Filled },
                new MillworkButton { Content = "Save changes", Variant = ButtonVariant.Tonal },
                new MillworkButton { Content = "Save changes", Variant = ButtonVariant.Outlined },
                new MillworkButton { Content = "Save changes", Variant = ButtonVariant.Text }),
            Labeled("Destructive",
                new MillworkButton { Content = "Delete", Variant = ButtonVariant.Danger },
                new MillworkButton { Content = "Delete", Variant = ButtonVariant.DangerOutlined })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Sizing(string theme)
    {
        SnapshotHarness.CaptureFigure($"button-sizing-{theme.ToLowerInvariant()}", theme, 470, 270, Stack(
            Labeled("Size — 30, 38 and 46px",
                new MillworkButton { Content = "Small", Size = ControlSize.Small },
                new MillworkButton { Content = "Medium", Size = ControlSize.Medium },
                new MillworkButton { Content = "Large", Size = ControlSize.Large }),
            Labeled("Shape",
                new MillworkButton { Content = "Rounded", Variant = ButtonVariant.Tonal },
                new MillworkButton { Content = "Pill", Variant = ButtonVariant.Tonal, Shape = ButtonShape.Pill },
                new MillworkButton { Content = "Square", Variant = ButtonVariant.Tonal, Shape = ButtonShape.Square }),
            Labeled("IsFullWidth — stretches to whatever it is placed in",
                new Border
                {
                    Width = 320,
                    Child = new MillworkButton { Content = "Continue", IsFullWidth = true },
                })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Icons(string theme)
    {
        SnapshotHarness.CaptureFigure($"button-icons-{theme.ToLowerInvariant()}", theme, 430, 170, Stack(
            Labeled("Placement",
                new MillworkButton { Content = "Confirm", Icon = "✓" },
                new MillworkButton
                {
                    Content = "Continue",
                    Icon = "→",
                    IconPlacement = IconPlacement.Right,
                    Variant = ButtonVariant.Outlined,
                }),
            Labeled("Icon only — no Content",
                new MillworkButton { Icon = "✓", Variant = ButtonVariant.Filled },
                new MillworkButton { Icon = "★", Variant = ButtonVariant.Tonal },
                new MillworkButton { Icon = "↗", Variant = ButtonVariant.Outlined, Shape = ButtonShape.Pill })));
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void States(string theme)
    {
        SnapshotHarness.CaptureFigure($"button-states-{theme.ToLowerInvariant()}", theme, 415, 170, Stack(
            Labeled("Loading — the ring replaces the icon, and activation is swallowed",
                new MillworkButton { Content = "Submit", IsLoading = true },
                new MillworkButton { Content = "Submit", IsLoading = true, Variant = ButtonVariant.Outlined },
                new MillworkButton { Content = "Submit", IsLoading = true, Variant = ButtonVariant.Text }),
            Labeled("Disabled — one appearance for every variant",
                new MillworkButton { Content = "Filled", IsEnabled = false },
                new MillworkButton { Content = "Outlined", IsEnabled = false, Variant = ButtonVariant.Outlined },
                new MillworkButton { Content = "Danger", IsEnabled = false, Variant = ButtonVariant.Danger })));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Feedback(string theme)
    {
        SnapshotHarness.CaptureFigure($"button-feedback-{theme.ToLowerInvariant()}", theme, 520, 220, Stack(
            Labeled("Elevation — flat through raised",
                new MillworkButton { Content = "Flat" },
                new MillworkButton { Content = "Low", Elevation = 1 },
                new MillworkButton { Content = "Raised", Elevation = 2 },
                new MillworkButton { Content = "High", Elevation = 4 }),
            Labeled("Feedback and a custom loading slot",
                new MillworkButton { Content = "Click me", IsRippleEnabled = true, Elevation = 2 },
                new MillworkButton { Content = "Save", IsLoading = true, LoadingContent = "…" },
                new MillworkButton { Content = "No motion", IsAnimationEnabled = false })));
    }

    private static StackPanel Stack(params Control[] groups)
    {
        var panel = new StackPanel { Spacing = 18, Margin = new Thickness(24) };

        foreach (var group in groups)
        {
            panel.Children.Add(group);
        }

        return panel;
    }

    /// <summary>A caption over a row, so a figure can carry more than one idea without ambiguity.</summary>
    private static StackPanel Labeled(string caption, params Control[] items)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            VerticalAlignment = VerticalAlignment.Center,
        };

        foreach (var item in items)
        {
            row.Children.Add(item);
        }

        return new StackPanel
        {
            Spacing = 8,
            Children =
            {
                new TextBlock
                {
                    Text = caption,
                    FontSize = 11,
                    FontWeight = FontWeight.SemiBold,
                    Opacity = 0.55,
                },
                row,
            },
        };
    }
}
