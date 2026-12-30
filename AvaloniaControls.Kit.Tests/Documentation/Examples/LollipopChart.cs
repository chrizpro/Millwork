#region chart
using Avalonia;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;

namespace MyApp;

public class LollipopChart : CartesianChartBase
{
    public static readonly StyledProperty<double> HeadSizeProperty =
        AvaloniaProperty.Register<LollipopChart, double>(nameof(HeadSize), 14);

    static LollipopChart() => AffectsRender<LollipopChart>(HeadSizeProperty);

    /// <summary>The size of the dot at the end of each stem.</summary>
    public double HeadSize
    {
        get => GetValue(HeadSizeProperty);
        set => SetValue(HeadSizeProperty, value);
    }

    // Each label goes under the middle of its slot, as in a bar chart.
    protected override bool CentersCategories => true;

    // The heads are drawn over the edge of the plot, which a chart that zooms has to clip.
    protected override bool SupportsZoom => false;

    // What a person can point at, and where it is.
    protected override IReadOnlyList<ChartDataItem> GetDataItems() =>
        [.. Values.Select((value, index) => new ChartDataItem("values", index, CategoryLabel(index), value, Head(index)))
                  .Where(item => double.IsFinite(item.Value))];

    public override void Render(DrawingContext context)
    {
        base.Render(context);               // axis labels and reference lines
        DrawGrid(context);

        var stem = new Pen(Primary, 2);
        var baseline = Plot.Bottom - Plot.Height * Normalize(0);
        foreach (var item in GetDataItems())
        {
            context.DrawLine(stem, new Point(item.Position.X, baseline), item.Position);
            context.DrawEllipse(Primary, null, item.Position, HeadSize / 2, HeadSize / 2);
        }

        DrawInteractionOverlay(context);    // the ring around the highlighted value
    }

    private Point Head(int index) => new(
        Plot.X + Plot.Width * (index + .5) / Values.Count,
        Plot.Bottom - Plot.Height * Normalize(Values[index]));
}
#endregion
