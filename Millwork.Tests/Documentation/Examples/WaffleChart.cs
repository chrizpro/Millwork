#region chart
using Avalonia;
using Avalonia.Media;
using Millwork.Controls;

namespace MyApp;

/// <summary>A hundred squares, shared out between the values.</summary>
public class WaffleChart : ChartBase
{
    private static readonly string[] Palette = ["MillworkBrushPrimary", "MillworkBrushSuccess", "MillworkBrushWarning", "MillworkBrushDanger"];

    private double Cell => Math.Min(ViewportPlot.Width, ViewportPlot.Height) / 10;

    private Rect Square(int index) =>
        new Rect(ViewportPlot.X + index % 10 * Cell, ViewportPlot.Y + index / 10 * Cell, Cell, Cell).Deflate(1.5);

    // Which value each of the hundred squares belongs to.
    private int[] Shares()
    {
        var total = Values.Sum();
        if (total <= 0) return [];
        var ends = new double[Values.Count];
        for (var i = 0; i < ends.Length; i++) ends[i] = (i > 0 ? ends[i - 1] : 0) + Values[i] / total * 100;
        return [.. Enumerable.Range(0, 100).Select(square => Array.FindIndex(ends, end => square + .5 <= end)).Where(owner => owner >= 0)];
    }

    protected override IReadOnlyList<ChartDataItem> GetDataItems()
    {
        var shares = Shares();
        return [.. Values.Select((value, index) => new ChartDataItem("values", index, CategoryLabel(index), value,
            Square(Math.Max(0, Array.IndexOf(shares, index))).Center))];
    }

    // The default finds the nearest point. Here every square of a value counts.
    protected override ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> items)
    {
        var shares = Shares();
        for (var i = 0; i < shares.Length; i++)
            if (Square(i).Contains(position)) return items[shares[i]];
        return null;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var shares = Shares();
        for (var i = 0; i < shares.Length; i++)
            context.DrawRectangle(ResourceBrush(Palette[shares[i] % Palette.Length], Brushes.Gray), null, Square(i), 2, 2);
        DrawInteractionOverlay(context);
    }
}
#endregion
