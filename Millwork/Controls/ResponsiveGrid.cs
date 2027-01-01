using Avalonia;
using Avalonia.Controls;

namespace Millwork.Controls;

/// <summary>
/// Puts its children in equal columns, as many as fit: four beside each other in a wide window, one on a phone.
/// </summary>
/// <remarks>
/// It counts the room it has itself, not the width of the window, so it also works inside a dialog or beside a sidebar. The
/// children of a row are equally tall.
/// </remarks>
public class ResponsiveGrid : Panel
{
    /// <summary>Defines the <see cref="MinColumnWidth"/> property.</summary>
    public static readonly StyledProperty<double> MinColumnWidthProperty =
        AvaloniaProperty.Register<ResponsiveGrid, double>(nameof(MinColumnWidth), 240, coerce: (_, v) => double.IsFinite(v) ? Math.Max(1, v) : 240);
    /// <summary>Defines the <see cref="MaxColumns"/> property.</summary>
    public static readonly StyledProperty<int> MaxColumnsProperty =
        AvaloniaProperty.Register<ResponsiveGrid, int>(nameof(MaxColumns), 12, coerce: (_, v) => Math.Max(1, v));
    /// <summary>Defines the <see cref="ColumnSpacing"/> property.</summary>
    public static readonly StyledProperty<double> ColumnSpacingProperty =
        AvaloniaProperty.Register<ResponsiveGrid, double>(nameof(ColumnSpacing), 16, coerce: (_, v) => double.IsFinite(v) ? Math.Max(0, v) : 0);
    /// <summary>Defines the <see cref="RowSpacing"/> property.</summary>
    public static readonly StyledProperty<double> RowSpacingProperty =
        AvaloniaProperty.Register<ResponsiveGrid, double>(nameof(RowSpacing), 16, coerce: (_, v) => double.IsFinite(v) ? Math.Max(0, v) : 0);

    static ResponsiveGrid() => AffectsMeasure<ResponsiveGrid>(MinColumnWidthProperty, MaxColumnsProperty, ColumnSpacingProperty, RowSpacingProperty);

    /// <summary>The least width of a column. Another column is added when all of them can be at least this wide.</summary>
    public double MinColumnWidth { get => GetValue(MinColumnWidthProperty); set => SetValue(MinColumnWidthProperty, value); }
    /// <summary>The most columns there can be, however wide it gets.</summary>
    public int MaxColumns { get => GetValue(MaxColumnsProperty); set => SetValue(MaxColumnsProperty, value); }
    /// <summary>The room between two columns.</summary>
    public double ColumnSpacing { get => GetValue(ColumnSpacingProperty); set => SetValue(ColumnSpacingProperty, value); }
    /// <summary>The room between two rows.</summary>
    public double RowSpacing { get => GetValue(RowSpacingProperty); set => SetValue(RowSpacingProperty, value); }

    /// <summary>How many columns fit in a width.</summary>
    protected virtual int GetColumnCount(double width) => Math.Clamp((int)Math.Min(int.MaxValue / 2, (width + ColumnSpacing + 0.01) / (MinColumnWidth + ColumnSpacing)), 1, MaxColumns);

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize)
    {
        var shown = Children.Where(child => child.IsVisible).ToList();
        // Without a width to fill, as in a horizontal scroll viewer, it is one row of the narrowest columns.
        var isOpen = double.IsInfinity(availableSize.Width); var count = isOpen ? Math.Clamp(shown.Count, 1, MaxColumns) : GetColumnCount(availableSize.Width);
        var width = isOpen ? MinColumnWidth : Math.Max(0, (availableSize.Width - ColumnSpacing * (count - 1)) / count); var height = 0d;
        foreach (var child in shown) child.Measure(new Size(width, double.PositiveInfinity));
        for (var i = 0; i < shown.Count; i += count) height += shown.Skip(i).Take(count).Max(child => child.DesiredSize.Height) + (i > 0 ? RowSpacing : 0);
        return new Size(width * count + ColumnSpacing * (count - 1), height);
    }

    /// <inheritdoc/>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var shown = Children.Where(child => child.IsVisible).ToList(); var count = GetColumnCount(finalSize.Width);
        var width = Math.Max(0, (finalSize.Width - ColumnSpacing * (count - 1)) / count); var y = 0d;
        for (var i = 0; i < shown.Count; i += count)
        {
            var row = shown.Skip(i).Take(count).ToList(); var height = row.Max(child => child.DesiredSize.Height);
            for (var j = 0; j < row.Count; j++) row[j].Arrange(new Rect(j * (width + ColumnSpacing), y, width, height));
            y += height + RowSpacing;
        }
        return finalSize;
    }
}
