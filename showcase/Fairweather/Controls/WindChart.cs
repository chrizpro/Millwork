using Avalonia;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;

namespace Fairweather.Controls;

/// <summary>
/// Wind as meteorologists draw it: a staff that points where the wind comes from, with one barb for every
/// ten knots. The Kit has no such chart. It gets its axes, labels, zoom, keyboard and tooltip from the
/// Kit's <see cref="CartesianChartBase"/>; only the marks are drawn here.
/// </summary>
public sealed class WindChart : CartesianChartBase
{
    public static readonly StyledProperty<IReadOnlyList<double>> DirectionsProperty = AvaloniaProperty.Register<WindChart, IReadOnlyList<double>>(nameof(Directions), []);
    static WindChart() => AffectsRender<WindChart>(DirectionsProperty);

    /// <summary>Degrees the wind comes from, one for each of <c>Values</c>, which hold knots.</summary>
    public IReadOnlyList<double> Directions { get => GetValue(DirectionsProperty); set => SetValue(DirectionsProperty, value); }

    private static readonly string[] Compass = ["north", "northeast", "east", "southeast", "south", "southwest", "west", "northwest"];

    protected override string FormatValue(double value)
    {
        var at = HighlightedItem?.Index ?? 0;
        return at < Directions.Count ? $"{value:0} knots from the {Compass[(int)Math.Round(Directions[at] / 45) % 8]}" : $"{value:0} knots";
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        using var clip = context.PushClip(ViewportPlot.Inflate(new Thickness(16, 24)));
        DrawGrid(context);
        var pen = new Pen(Primary, 2.4, lineCap: PenLineCap.Round);
        for (var i = 0; i < Math.Min(Values.Count, Directions.Count); i++)
        {
            var knots = Values[i]; var foot = PointAt(i, knots);
            using (context.PushTransform(Matrix.CreateRotation(Directions[i] * Math.PI / 180) * Matrix.CreateTranslation(foot.X, foot.Y)))
            {
                if (knots < 3) { context.DrawEllipse(null, pen, default, 7, 7); continue; }
                context.DrawLine(pen, default, new(0, -30));
                var y = -30d;
                for (var left = Math.Round(knots / 5) * 5; left > 0;)
                {
                    if (left >= 50) { context.DrawGeometry(Primary, pen, new PolylineGeometry([new(0, y), new(12, y + 3), new(0, y + 6)], true)); left -= 50; y += 8; }
                    else if (left >= 10) { context.DrawLine(pen, new(0, y), new(12, y - 5)); left -= 10; y += 5.5; }
                    else { context.DrawLine(pen, new(0, y + (y <= -30 ? 5 : 0)), new(6, y - 2.5 + (y <= -30 ? 5 : 0))); left = 0; }
                }
            }
            context.DrawEllipse(Primary, null, foot, 4, 4);
        }
        DrawInteractionOverlay(context);
    }
}
