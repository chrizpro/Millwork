using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Millwork.Controls;
using Xunit;
using MillworkCheckBox = Millwork.Controls.CheckBox;
using MillworkRadioButton = Millwork.Controls.RadioButton;

namespace Millwork.Tests;

/// <summary>Review-only render (the published figure is drawn by <see cref="DocsFigures"/>). Published visual coverage for the check box and radio button themes.</summary>
public class ToggleSnapshots
{
    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void States(string theme)
    {
        SnapshotHarness.Capture($"toggles-states-{theme.ToLowerInvariant()}", theme, 560, 210,
            new StackPanel
            {
                Spacing = 18,
                Margin = new Thickness(24),
                Children =
                {
                    Group("Checkboxes",
                        new MillworkCheckBox { Content = "Unchecked" },
                        new MillworkCheckBox { Content = "Checked", IsChecked = true },
                        new MillworkCheckBox { Content = "Mixed", IsThreeState = true, IsChecked = null },
                        new MillworkCheckBox { Content = "Disabled", IsChecked = true, IsEnabled = false }),
                    Group("Radio buttons",
                        new MillworkRadioButton { Content = "Standard", GroupName = "snapshot" },
                        new MillworkRadioButton { Content = "Selected", GroupName = "snapshot", IsChecked = true },
                        new MillworkRadioButton { Content = "Disabled", GroupName = "snapshot", IsEnabled = false }),
                },
            });
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Sizing(string theme)
    {
        SnapshotHarness.Capture($"toggles-sizing-{theme.ToLowerInvariant()}", theme, 560, 170,
            new StackPanel
            {
                Spacing = 18,
                Margin = new Thickness(24),
                Children =
                {
                    Group("Checkbox size", Sizes(size => new MillworkCheckBox { Content = size.ToString(), Size = size, IsChecked = true })),
                    Group("Radio size", Sizes(size => new MillworkRadioButton { Content = size.ToString(), Size = size, IsChecked = true })),
                },
            });
    }

    private static Control[] Sizes(Func<ControlSize, Control> create) =>
        Enum.GetValues<ControlSize>().Select(create).ToArray();

    private static StackPanel Group(string caption, params Control[] controls)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 16,
            VerticalAlignment = VerticalAlignment.Center,
        };

        foreach (var control in controls)
        {
            row.Children.Add(control);
        }

        return new StackPanel
        {
            Spacing = 8,
            Children =
            {
                new TextBlock { Text = caption, FontSize = 11, FontWeight = FontWeight.SemiBold, Opacity = 0.55 },
                row,
            },
        };
    }
}

