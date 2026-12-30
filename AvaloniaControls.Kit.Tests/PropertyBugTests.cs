using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using Xunit;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests;

/// <summary>Properties that were declared but ignored, or honored only when set before the control loaded.</summary>
public class PropertyBugTests
{
    private static Window Show(Control content)
    {
        var window = new Window { Width = 520, Height = 420, Content = content };
        window.Show();
        Settle(window);
        return window;
    }

    private static void Settle(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static byte[] Frame(Window window)
    {
        Settle(window);
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        using var stream = new MemoryStream();
        window.CaptureRenderedFrame()!.Save(stream);
        return stream.ToArray();
    }

    private static T Part<T>(Visual root, string name) where T : Control =>
        root.GetVisualDescendants().OfType<T>().First(control => control.Name == name);

    [AvaloniaFact]
    public void Button_icon_control_can_be_set_replaced_moved_and_removed_after_load()
    {
        var button = new KitButton { Content = "Save" };
        var window = Show(button);
        var first = new TextBlock { Text = "1" };

        button.Icon = first;
        Settle(window);
        Assert.True(first.IsEffectivelyVisible);
        var label = Part<Avalonia.Controls.Presenters.ContentPresenter>(button, "PART_ContentPresenter");
        Assert.True(first.TranslatePoint(default, button)!.Value.X < label.TranslatePoint(default, button)!.Value.X);

        button.IconPlacement = IconPlacement.Right;
        Settle(window);
        Assert.True(first.IsEffectivelyVisible);
        Assert.True(first.TranslatePoint(default, button)!.Value.X > label.TranslatePoint(default, button)!.Value.X);

        button.IconPlacement = IconPlacement.Left;
        var second = new TextBlock { Text = "2" };
        button.Icon = second;
        Settle(window);
        Assert.True(second.IsEffectivelyVisible);
        Assert.Null(first.GetVisualParent());

        button.Icon = null;
        Settle(window);
        Assert.Null(second.GetVisualParent());
        window.Close();
    }

    [AvaloniaFact]
    public void Button_icon_template_follows_the_icon_to_either_side()
    {
        var button = new KitButton
        {
            Content = "Save",
            Icon = "x",
            IconPlacement = IconPlacement.Right,
            IconTemplate = new FuncDataTemplate<string>((value, _) => new TextBlock { Text = "icon " + value }),
        };
        var window = Show(button);
        Assert.Single(button.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == "icon x");
        window.Close();
    }

    [AvaloniaFact]
    public void Button_group_builds_items_with_its_item_template()
    {
        var group = new ButtonGroup { ItemsSource = new[] { "a", "b" } };
        var window = Show(group);
        group.ItemTemplate = new FuncDataTemplate<string>((value, _) => new TextBlock { Text = "item " + value });
        Settle(window);
        var texts = group.GetVisualDescendants().OfType<TextBlock>().Select(text => text.Text).ToArray();
        Assert.Contains("item a", texts);
        Assert.Contains("item b", texts);
        window.Close();
    }

    [AvaloniaFact]
    public void Color_picker_shows_hex_text_assigned_after_load()
    {
        var picker = new ColorPicker();
        var window = Show(picker);
        picker.HexText = "#FF0000";
        Settle(window);
        Assert.Equal(Colors.Red, picker.Color);
        Assert.Equal("#FF0000", Part<Avalonia.Controls.TextBox>(picker, "PART_Hex").Text);
        window.Close();
    }

    [AvaloniaFact]
    public void Text_area_auto_size_gives_the_same_box_before_and_after_load()
    {
        var before = new TextArea { Text = "a", AutoSize = true, VerticalAlignment = VerticalAlignment.Top };
        var after = new TextArea { Text = "a", VerticalAlignment = VerticalAlignment.Top };
        var window = Show(new StackPanel { Children = { before, after } });
        after.AutoSize = true;
        Settle(window);
        Assert.Equal(before.Bounds.Height, after.Bounds.Height);
        Assert.Equal(Part<Border>(before, "PART_Field").Bounds.Height, Part<Border>(after, "PART_Field").Bounds.Height);
        window.Close();
    }

    private static CartesianChartBase NewChart(string name)
    {
        var chart = (CartesianChartBase)Activator.CreateInstance(typeof(ChartBase).Assembly.GetType("AvaloniaControls.Kit.Controls." + name)!)!;
        chart.Values = [2, 8, 5];
        chart.Height = 240;
        chart.PlotPadding = new Thickness(50);
        return chart;
    }

    /// <summary>Applying a change to a loaded chart must paint what the same chart paints when it starts out that way.</summary>
    private static void AssertSameBeforeAndAfterLoad(string chartName, Action<CartesianChartBase> change)
    {
        var early = NewChart(chartName);
        change(early);
        var earlyWindow = Show(early);
        var expected = Frame(earlyWindow);
        earlyWindow.Close();

        var late = NewChart(chartName);
        var lateWindow = Show(late);
        var original = Frame(lateWindow);
        change(late);
        var actual = Frame(lateWindow);
        lateWindow.Close();

        Assert.NotEqual(original, expected);
        Assert.Equal(expected, actual);
    }

    [AvaloniaTheory]
    [InlineData(nameof(BarChart))]
    [InlineData(nameof(LineChart))]
    [InlineData(nameof(AreaChart))]
    [InlineData(nameof(ScatterPlot))]
    [InlineData(nameof(Histogram))]
    [InlineData(nameof(BoxPlot))]
    [InlineData(nameof(ComposedChart))]
    public void Chart_axis_labels_can_be_turned_on_after_load(string chart) =>
        AssertSameBeforeAndAfterLoad(chart, target => target.ShowAxisLabels = true);

    [AvaloniaFact]
    public void Chart_value_axis_can_be_assigned_after_load() =>
        AssertSameBeforeAndAfterLoad(nameof(BarChart), chart =>
        {
            chart.ShowAxisLabels = true;
            chart.ValueAxis = new ChartAxis { TickCount = 3, Label = "Amount" };
        });

    [AvaloniaFact]
    public void Chart_category_labels_can_be_assigned_after_load() =>
        AssertSameBeforeAndAfterLoad(nameof(BarChart), chart =>
        {
            chart.ShowAxisLabels = true;
            chart.CategoryLabels = ["A", "B", "C"];
        });

    [AvaloniaFact]
    public void Composed_chart_stroke_thickness_can_be_changed_after_load() =>
        AssertSameBeforeAndAfterLoad(nameof(ComposedChart), chart => ((ComposedChart)chart).StrokeThickness = 9);

    [AvaloniaFact]
    public void Editing_a_value_axis_in_place_redraws_the_chart()
    {
        var axis = new ChartAxis { TickCount = 3 };
        var chart = NewChart(nameof(BarChart));
        chart.ShowAxisLabels = true;
        chart.ValueAxis = axis;
        var window = Show(chart);
        var before = Frame(window);
        axis.TickCount = 9;
        Assert.NotEqual(before, Frame(window));

        var replacement = new ChartAxis { TickCount = 3 };
        chart.ValueAxis = null;
        chart.ValueAxis = replacement;
        before = Frame(window);
        replacement.TickCount = 9;
        Assert.NotEqual(before, Frame(window));
        window.Close();
    }

    [AvaloniaFact]
    public void Charts_without_axes_do_not_offer_axis_settings()
    {
        foreach (var chart in new Type[] { typeof(PieChart), typeof(HeatMap) })
            foreach (var name in new[] { "ShowGridLines", "GridLineCount", "ValueAxis", "ShowAxisLabels", "EnableZoom", "ReferenceLines" })
                Assert.Null(chart.GetProperty(name));
        Assert.Null(typeof(PieChart).GetProperty("Minimum"));
        Assert.NotNull(typeof(HeatMap).GetProperty("Minimum"));
    }

    [AvaloniaFact]
    public void Heat_map_box_plot_and_bubble_map_report_the_value_under_the_pointer()
    {
        var heat = new HeatMap { Height = 100, Width = 200, PlotPadding = default, Cells = [new(0, 0, 1), new(1, 1, 7)], CategoryLabels = ["Mon", "Tue"] };
        var box = new BoxPlot { Height = 100, Width = 200, PlotPadding = default, Boxes = [new(0, 2, 5, 8, 10)] };
        var bubble = new BubbleMap { Height = 100, Width = 200, PlotPadding = default, Points = [new(0, 0, 3), new(10, 10, 9), new(5, 5, 4)] };
        foreach (var chart in new ChartBase[] { heat, box, bubble }) chart.MinHeight = 0;
        var window = Show(new StackPanel { Children = { heat, box, bubble } });

        Assert.True(heat.TryHitTest(new Point(190, 90), out var cell));
        Assert.Equal((7d, "2 · Tue"), (cell!.Value, cell.Label));
        Assert.False(heat.TryHitTest(new Point(190, 10), out _));
        Assert.True(box.TryHitTest(new Point(100, 50), out var median));
        Assert.Equal(5, median!.Value);
        Assert.True(bubble.TryHitTest(new Point(100, 50), out var middle));
        Assert.Equal(4, middle!.Value);
        window.Close();
    }

    public static TheoryData<string> CompositeFields => new()
    {
        nameof(Autocomplete), nameof(TreeSelect), nameof(DateRangeField), nameof(TimeRangeField), nameof(DateTimeRangeField),
    };

    [AvaloniaTheory]
    [MemberData(nameof(CompositeFields))]
    public void Composite_fields_show_errors_like_every_other_field(string name)
    {
        var type = typeof(Autocomplete).Assembly.GetType("AvaloniaControls.Kit.Controls." + name)!;
        var field = (Control)Activator.CreateInstance(type)!;
        var errorText = AvaloniaPropertyRegistry.Instance.FindRegistered(type, "ErrorText")!;
        var window = Show(field);
        Assert.DoesNotContain(":error", field.Classes);

        field.SetValue(errorText, "Pick one");
        Settle(window);
        Assert.Contains(":error", field.Classes);
        var message = field.GetVisualDescendants().OfType<TextBlock>().First(text => text.Text == "Pick one");
        Assert.True(field.TryFindResource("KitBrushDangerText", field.ActualThemeVariant, out var danger));
        Assert.Equal(((ISolidColorBrush)danger!).Color, ((ISolidColorBrush)message.Foreground!).Color);

        field.SetValue(errorText, null);
        Settle(window);
        Assert.DoesNotContain(":error", field.Classes);
        window.Close();
    }

    [AvaloniaFact]
    public void A_rejected_pick_does_not_hide_a_later_selected_value()
    {
        var time = new TimeField { MaxTime = TimeSpan.FromHours(10), SelectedTime = TimeSpan.FromHours(9) };
        var day = new DateTimeOffset(2026, 7, 5, 0, 0, 0, TimeSpan.Zero);
        var date = new DateTimeField { MaxDate = day.AddDays(2), SelectedDate = day };
        var window = Show(new StackPanel { Children = { time, date } });
        var timePicker = time.GetVisualDescendants().OfType<TimePicker>().First();
        var datePicker = date.GetVisualDescendants().OfType<DatePicker>().First();

        timePicker.SelectedTime = TimeSpan.FromHours(12);
        datePicker.SelectedDate = day.AddDays(9);
        Assert.Equal(TimeSpan.FromHours(9), timePicker.SelectedTime);
        Assert.Equal(day, datePicker.SelectedDate);
        Assert.Equal("The time is after the maximum.", time.SupportingText);
        Assert.Equal("The date is after the maximum.", date.SupportingText);

        time.SelectedTime = TimeSpan.FromHours(8);
        date.SelectedDate = day.AddDays(1);
        Assert.Equal(TimeSpan.FromHours(8), timePicker.SelectedTime);
        Assert.Equal(day.AddDays(1), datePicker.SelectedDate);
        Assert.Null(time.SupportingText);
        Assert.Null(date.SupportingText);
        window.Close();
    }

    [AvaloniaFact]
    public void A_radar_draws_its_axis_on_the_circle_and_does_not_zoom()
    {
        var radar = new RadarChart
        {
            Values = [5, 10, 10, 10], Minimum = 0, Maximum = 10, GridShape = RadarGridShape.Circle,
            ShowFill = false, ShowMarkers = false, ShowGridLines = false, ShowLabels = false,
        };
        var window = Show(new Border { Background = Brushes.White, Child = radar });
        Assert.True(radar.TryGetPoint(0, 0, out var five));
        Assert.True(radar.TryGetPoint(0, 1, out var right));
        Assert.True(radar.TryGetPoint(0, 3, out var left));
        var center = new Point((left.X + right.X) / 2, right.Y);
        var plain = Pixels(window);

        radar.EnableZoom = true;
        radar.SetView(.2, .5);
        Assert.True(radar.TryGetPoint(0, 0, out var zoomed));
        Assert.Equal(five, zoomed);
        Assert.Equal(plain, Pixels(window));

        radar.ShowAxisLabels = true;
        var labeled = Pixels(window);
        var changed = Enumerable.Range(0, plain.Length).Where(index => plain[index] != labeled[index]).ToArray();
        Assert.NotEmpty(changed);
        Assert.All(changed, index => Assert.InRange(index % 520 - center.X, -40, 40));
        radar.ShowAxisLabels = false;

        radar.ReferenceLines.Add(new ChartReferenceLine(5, Brush: Brushes.Lime));
        var ring = Pixels(window).Select((color, index) => (color, index))
            .Where(pixel => (pixel.color & 0xFF00) == 0xFF00 && (pixel.color & 0xFF) < 200).Select(pixel => new Point(pixel.index % 520 + .5, pixel.index / 520 + .5)).ToArray();
        Assert.True(ring.Length > 20);
        var radius = center.Y - five.Y;
        Assert.All(ring, point => Assert.InRange(Math.Sqrt(Math.Pow(point.X - center.X, 2) + Math.Pow(point.Y - center.Y, 2)), radius - 2, radius + 2));
        window.Close();
    }

    /// <summary>The frame as 24-bit colors, row by row. Red and blue may be swapped, depending on the platform.</summary>
    private static int[] Pixels(Window window)
    {
        Settle(window);
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        using var frame = window.CaptureRenderedFrame()!;
        using var buffer = frame.Lock();
        var pixels = new int[buffer.Size.Width * buffer.Size.Height];
        for (var y = 0; y < buffer.Size.Height; y++)
            System.Runtime.InteropServices.Marshal.Copy(buffer.Address + y * buffer.RowBytes, pixels, y * buffer.Size.Width, buffer.Size.Width);
        return Array.ConvertAll(pixels, pixel => pixel & 0xFFFFFF);
    }

    [AvaloniaFact]
    public void A_mapping_places_the_thumb_of_a_single_value_and_reads_the_pointer_back()
    {
        var slider = new AvaloniaControls.Kit.Controls.Slider { Minimum = 1, Maximum = 10000, Value = 100, Mapping = new LogarithmicSliderScale(), Width = 400, SmallChange = 1 };
        var window = Show(slider);
        var track = slider.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.Track>().First();
        Assert.Equal(track.Bounds.Width / 2, track.Thumb!.Bounds.Center.X, 1.0);

        var quarter = track.TranslatePoint(new Point(track.Thumb.Bounds.Width / 2 + (track.Bounds.Width - track.Thumb.Bounds.Width) * .75, track.Bounds.Height / 2), window)!.Value;
        window.MouseDown(quarter, Avalonia.Input.MouseButton.Left); window.MouseUp(quarter, Avalonia.Input.MouseButton.Left); Settle(window);
        Assert.InRange(slider.Value, 990, 1010);
        Assert.Equal(quarter.X, track.TranslatePoint(track.Thumb.Bounds.Center, window)!.Value.X, 1.0);

        slider.Mapping = null; Settle(window);
        Assert.InRange(track.Thumb.Bounds.X, 30, 45);
        window.Close();
    }

    [AvaloniaFact]
    public void Ticks_stand_at_the_marks_when_there_is_no_frequency()
    {
        var slider = new AvaloniaControls.Kit.Controls.Slider { Maximum = 10, ShowTicks = true, Marks = { new(0, "None"), new(4, "Some"), new(10, "All") } };
        var window = Show(slider);
        var bar = slider.GetVisualDescendants().OfType<TickBar>().First();
        Assert.Equal([0, .4, 1], bar.Ticks!);
        slider.TickFrequency = 5; Settle(window);
        Assert.Equal(5, bar.TickFrequency); Assert.Null(bar.Ticks);
        window.Close();
    }

    [AvaloniaFact]
    public void A_legend_shows_the_color_of_each_series()
    {
        var chart = new LineChart { Series = [new() { Label = "One", Values = [1, 2], Brush = Brushes.Crimson }, new() { Label = "Two", Values = [2, 1], Brush = Brushes.Teal }] };
        var legend = new ChartLegend { Chart = chart };
        var window = Show(new StackPanel { Children = { chart, legend } });
        Assert.Equal([Brushes.Crimson, Brushes.Teal], legend.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Rectangle>().Select(swatch => swatch.Fill));
        window.Close();
    }

    [AvaloniaFact]
    public void Buttons_inside_controls_use_the_kits_look()
    {
        var list = new PickList { ShowFilters = true, SourceItems = new List<object> { "a" }, TargetItems = new List<object> { "b" } };
        var date = new DateTimeField { IsClearable = true, SelectedDate = DateTimeOffset.Now };
        var window = Show(new StackPanel { Children = { list, date, new Tabs(), new TimeField { IsClearable = true } } });
        var bare = window.GetVisualDescendants().OfType<Avalonia.Controls.Button>().Where(button => button.GetType() == typeof(Avalonia.Controls.Button) && button.Theme is null).Select(button => button.Name);
        Assert.Empty(bare);
        window.Close();
    }

    [AvaloniaTheory]
    [InlineData("N0", "42")]
    [InlineData("{0:N0} km", "42 km")]
    public void A_progress_format_takes_a_specifier_or_a_whole_string(string format, string expected)
    {
        var progress = new Progress { Value = 42, Maximum = 100, ShowValue = true, ValueFormat = format };
        var window = Show(progress);
        Assert.Contains(expected, progress.GetVisualDescendants().OfType<TextBlock>().Select(text => text.Text));
        window.Close();
    }

    [AvaloniaFact]
    public void Tree_leaves_line_up_with_the_branches_beside_them()
    {
        var branch = new HierarchyNode("branch", "Branch"); branch.Children.Add(new HierarchyNode("child", "Child"));
        var model = new HierarchyModel { Roots = { branch, new HierarchyNode("leaf", "Leaf") } };
        var tree = new HierarchicalTree { Model = model, Height = 300 };
        var window = Show(tree);
        var labels = tree.GetVisualDescendants().OfType<KitButton>().Where(button => button.Content is "Branch" or "Leaf").Select(button => button.TranslatePoint(default, tree)!.Value.X).ToArray();
        Assert.Equal(2, labels.Length); Assert.Equal(labels[0], labels[1], 1.0);
        window.Close();
    }

    [AvaloniaFact]
    public void Tiles_have_no_list_dividers()
    {
        var view = new DataView { Layout = DataViewLayout.Tiles };
        var window = Show(view);
        var list = view.GetVisualDescendants().OfType<List>().First();
        Assert.False(list.ShowDividers);
        view.Layout = DataViewLayout.List;
        Assert.True(list.ShowDividers);
        window.Close();
    }

    [AvaloniaFact]
    public void The_calendar_picker_opens_in_the_kits_look()
    {
        var field = new DateTimeField { UseCalendar = true, SelectedDate = new DateTimeOffset(2026, 5, 14, 0, 0, 0, TimeSpan.Zero) };
        var window = Show(field);
        var picker = field.GetVisualDescendants().OfType<CalendarDatePicker>().Single();
        picker.IsDropDownOpen = true; Settle(window);
        var calendar = Assert.IsType<Avalonia.Controls.Calendar>(picker.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.Popup>().Single().Child);
        var days = calendar.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.CalendarDayButton>().ToArray();
        Assert.Equal(42, days.Length);
        Assert.All(days, day => Assert.Equal(new CornerRadius(20), day.CornerRadius));
        var selected = days.Single(day => day.Classes.Contains(":selected"));
        window.TryFindResource("KitBrushPrimary", window.ActualThemeVariant, out var primary);
        Assert.Same(primary, selected.Background);
        window.Close();
    }

    [AvaloniaFact]
    public void A_range_field_takes_no_room_for_messages_it_does_not_have()
    {
        var range = new DateRangeField();
        var window = Show(new StackPanel { Children = { range } });
        var before = range.Bounds.Height;
        Assert.True(range.End.Bounds.X - range.Start.Bounds.Right >= 12);
        range.ErrorText = "Pick two days."; Settle(window);
        Assert.True(range.Bounds.Height > before);
        range.ErrorText = null; Settle(window);
        Assert.Equal(before, range.Bounds.Height, 1.0);
        window.Close();
    }

    [AvaloniaFact]
    public void An_avatar_group_says_how_many_more_there_are()
    {
        var group = new AvatarGroup { MaxVisible = 2 };
        foreach (var initials in new[] { "AB", "CD", "EF", "GH", "IJ" }) group.Items.Add(new Avatar { Initials = initials, Diameter = 52 });
        var window = Show(group);
        var last = group.GetVisualDescendants().OfType<Avatar>().Last();
        Assert.Equal(52, last.Bounds.Width);
        Assert.Contains("+3", last.GetVisualDescendants().OfType<TextBlock>().Where(text => text.IsEffectivelyVisible).Select(text => text.Text));
        window.Close();
    }

    [AvaloniaFact]
    public void An_accordion_opens_the_index_it_was_given_before_its_panels()
    {
        var accordion = new Accordion { ExpandedIndex = 1 };
        foreach (var header in new[] { "One", "Two", "Three" }) accordion.Items.Add(new AccordionItem { Header = header, Content = header });
        var window = Show(accordion);
        Assert.Equal(1, accordion.ExpandedIndex);
        Assert.Equal([false, true, false], accordion.Items.Cast<AccordionItem>().Select(item => item.IsExpanded));

        var bound = new Accordion { ExpandedIndex = 1, ItemsSource = new[] { "One", "Two" } };
        window.Content = bound; Settle(window);
        Assert.Equal(1, bound.ExpandedIndex);
        window.Close();
    }

    [AvaloniaFact]
    public void A_badge_given_to_a_decorator_keeps_its_own_look()
    {
        var badge = new Badge { Count = 3, Variant = BadgeVariant.Primary };
        var decorator = new BadgeDecorator { ChildContent = "Inbox", BadgeContent = badge };
        var window = Show(decorator);
        Assert.Same(badge, Assert.Single(decorator.GetVisualDescendants().OfType<Badge>()));
        decorator.BadgeContent = "9"; Settle(window);
        Assert.NotSame(badge, Assert.Single(decorator.GetVisualDescendants().OfType<Badge>()));
        window.Close();
    }

    [AvaloniaFact]
    public void A_list_item_starts_where_its_padding_says()
    {
        var item = new ListItem { Content = new Border { Name = "Mark" }, Padding = new Thickness(0) };
        var window = Show(item);
        var mark = item.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "Mark");
        Assert.Equal(0, mark.TranslatePoint(default, item)!.Value.X);
        Assert.Equal(item.Bounds.Width, mark.Bounds.Width);
        window.Close();
    }

    [AvaloniaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Status_text_can_be_read_on_its_tint(string theme)
    {
        var window = Show(new Border()); var variant = theme == "Dark" ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light;
        double Light(string key)
        {
            Assert.True(window.TryFindResource(key, variant, out var found)); var color = Assert.IsAssignableFrom<ISolidColorBrush>(found).Color;
            static double Part(byte value) { var x = value / 255d; return x <= .03928 ? x / 12.92 : Math.Pow((x + .055) / 1.055, 2.4); }
            return .2126 * Part(color.R) + .7152 * Part(color.G) + .0722 * Part(color.B);
        }
        foreach (var status in new[] { "Success", "Warning", "Danger", "Primary" })
        {
            var (text, tint) = (Light($"KitBrush{status}Text"), Light($"KitBrush{status}Subtle"));
            var contrast = (Math.Max(text, tint) + .05) / (Math.Min(text, tint) + .05);
            Assert.True(contrast >= 4.5, $"{status} text on its tint is {contrast:0.0} to 1 in {theme}.");
        }
        window.Close();
    }

    [AvaloniaFact]
    public void A_color_picker_offers_the_palette_it_is_given()
    {
        var picker = new ColorPicker { Palette = [Colors.Teal, Colors.Coral] };
        var window = Show(picker);
        var palette = picker.GetVisualDescendants().OfType<ColorPalette>().Single();
        Assert.Equal([Colors.Teal, Colors.Coral], palette.Items.OfType<Color>());
        picker.Palette = [Colors.Navy]; Settle(window);
        Assert.Equal([Colors.Navy], palette.Items.OfType<Color>());
        window.Close();
        Assert.Equal(ColorPalette.DefaultColors, new ColorPalette().Items.OfType<Color>());
    }

    [AvaloniaTheory]
    [InlineData(Orientation.Horizontal, 5)]
    [InlineData(Orientation.Horizontal, 1234567)]
    [InlineData(Orientation.Vertical, 5)]
    [InlineData(Orientation.Vertical, 1234567)]
    public void The_value_bubble_stays_off_the_thumb(Orientation orientation, double value)
    {
        var slider = new AvaloniaControls.Kit.Controls.Slider { Orientation = orientation, Maximum = value * 2, Value = value, ValueLabelMode = SliderValueLabelMode.Always, Width = 300, Height = 300 };
        var window = Show(slider);
        var bubble = Part<Border>(slider, orientation == Orientation.Horizontal ? "Bubble" : "VerticalBubble");
        var thumb = Part<Avalonia.Controls.Primitives.Thumb>(slider, "PART_Thumb");
        Rect In(Control control) => new(control.TranslatePoint(default, slider)!.Value, control.Bounds.Size);
        var (over, under) = (In(bubble), In(thumb)); var text = In((Control)bubble.Child!);
        Assert.False(over.Intersects(under), $"Bubble {over} covers thumb {under}.");
        if (orientation == Orientation.Horizontal) { Assert.True(over.Top >= 0, $"Bubble {over} leaves the slider."); Assert.Equal(under.Center.X, over.Center.X, 1.0); }
        else Assert.Equal(under.Center.Y, over.Center.Y, 1.0);
        Assert.Equal(over.Center.X, text.Center.X, 1.0);
        window.Close();
    }

    [AvaloniaFact]
    public void A_loading_button_with_only_loading_text_keeps_its_padding()
    {
        var button = new KitButton { IsLoading = true, LoadingText = "Drying" };
        var window = Show(button);
        var text = Part<TextBlock>(button, "PART_LoadingText");
        Assert.True(button.Padding.Left > 0);
        Assert.True(text.TranslatePoint(new Point(text.Bounds.Width, 0), button)!.Value.X <= button.Bounds.Width - button.Padding.Right + .5);
        button.LoadingText = null; Settle(window);
        Assert.Equal(button.Bounds.Height, button.Bounds.Width);
        window.Close();
    }

    [AvaloniaFact]
    public void Dark_ink_on_the_accent_does_not_reach_the_danger_and_success_fills()
    {
        var button = new KitButton { Content = "Delete", Variant = ButtonVariant.Danger };
        var badge = new Badge { Count = 3 }; var primary = new Badge { Count = 3, Variant = BadgeVariant.Primary };
        var panel = new StackPanel { Children = { button, badge, primary } };
        panel.Resources["KitBrushForegroundOnAccent"] = Brushes.Black;
        var window = Show(panel);
        Color Ink(Avalonia.Controls.Primitives.TemplatedControl control) => ((ISolidColorBrush)control.Foreground!).Color;
        Assert.Equal(Colors.White, Ink(button));
        Assert.Equal(Colors.White, Ink(badge));
        Assert.Equal(Colors.Black, Ink(primary));
        window.Close();
    }

    public static TheoryData<string> Policed => ["bottom", "segments", "tabs"];

    [AvaloniaTheory]
    [MemberData(nameof(Policed))]
    public void A_selection_policy_stops_taps_as_well_as_methods(string kind)
    {
        Avalonia.Controls.Primitives.SelectingItemsControl owner = kind switch
        {
            "bottom" => new BottomNavigation { CanSelectIndex = index => index != 1, Items = { new BottomNavigationItem { Label = "One" }, new BottomNavigationItem { Label = "Two" }, new BottomNavigationItem { Label = "Three" } } },
            "segments" => new SegmentedControl { CanSelectIndex = index => index != 1, Items = { "One", "Two", "Three" } },
            _ => new Tabs { CanSelectIndex = index => index != 1, Items = { new Tab { Header = "One" }, new Tab { Header = "Two" }, new Tab { Header = "Three" } } },
        };
        owner.SelectedIndex = 0;
        var window = Show(owner); var tapped = 0;
        void Tap(int index)
        {
            var item = owner.ContainerFromIndex(index)!; var at = item.TranslatePoint(new Point(item.Bounds.Width / 2, item.Bounds.Height / 2), window)!.Value;
            window.MouseDown(at, Avalonia.Input.MouseButton.Left); window.MouseUp(at, Avalonia.Input.MouseButton.Left); Settle(window);
        }
        owner.ContainerFromIndex(1)!.AddHandler(Avalonia.Input.InputElement.TappedEvent, (_, _) => tapped++);
        Tap(1);
        Assert.Equal(0, owner.SelectedIndex);
        Assert.Equal(1, tapped);
        Tap(2);
        Assert.Equal(2, owner.SelectedIndex);
        window.KeyPress(Avalonia.Input.Key.Left, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.ArrowLeft, null); Settle(window);
        Assert.Equal(0, owner.SelectedIndex);
        window.Close();
    }

    [AvaloniaFact]
    public void A_popover_has_the_kit_surface()
    {
        var target = new KitButton { Content = "Open" }; var body = new TextBlock { Text = "Inside" };
        var window = Show(target); var popover = new Popover { Content = body };
        popover.OpenFor(target); Settle(window);
        var surface = body.GetVisualAncestors().OfType<PopoverPresenter>().Single();
        Assert.True(window.TryFindResource("KitBrushPopupBackground", window.ActualThemeVariant, out var expected));
        Assert.Equal(expected, surface.Background);
        Assert.True(body.TranslatePoint(default, surface)!.Value.X >= surface.Padding.Left);
        popover.Hide(); window.Close();
    }

    [AvaloniaFact]
    public void A_field_without_a_label_or_help_is_only_the_field()
    {
        var plain = new TextField { VerticalAlignment = VerticalAlignment.Top };
        var window = Show(plain);
        Assert.Equal(Part<Border>(plain, "PART_Field").Bounds.Height, plain.Bounds.Height);
        plain.HelperText = "Help"; Settle(window);
        Assert.True(plain.Bounds.Height > Part<Border>(plain, "PART_Field").Bounds.Height + 6);
        window.Close();
    }

    // Takes the width it is offered, as a form does, which a plain border does not ask for.
    private sealed class Greedy : Border { protected override Size MeasureOverride(Size available) => new(double.IsInfinity(available.Width) ? 100 : available.Width, 900); }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_dialog_scrolls_beside_its_content_not_over_it(bool greedy)
    {
        var body = greedy ? new Greedy() : new Border { Height = 900 };
        var dialog = new Dialog { Title = "Long", Content = body };
        var window = Show(dialog); dialog.Open(); Settle(window);
        var bar = dialog.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ScrollBar>().Single(bar => bar.Orientation == Orientation.Vertical && bar.IsVisible);
        Assert.True(body.TranslatePoint(new Point(body.Bounds.Width, 0), dialog)!.Value.X <= bar.TranslatePoint(default, dialog)!.Value.X);
        var surface = Part<Border>(dialog, "PART_Surface");
        Assert.Equal(dialog.Padding.Left, body.TranslatePoint(default, surface)!.Value.X);
        Assert.Equal(dialog.Padding.Right, surface.Bounds.Width - body.TranslatePoint(new Point(body.Bounds.Width, 0), surface)!.Value.X, 1.0);
        window.Close();
    }

    [AvaloniaFact]
    public void Autocomplete_never_asks_for_the_label_of_nothing()
    {
        var box = new Autocomplete { ItemsSource = new object[] { "Snail", "Swan", "Gull" }, ItemLabelSelector = item => ((string)item).ToUpperInvariant(), ItemGroupSelector = item => ((string)item)[..1], OpenOnFocus = true };
        var window = Show(box);
        var input = box.GetVisualDescendants().OfType<TextField>().First();
        input.Focus(); Settle(window);
        foreach (var text in new[] { "sn", "gu", "zzz", "s", "" }) { box.QueryText = text; Settle(window); }
        window.Close();
        // What a recycled row does: its content is cleared before its template is.
        var results = (Avalonia.Controls.ItemsControl)typeof(Autocomplete).GetField("_results", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(box)!;
        Assert.Null(results.ItemTemplate!.Build(null));
    }

    [Fact]
    public void A_summary_names_the_field_only_when_the_message_does_not()
    {
        Assert.Null(new AvaloniaControls.Kit.Validation.ValidationError("Weather", "Weather is required.", null!).Lead);
        Assert.Equal("Client: ", new AvaloniaControls.Kit.Validation.ValidationError("Client", "Choose somebody.", null!).Lead);
    }

    [AvaloniaTheory]
    [InlineData(300, 300)]
    [InlineData(9000, 520)]
    public void A_sheet_is_no_wider_than_it_is_told(double limit, double expected)
    {
        var sheet = new Sheet { SurfaceMaxWidth = limit, Content = new Border { Height = 100 } };
        var window = Show(sheet); sheet.Open(); Settle(window);
        var panel = Part<Border>(sheet, "PART_Panel");
        Assert.Equal(expected, panel.Bounds.Width);
        Assert.Equal(window.ClientSize.Width / 2, panel.Bounds.Center.X);
        window.Close();
    }

    [AvaloniaFact]
    public void The_symbol_font_ships_with_every_symbol_the_kit_types()
    {
        Assert.True(Avalonia.Media.FontManager.Current.TryGetGlyphTypeface(new Avalonia.Media.Typeface(Primitives.KitSymbols.Font), out var face));
        Assert.Equal("Kit Symbols", face!.FamilyName);
        foreach (var symbol in "‹›«»⌃⌄↑↓↔↕✓●…▶⏸") Assert.True(face.TryGetGlyph(symbol, out _), $"No glyph for {symbol}");
    }

    [AvaloniaFact]
    public void A_masked_code_uses_the_symbol_font_and_a_shown_one_the_text_font()
    {
        var field = new OtpField { Text = "12" };
        var window = Show(field);
        Avalonia.Media.FontFamily First() => field.GetVisualDescendants().OfType<Avalonia.Controls.TextBlock>().First(t => t.Text is { Length: 1 }).FontFamily;
        Assert.Equal(field.FontFamily, First());
        field.IsMasked = true; Settle(window);
        Assert.Equal(Primitives.KitSymbols.Font, First());
        window.Close();
    }

    [AvaloniaFact]
    public void The_time_wheel_wears_the_kit_theme()
    {
        var field = new TimeField { UseDigitalList = false, SelectedTime = new TimeSpan(9, 30, 0) };
        var window = Show(field);
        Part<Avalonia.Controls.Button>(field.GetVisualDescendants().OfType<Avalonia.Controls.TimePicker>().First(), "PART_FlyoutButton").RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Settle(window);
        var picker = field.GetVisualDescendants().OfType<Avalonia.Controls.TimePicker>().First();
        var popup = picker.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.Popup>().First();
        var wheel = popup.Child!.GetSelfAndVisualDescendants().OfType<Avalonia.Controls.TimePickerPresenter>().First();
        Assert.Equal(window.FindResource(window.ActualThemeVariant, "KitBrushPopupBackground"), wheel.Background);
        var band = wheel.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Rectangle>().First(r => r.Name == "HighlightRect");
        Assert.Equal(window.FindResource(window.ActualThemeVariant, "KitBrushPrimarySubtle"), band.Fill);
        var chosen = wheel.GetVisualDescendants().OfType<Avalonia.Controls.ListBoxItem>().Where(i => i.IsSelected).ToList();
        Assert.NotEmpty(chosen);
        Assert.All(chosen, i => Assert.Equal(Avalonia.Media.Colors.Transparent, ((Avalonia.Media.ISolidColorBrush)i.GetVisualDescendants().OfType<Avalonia.Controls.Presenters.ContentPresenter>().First().Background!).Color));
        window.Close();
    }

    [Theory]
    [InlineData(30, 60, 1)]
    [InlineData(30, 33, 1)]
    [InlineData(30, 25, 2)]
    [InlineData(30, 10, 4)]
    [InlineData(30, 0, 1)]
    public void Category_labels_are_thinned_before_they_touch(double widest, double spacing, int step) =>
        Assert.Equal(step, typeof(CartesianChartBase).GetMethod("LabelStep", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!.Invoke(null, [widest, spacing]));

    public static TheoryData<string> SelectingControls() => ["SegmentedControl", "BottomNavigation", "Tabs", "Steps", "ColorPalette", "Dropdown", "Calendar", "Carousel", "Timeline"];

    [AvaloniaTheory]
    [MemberData(nameof(SelectingControls))]
    public void A_selection_below_the_fold_does_not_scroll_the_page_to_itself(string name)
    {
        Avalonia.Controls.Control control = name switch
        {
            "SegmentedControl" => new SegmentedControl { Items = { new SegmentedControlItem { Content = "A" }, new SegmentedControlItem { Content = "B" } }, SelectedIndex = 1 },
            "BottomNavigation" => new BottomNavigation { Items = { new BottomNavigationItem { Label = "A" }, new BottomNavigationItem { Label = "B" } }, SelectedIndex = 1 },
            "Tabs" => new Tabs { Items = { new Tab { Header = "A", Content = "a" }, new Tab { Header = "B", Content = "b" } }, SelectedIndex = 1 },
            "Steps" => new Steps { IsLinear = false, Items = { new StepItem { Header = "A", Content = "a" }, new StepItem { Header = "B", Content = "b" } }, SelectedIndex = 1 },
            "ColorPalette" => new ColorPalette { SelectedIndex = 2 },
            "Dropdown" => new Dropdown { ItemsSource = new[] { "A", "B" }, SelectedIndex = 1 },
            "Calendar" => new AvaloniaControls.Kit.Controls.Calendar { SelectedDate = DateTime.Today },
            "Carousel" => new AvaloniaControls.Kit.Controls.Carousel { Height = 100, Items = { "A", "B" }, SelectedIndex = 1 },
            _ => new Timeline(),
        };
        var page = new Avalonia.Controls.ScrollViewer { Content = new Avalonia.Controls.StackPanel { Children = { new Border { Height = 3000 }, control, new Border { Height = 3000 } } } };
        var window = Show(page);
        Settle(window); Settle(window);
        Assert.Equal(0, page.Offset.Y);
        if (control is Avalonia.Controls.Primitives.SelectingItemsControl { ItemCount: > 1 } selecting) { selecting.SelectedIndex = 0; Settle(window); Settle(window); }
        Assert.Equal(0, page.Offset.Y);
        window.Close();
    }

    [AvaloniaFact]
    public void Tabs_scroll_their_own_strip_to_the_selected_header()
    {
        var tabs = new Tabs { IsFitted = false, Width = 260 };
        for (var i = 0; i < 12; i++) tabs.Items.Add(new Tab { Header = "Heading " + i, Content = "" + i });
        var window = Show(tabs);
        var strip = Part<Avalonia.Controls.ScrollViewer>(tabs, "PART_HeaderScroll");
        void Check(int index)
        {
            tabs.SelectedIndex = index; Settle(window); Settle(window);
            var header = tabs.ContainerFromIndex(index)!; var left = header.TranslatePoint(default, strip)!.Value.X;
            Assert.InRange(left, -0.5, strip.Bounds.Width - header.Bounds.Width + 0.5);
        }
        Check(9); Check(3); Check(11); Check(0);
        window.Close();
    }

    [AvaloniaFact]
    public void A_time_list_never_asks_for_the_label_of_nothing()
    {
        var field = new TimeField { UseDigitalList = true };
        var window = Show(field);
        var list = field.GetVisualDescendants().OfType<Avalonia.Controls.ListBox>().First(l => l.Name == "PART_Digital");
        list.ItemTemplate!.Build(null);
        // Replacing the choices recycles rows, which is where it happens in an app.
        field.MinuteIncrement = 15; Settle(window); field.MinuteIncrement = 30; Settle(window);
        window.Close();
    }

    [AvaloniaTheory]
    [InlineData("skeleton")]
    [InlineData("ring")]
    [InlineData("bar")]
    public void Waiting_animations_really_move(string kind)
    {
        Control control = kind switch
        {
            "skeleton" => new AvaloniaControls.Kit.Primitives.Skeleton { Width = 300, Height = 60, IsAnimated = true },
            "ring" => new Progress { Variant = ProgressVariant.Circular, IsIndeterminate = true },
            _ => new Progress { IsIndeterminate = true, Width = 300 },
        };
        var window = Show(control);
        var frames = new HashSet<string>();
        for (var index = 0; index < 8; index++)
        {
            Thread.Sleep(90);
            frames.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Frame(window))));
        }

        Assert.True(frames.Count > 3, $"Only {frames.Count} different frames were drawn.");
    }

    [AvaloniaFact]
    public void A_tap_straight_after_the_pointer_arrives_still_rates()
    {
        var rating = new Rating { Value = 3 };
        var window = Show(rating);
        var stars = Part<StackPanel>(rating, "PART_Stars");
        var fourth = stars.Children[3];
        var point = fourth.TranslatePoint(new Point(fourth.Bounds.Width * .8, fourth.Bounds.Height / 2), window)!.Value;

        window.MouseMove(point);
        window.MouseDown(point, Avalonia.Input.MouseButton.Left);
        window.MouseUp(point, Avalonia.Input.MouseButton.Left);
        Assert.Equal(4, rating.Value);

        rating.ToggleOnClick = true;
        rating.AllowClear = true;
        window.MouseDown(point, Avalonia.Input.MouseButton.Left);
        window.MouseUp(point, Avalonia.Input.MouseButton.Left);
        Assert.Equal(0, rating.Value);
    }

    [AvaloniaTheory]
    [InlineData("CheckBox")]
    [InlineData("RadioButton")]
    [InlineData("Rating")]
    [InlineData("Dial")]
    [InlineData("Slider")]
    public void The_space_between_the_drawn_parts_takes_the_pointer(string kind)
    {
        Control control = kind switch
        {
            "CheckBox" => new AvaloniaControls.Kit.Controls.CheckBox { Content = "Remember me", MinHeight = 40 },
            "RadioButton" => new AvaloniaControls.Kit.Controls.RadioButton { Content = "Daily", MinHeight = 40 },
            "Rating" => new Rating { Value = 3 },
            "Dial" => new Dial { Value = 30 },
            _ => new AvaloniaControls.Kit.Controls.Slider { Value = 30, Width = 240 },
        };
        control.HorizontalAlignment = HorizontalAlignment.Left;
        control.VerticalAlignment = VerticalAlignment.Top;
        var window = Show(control);

        Frame(window); // hit testing goes by the last frame drawn
        for (var y = 2.5; y < control.Bounds.Height - 2; y += 4)
        for (var x = 2.5; x < control.Bounds.Width - 2; x += 4)
        {
            var point = control.TranslatePoint(new Point(x, y), window)!.Value;
            Assert.True(window.InputHitTest(point) is Visual hit && hit.GetSelfAndVisualAncestors().Contains(control), $"Nothing at {x}, {y}.");
        }
    }

    [AvaloniaFact]
    public void A_tooltip_describes_its_target_as_it_changes()
    {
        var target = new KitButton { Content = "Save" };
        var tip = new Tooltip { Content = "Saves the file" };
        tip.AttachTo(target);
        Show(target);
        Assert.Equal("Saves the file", Avalonia.Automation.AutomationProperties.GetHelpText(target));

        tip.AccessibleDescription = "Saves the file and closes the window";
        Assert.Equal("Saves the file and closes the window", Avalonia.Automation.AutomationProperties.GetHelpText(target));

        tip.Detach();
        Assert.True(string.IsNullOrEmpty(Avalonia.Automation.AutomationProperties.GetHelpText(target)));
    }

    [AvaloniaFact]
    public void Pressing_a_target_does_not_open_its_tooltip_but_tabbing_to_it_does()
    {
        var target = new KitButton { Content = "Save" };
        var tip = new Tooltip { Content = "Saves the file" };
        tip.AttachTo(target, showDelay: 5000);
        var other = new KitButton { Content = "Cancel" };
        var window = Show(new StackPanel { Children = { target, other } });
        var middle = target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window)!.Value;

        window.MouseDown(middle, Avalonia.Input.MouseButton.Left);
        window.MouseUp(middle, Avalonia.Input.MouseButton.Left);
        Assert.True(target.IsFocused);
        Assert.False(Avalonia.Controls.ToolTip.GetIsOpen(target));

        other.Focus();
        target.Focus(Avalonia.Input.NavigationMethod.Tab);
        Assert.True(Avalonia.Controls.ToolTip.GetIsOpen(target));
    }

    [AvaloniaFact]
    public void A_series_with_its_own_axis_does_not_flatten_the_others()
    {
        var visits = new ChartSeries { Label = "Visits", Values = [1000, 4000, 2500], Axis = new ChartAxis { LabelFormatter = value => value + " visits" } };
        var rate = new ChartSeries { Label = "Rate", Values = [0.02, 0.05, 0.03] };
        var chart = new ComposedChart { Series = [visits, rate], Width = 400, Height = 240 };
        Show(chart);

        Assert.Equal(0.05, chart.GetValueRange().Maximum, 3);
        var items = chart.GetAccessibleData();
        Assert.Equal(items.Single(item => item.Value == 4000).Position.Y, items.Single(item => item.Value == 0.05).Position.Y, 3);
        chart.Highlight("0", 1);
        Assert.Contains("4000 visits", Avalonia.Automation.AutomationProperties.GetHelpText(chart));
    }

    [AvaloniaFact]
    public void A_scatter_plot_scales_to_its_points()
    {
        var chart = new ScatterPlot { Points = [new ChartPoint(1, 300), new ChartPoint(2, 800)], Width = 400, Height = 240 };
        Show(chart);
        var items = chart.GetAccessibleData();
        Assert.Equal(2, items.Count);
        Assert.NotEqual(items[0].Position.Y, items[1].Position.Y);
        Assert.True(chart.TryHitTest(items[0].Position, out _));
    }

    [AvaloniaFact]
    public void A_single_choice_tree_marks_the_chosen_node()
    {
        var model = new HierarchyModel();
        model.Roots.Add(new HierarchyNode("a", "Alpha"));
        model.Roots.Add(new HierarchyNode("b", "Beta"));
        var tree = new HierarchicalTree { Model = model };
        var window = Show(tree);
        FontWeight Weight(string label) => tree.GetVisualDescendants().OfType<KitButton>().Single(button => button.Content as string == label).FontWeight;

        model.Select(model.Roots[1]);
        Settle(window);
        Assert.Equal(FontWeight.SemiBold, Weight("Beta"));
        Assert.Equal(FontWeight.Normal, Weight("Alpha"));
    }

    [AvaloniaFact]
    public void A_text_area_grows_between_its_smallest_and_largest_number_of_rows()
    {
        double HeightOf(int lines)
        {
            var area = new TextArea { AutoSize = true, MinRows = 2, MaxRows = 4, Width = 300, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
            Show(area);
            area.Text = string.Join("\n", Enumerable.Repeat("line", lines));
            Settle((Window)TopLevel.GetTopLevel(area)!);
            return area.Bounds.Height;
        }

        Assert.Equal(HeightOf(1), HeightOf(2), 1);
        Assert.True(HeightOf(4) > HeightOf(2) + 20);
        Assert.Equal(HeightOf(4), HeightOf(9), 1);
    }

    [AvaloniaFact]
    public void A_time_field_rewrites_its_text_when_the_clock_changes()
    {
        var field = new TimeField { SelectedTime = new TimeSpan(15, 30, 0), Is24Hour = false };
        var window = Show(field);
        string Text() => string.Join(" ", field.GetVisualDescendants().OfType<TextBlock>().Select(block => block.Text).Concat(field.GetVisualDescendants().OfType<Avalonia.Controls.TextBox>().Select(box => box.Text)));
        Assert.DoesNotContain("15", Text());

        field.Is24Hour = true;
        Settle(window);
        Assert.Contains("15", Text());
    }

    [AvaloniaFact]
    public void Steps_can_start_part_way_through_a_linear_task()
    {
        var steps = new Steps { IsLinear = true, Items = { new StepItem { Header = "One" }, new StepItem { Header = "Two" }, new StepItem { Header = "Three" } }, SelectedIndex = 2 };
        Show(steps);
        Assert.Equal(2, steps.SelectedIndex);
    }

    [AvaloniaFact]
    public void An_optional_or_skipped_step_says_so()
    {
        var step = new StepItem { Header = "Address", IsOptional = true };
        var window = Show(new Steps { Items = { new StepItem { Header = "Name" }, step } });
        bool Says(string text) => step.GetVisualDescendants().OfType<TextBlock>().Any(block => block.IsEffectivelyVisible && block.Text == text);
        Assert.True(Says("Optional"));

        step.IsSkipped = true;
        Settle(window);
        Assert.True(Says("Skipped"));
    }

    [AvaloniaFact]
    public void A_row_keeps_the_divider_it_was_given()
    {
        var own = new ListItem { Content = "No line", HasDivider = false };
        Show(new AvaloniaControls.Kit.Controls.List { ShowDividers = true, Items = { own, new ListItem { Content = "Line" }, new ListItem { Content = "Last" } } });
        Assert.False(own.HasDivider);
    }

    [AvaloniaFact]
    public void An_elevated_app_bar_casts_a_shadow_below_itself()
    {
        var bar = new TopAppBar { Content = "Inbox", VerticalAlignment = VerticalAlignment.Top };
        var window = Show(bar);
        var flat = Frame(window);
        bar.IsElevated = true;
        Assert.NotEqual(flat, Frame(window));
        Assert.False(bar.ClipToBounds);
    }

    [AvaloniaFact]
    public void Pasting_text_a_cell_refuses_is_reported()
    {
        var grid = new AvaloniaControls.Kit.Controls.DataGrid { CanUserEdit = true, Height = 200, ItemsSource = new[] { new[] { "Ada" } } };
        grid.Columns.Add(new AvaloniaControls.Kit.Controls.DataGridColumn { Header = "Name", ValueSelector = row => ((string[])row)[0], ValueSetter = (row, value) => ((string[])row)[0] = (string)value!, IsReadOnly = false, PasteParser = _ => throw new FormatException("Not a name") });
        Show(grid);
        grid.SetActiveCell(0, 0);
        Assert.Equal("Not a name", grid.PasteCells("123"));
        Assert.Equal("Not a name", grid.LastClipboardError);
    }

    [AvaloniaTheory]
    [InlineData("Slider")]
    [InlineData("TimeField")]
    [InlineData("DateTimeField")]
    [InlineData("StepItem")]
    [InlineData("AccordionItem")]
    public void Foreground_reaches_the_text_of_the_control(string kind)
    {
        var brush = new SolidColorBrush(Colors.Lime);
        Avalonia.Controls.Primitives.TemplatedControl control = kind switch
        {
            "Slider" => new AvaloniaControls.Kit.Controls.Slider { Value = 30, Label = "Volume", ShowValue = true },
            "TimeField" => new TimeField { SelectedTime = new TimeSpan(9, 30, 0) },
            "DateTimeField" => new DateTimeField { SelectedDate = new DateTimeOffset(2026, 3, 9, 0, 0, 0, TimeSpan.Zero) },
            "StepItem" => new StepItem { Header = "Address" },
            _ => new AccordionItem { Header = "Delivery" },
        };
        control.Foreground = brush;
        Show(control is StepItem step ? new Steps { Items = { step } } : control);
        Assert.Contains(control.GetVisualDescendants().OfType<TextBlock>(), block => block.IsEffectivelyVisible && !string.IsNullOrEmpty(block.Text) && ReferenceEquals(block.Foreground, brush));
    }

    /// <summary>An ordinary binding or a selector finds an attached property only through the type that owns it.</summary>
    [AvaloniaFact]
    public void Validation_state_can_be_bound_by_name()
    {
        System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(AvaloniaControls.Kit.Validation.Validation).TypeHandle);
        foreach (var name in new[] { "Error", "IsValidating", "IsTouched", "IsDirty", "IsValid", "Mode", "Name", "Rule" })
            Assert.NotNull(AvaloniaPropertyRegistry.Instance.FindRegistered(typeof(TextField), name) ?? AvaloniaPropertyRegistry.Instance.GetRegisteredAttached(typeof(TextField)).FirstOrDefault(p => p.Name == name && p.OwnerType == typeof(AvaloniaControls.Kit.Validation.Validation)));
        Assert.All(new AvaloniaProperty[] { AvaloniaControls.Kit.Validation.Validation.IsTouchedProperty, AvaloniaControls.Kit.Validation.Validation.ErrorProperty, AvaloniaControls.Kit.Validation.Validation.ModeProperty },
            property => Assert.Equal(typeof(AvaloniaControls.Kit.Validation.Validation), property.OwnerType));
    }

    [AvaloniaFact]
    public void Buttons_in_a_group_meet_without_a_double_line_and_stack_to_one_width()
    {
        var group = new ButtonGroup { Items = { "Raise", "Set aside" }, HorizontalAlignment = HorizontalAlignment.Left };
        var window = Show(group);
        KitButton[] Buttons() => group.GetVisualDescendants().OfType<KitButton>().ToArray();
        Assert.Equal(Buttons()[0].Bounds.Right - 1, Buttons()[1].Bounds.Left, 1);

        group.Variant = ButtonVariant.Tonal;
        Settle(window);
        Assert.Equal(Buttons()[0].Bounds.Right, Buttons()[1].Bounds.Left, 1);

        group.Orientation = Orientation.Vertical;
        Settle(window);
        Assert.Equal(Buttons()[0].Bounds.Width, Buttons()[1].Bounds.Width, 1);
    }

    /// <summary>Charts and MeterGroup asked for a color the theme did not define, so it never followed the theme.</summary>
    [AvaloniaFact]
    public void The_theme_defines_every_brush_the_charts_ask_for()
    {
        foreach (var theme in new[] { Avalonia.Styling.ThemeVariant.Light, Avalonia.Styling.ThemeVariant.Dark })
            foreach (var key in new[] { "KitBrushPrimary", "KitBrushSuccess", "KitBrushWarning", "KitBrushDanger", "KitBrushInfo" })
                Assert.True(Application.Current!.TryGetResource(key, theme, out var brush) && brush is IBrush, key);
    }

    /// <summary>The empty icon column kept its gap, so a title without an icon sat further in than the text below it.</summary>
    [AvaloniaFact]
    public void Parts_that_are_not_there_leave_no_gap()
    {
        var card = new Card { Title = "Order", Content = new TextBlock { Text = "Three items" }, HorizontalAlignment = HorizontalAlignment.Left };
        var window = Show(card);
        double Left(string text) => card.GetVisualDescendants().OfType<TextBlock>().First(block => block.Text == text).TranslatePoint(default, card)!.Value.X;
        Assert.Equal(Left("Three items"), Left("Order"), 1);
        card.Icon = new Border { Width = 20, Height = 20 };
        Settle(window);
        Assert.Equal(Left("Three items") + 32, Left("Order"), 1);

        var row = new StackPanel { Orientation = Orientation.Horizontal, Children = { new AvaloniaControls.Kit.Controls.CheckBox(), new AvaloniaControls.Kit.Controls.RadioButton(), new Switch() } };
        Show(row);
        Assert.Equal(new[] { 18d, 18d, 44d }, row.Children.Select(child => child.GetVisualDescendants().OfType<Avalonia.Controls.Grid>().First().DesiredSize.Width));
    }

    [AvaloniaFact]
    public void Children_written_in_markup_are_the_items_of_a_group()
    {
        var root = (StackPanel)Avalonia.Markup.Xaml.AvaloniaRuntimeXamlLoader.Parse("""
            <StackPanel xmlns="https://github.com/avaloniaui" xmlns:kit="https://schemas.avaloniacontrols.dev/kit">
                <kit:AvatarGroup><kit:Avatar Initials="AL" /><kit:Avatar Initials="GH" /></kit:AvatarGroup>
                <kit:ButtonGroup><kit:Button Content="Copy" /><kit:Button Content="Paste" /></kit:ButtonGroup>
                <kit:BadgeDecorator BadgeContent="3"><kit:Avatar Initials="AL" /></kit:BadgeDecorator>
            </StackPanel>
            """, typeof(ButtonGroup).Assembly);
        Show(root);
        Assert.Equal(2, ((AvatarGroup)root.Children[0]).Items.Count);
        Assert.Equal(2, root.Children[1].GetVisualDescendants().OfType<KitButton>().Count());
        Assert.IsType<Avatar>(((BadgeDecorator)root.Children[2]).ChildContent);
        Assert.Contains(root.Children[2].GetVisualDescendants(), visual => visual is Badge { IsEffectivelyVisible: true });
    }
}
