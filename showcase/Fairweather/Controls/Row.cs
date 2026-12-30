using Avalonia;
using Avalonia.Controls;

namespace Fairweather.Controls;

/// <summary>Children side by side in proportion, or stacked once there is no room for that.</summary>
public sealed class Row : Panel
{
    public static readonly StyledProperty<string> WeightsProperty = AvaloniaProperty.Register<Row, string>(nameof(Weights), "1,1");
    public static readonly StyledProperty<double> StackBelowProperty = AvaloniaProperty.Register<Row, double>(nameof(StackBelow), 820);
    public static readonly StyledProperty<double> GapProperty = AvaloniaProperty.Register<Row, double>(nameof(Gap), 36);

    static Row() => AffectsMeasure<Row>(WeightsProperty, StackBelowProperty, GapProperty);

    /// <summary>One number per column, such as "3,2".</summary>
    public string Weights { get => GetValue(WeightsProperty); set => SetValue(WeightsProperty, value); }
    public double StackBelow { get => GetValue(StackBelowProperty); set => SetValue(StackBelowProperty, value); }
    public double Gap { get => GetValue(GapProperty); set => SetValue(GapProperty, value); }

    protected override Size MeasureOverride(Size available) => Lay(available.Width, (child, area) => { child.Measure(area.Size.WithHeight(double.PositiveInfinity)); return child.DesiredSize.Height; });

    protected override Size ArrangeOverride(Size final)
    {
        // Two passes: a line of columns shares the height of its tallest.
        var stacked = final.Width < StackBelow; var tallest = Children.Where(c => c.IsVisible).Select(c => c.DesiredSize.Height).DefaultIfEmpty().Max();
        Lay(final.Width, (child, area) => { child.Arrange(stacked ? area.WithHeight(child.DesiredSize.Height) : area.WithHeight(tallest)); return child.DesiredSize.Height; });
        return final;
    }

    private Size Lay(double width, Func<Control, Rect, double> place)
    {
        var shown = Children.Where(c => c.IsVisible).ToList();
        if (double.IsInfinity(width)) width = 1200;
        double y = 0;
        if (width < StackBelow)
        {
            foreach (var child in shown) y += place(child, new Rect(0, y, width, 0)) + Gap;
            return new Size(width, Math.Max(0, y - Gap));
        }
        var weights = Weights.Split(',').Select(w => double.Parse(w, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        var each = shown.Select((_, i) => weights[Math.Min(i, weights.Length - 1)]).ToArray();
        var room = width - Gap * (shown.Count - 1); double x = 0;
        for (var i = 0; i < shown.Count; i++) { var w = Math.Max(0, room * each[i] / each.Sum()); y = Math.Max(y, place(shown[i], new Rect(x, 0, w, 0))); x += w + Gap; }
        return new Size(width, y);
    }
}
