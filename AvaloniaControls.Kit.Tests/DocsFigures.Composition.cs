using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitButton3 = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

public partial class DocsFigures
{
    private static T At<T>(T control, double width) where T : Control
    {
        control.Width = width;
        control.HorizontalAlignment = HorizontalAlignment.Left;
        return control;
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Composition_figures(string theme)
    {
        static AvatarGroup People(int visible, int? total = null, ControlSize size = ControlSize.Medium)
        {
            var group = new AvatarGroup { MaxVisible = visible, TotalCount = total, HorizontalAlignment = HorizontalAlignment.Left };
            foreach (var (initials, name) in new[] { ("AL", "Ada Lovelace"), ("GH", "Grace Hopper"), ("AT", "Alan Turing"), ("BL", "Barbara Liskov"), ("KT", "Ken Thompson"), ("MH", "Margaret Hamilton") })
                group.Items.Add(new Avatar { Initials = initials, ColorSeed = name, AutoColor = true, Size = size });
            return group;
        }

        Figure("composition-helpers", theme, 720, () => Column(
            Example("AvatarGroup: everyone, the first three, and a total from the server", Row(40, People(6), People(3), People(3, 128, ControlSize.Large))),
            Example("BadgeDecorator: a count, a dot and a status", Row(40,
                new BadgeDecorator { ChildContent = new Avatar { Initials = "AL", Size = ControlSize.Large }, BadgeContent = new Badge { Count = 4 } },
                new BadgeDecorator { ChildContent = new Avatar { Initials = "GH", Size = ControlSize.Large }, BadgeContent = new Badge { IsDot = true, Variant = BadgeVariant.Success }, BadgeVerticalAlignment = VerticalAlignment.Bottom },
                new BadgeDecorator { ChildContent = new KitButton3 { Content = "Inbox", Variant = ButtonVariant.Tonal, Margin = new Thickness(0, 6, 8, 0) }, BadgeContent = new Badge { Count = 12 } })),
            Example("ButtonGroup: one set of actions, joined", Row(40,
                new ButtonGroup { Items = { "Copy", "Paste", "Delete" } },
                new ButtonGroup { Items = { "Day", "Week", "Month" }, Variant = ButtonVariant.Tonal, Size = ControlSize.Small },
                new ButtonGroup { Items = { "Raise", "Lower" }, Orientation = Orientation.Vertical }))));
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Data_paginator_figure(string theme) => Figure("data-paginator", theme, 720, () => Column(
        Example("A known total", new DataPaginator { TotalCount = 1204, PageIndex = 3, PageSize = 25 }),
        Example("The last page", new DataPaginator { TotalCount = 42, PageIndex = 4 }),
        Example("An unknown total, with more to come", new DataPaginator { PageIndex = 1, HasNextPage = true })));

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Popover_figure(string theme) => Figure("popover", theme, 720, () =>
    {
        // The surface itself, laid out under its button as the flyout places it.
        Control Open(string label, Control content) => Column(6, new KitButton3 { Content = label, Variant = ButtonVariant.Outlined, HorizontalAlignment = HorizontalAlignment.Left }, new PopoverPresenter { Content = content, HorizontalAlignment = HorizontalAlignment.Left });
        return Row(60,
            Open("Share", At(Column(12, new TextField { Label = "Invite by email", Watermark = "name@example.com" }, new Switch { Content = "Can edit", IsChecked = true }, new KitButton3 { Content = "Send invite", Size = ControlSize.Small, HorizontalAlignment = HorizontalAlignment.Left }), 260)),
            Open("About this score", At(Column(6, new TextBlock { Text = "Quality score", FontWeight = FontWeight.SemiBold }, new TextBlock { Text = "The share of records with no missing fields, over the last 30 days.", TextWrapping = TextWrapping.Wrap }), 230)));
    });

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Range_field_figure(string theme) => Figure("temporal-ranges", theme, 720, () =>
    {
        var zone = TimeSpan.Zero;
        var dates = At(new DateRangeField { Value = new(new DateTimeOffset(2026, 3, 9, 0, 0, 0, zone), new DateTimeOffset(2026, 3, 13, 0, 0, 0, zone)) }, 620);
        dates.Start.Label = "Check in"; dates.End.Label = "Check out";
        var times = At(new TimeRangeField { Value = new(new TimeSpan(22, 0, 0), new TimeSpan(6, 0, 0)) }, 620);
        times.Start.Label = "Shift starts"; times.End.Label = "Shift ends";
        return Column(Example("DateRangeField", dates), Example("TimeRangeField, past midnight", times));
    });

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Composed_chart_figure(string theme) => Figure("composed-chart", theme, 720, () =>
    {
        var chart = At(new ComposedChart
        {
            Height = 300, ShowAxisLabels = true, CategoryLabels = ["Jan", "Feb", "Mar", "Apr", "May", "Jun"], PlotPadding = new Thickness(48, 14, 48, 28), Minimum = 0,
        }, 640);
        chart.Series.Add(new ChartSeries { Id = "orders", Label = "Orders", Kind = ChartSeriesKind.Bar, Values = [120, 132, 101, 154, 190, 210] });
        chart.Series.Add(new ChartSeries { Id = "rate", Label = "Conversion", Kind = ChartSeriesKind.Line, Values = [2.1, 2.4, 2.2, 2.9, 3.4, 3.8], Axis = new ChartAxis { LabelFormatter = value => value.ToString("0.0") + "%" } });
        return Column(Example("Orders as bars on the left scale, conversion as a line on the right one", Column(8, chart, new ChartLegend { Chart = chart })));
    });

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Input_depth_figure(string theme) => Figure("input-depth", theme, 720, () =>
    {
        var tags = At(new TagsInput { Placeholder = "Add a tag" }, 300);
        tags.SelectedItems.Add("design"); tags.SelectedItems.Add("research");
        return Columns(2,
            Example("Text on either side of a field", At(new TextField { Label = "Price", Text = "49.00", LeadingContent = "$", TrailingContent = "per month" }, 300)),
            Example("Tags", tags),
            Example("Half stars", new Rating { Value = 3.5, Precision = 0.5 }),
            Example("A field with its rules showing", At(new TextField { Label = "Work email", Text = "ada@", IsRequired = true, ErrorText = "Enter a full address." }, 300)));
    });
}
