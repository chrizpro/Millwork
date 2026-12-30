using System.Collections;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using AvaloniaControls.Kit.Controls;
using MyApp;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class ThemeSwitchTests
{
    public static TheoryData<string> Drawn => ["LineChart", "AreaChart", "BarChart", "PieChart", "RadarChart", "ScatterPlot", "BoxPlot", "HeatMap", "BubbleMap", "Histogram", "ComposedChart", "Sparkline", "Dial", "Knob", "Lollipop", "MeterGroup", "PageIndicator", "RangeSlider", "SliderMarks"];

    private static Control Create(string name) => name switch
    {
        "LineChart" => new LineChart { Values = [1, 5, 3] },
        "AreaChart" => new AreaChart { Values = [1, 5, 3] },
        "BarChart" => new BarChart { Values = [1, 5, 3] },
        "PieChart" => new PieChart { Values = [1, 5, 3] },
        "RadarChart" => new RadarChart { Values = [1, 5, 3] },
        "ScatterPlot" => new ScatterPlot { Points = [new(1, 3), new(2, 5)] },
        "BoxPlot" => new BoxPlot { Boxes = [new(1, 2, 4, 6, 9)] },
        "HeatMap" => new HeatMap { Cells = [new(0, 0, 1), new(0, 1, 4)] },
        "BubbleMap" => new BubbleMap { Points = [new(1, 3, 10), new(2, 5, 25)] },
        "Histogram" => new Histogram { Values = [1, 1, 2, 3, 3, 3] },
        "ComposedChart" => new ComposedChart { Series = { new ChartSeries { Values = [1, 5, 3], Kind = ChartSeriesKind.Bar } } },
        "Sparkline" => new Sparkline { Values = [1, 5, 3] },
        "Dial" => new Dial { Value = 40 },
        "MeterGroup" => new MeterGroup { Items = { new MeterItem { Label = "A", Value = 30 } } },
        "PageIndicator" => new PageIndicator { Count = 4 },
        "RangeSlider" => new AvaloniaControls.Kit.Controls.Slider { IsRange = true, Maximum = 100 },
        "SliderMarks" => new AvaloniaControls.Kit.Controls.Slider { Maximum = 100, Marks = { new(25, "A quarter"), new(75, "Most") } },
        "Knob" => new Knob { Value = 40 },
        _ => new LollipopChart { Values = [1, 5, 3] },
    };

    private static byte[] Pixels(Window window)
    {
        Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        using var stream = new MemoryStream();
        window.CaptureRenderedFrame()!.Save(stream);
        return stream.ToArray();
    }

    /// <summary>A control that draws itself takes its colors from the theme while drawing, so it has to draw again when the theme changes.</summary>
    [AvaloniaTheory, MemberData(nameof(Drawn))]
    public void A_drawn_control_follows_a_change_of_theme(string name)
    {
        Window Show(ThemeVariant theme) { var window = new Window { Width = 300, Height = 260, RequestedThemeVariant = theme, Content = Create(name) }; window.Show(); return window; }
        var fresh = Show(ThemeVariant.Dark); var expected = Pixels(fresh); fresh.Close();
        var switched = Show(ThemeVariant.Light); var light = Pixels(switched);
        switched.RequestedThemeVariant = ThemeVariant.Dark;
        var actual = Pixels(switched); switched.Close();
        Assert.NotEqual(expected, light);
        Assert.Equal(expected, actual);
    }
}
