using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Millwork.Controls;

/// <summary>How a compact trend is drawn.</summary>
public enum SparklineKind
{
    /// <summary>A connected trend line.</summary>
    Line,
    /// <summary>A trend line with the area beneath it filled.</summary>
    Area,
    /// <summary>One narrow column for each value.</summary>
    Bar,
}

/// <summary>A small chart without axes, for showing a trend alongside a number or label.</summary>
public class Sparkline : Avalonia.Controls.Primitives.TemplatedControl
{
    /// <summary>Defines the <see cref="Values"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> ValuesProperty =
        AvaloniaProperty.Register<Sparkline, IReadOnlyList<double>?>(nameof(Values));

    /// <summary>Defines the <see cref="Kind"/> property.</summary>
    public static readonly StyledProperty<SparklineKind> KindProperty =
        AvaloniaProperty.Register<Sparkline, SparklineKind>(nameof(Kind));

    /// <summary>Defines the <see cref="Stroke"/> property.</summary>
    public static readonly StyledProperty<IBrush?> StrokeProperty =
        AvaloniaProperty.Register<Sparkline, IBrush?>(nameof(Stroke));

    /// <summary>Defines the <see cref="Fill"/> property.</summary>
    public static readonly StyledProperty<IBrush?> FillProperty =
        AvaloniaProperty.Register<Sparkline, IBrush?>(nameof(Fill));

    /// <summary>Defines the <see cref="StrokeThickness"/> property.</summary>
    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<Sparkline, double>(nameof(StrokeThickness), 2.5, coerce: (_, v) => Math.Max(1, v));

    /// <summary>Defines the <see cref="ShowLastPoint"/> property.</summary>
    public static readonly StyledProperty<bool> ShowLastPointProperty =
        AvaloniaProperty.Register<Sparkline, bool>(nameof(ShowLastPoint), true);

    private INotifyCollectionChanged? _observed;
    private bool _isAttached;

    static Sparkline() => AffectsRender<Sparkline>(ValuesProperty, KindProperty, StrokeProperty,
        FillProperty, StrokeThicknessProperty, ShowLastPointProperty,
        BackgroundProperty, BorderBrushProperty, BorderThicknessProperty, CornerRadiusProperty, PaddingProperty);

    /// <summary>Ordered values to plot. A collection that notifies changes redraws automatically.</summary>
    public IReadOnlyList<double>? Values
    {
        get => GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }

    /// <summary>Line, Area, or Bar treatment.</summary>
    public SparklineKind Kind
    {
        get => GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    /// <summary>Line or column color.</summary>
    public IBrush? Stroke
    {
        get => GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    /// <summary>Area fill, used only for <see cref="SparklineKind.Area"/>.</summary>
    public IBrush? Fill
    {
        get => GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    /// <summary>Width of the line in pixels.</summary>
    public double StrokeThickness
    {
        get => GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    /// <summary>Whether a dot marks the newest value in line and area treatments.</summary>
    public bool ShowLastPoint
    {
        get => GetValue(ShowLastPointProperty);
        set => SetValue(ShowLastPointProperty, value);
    }

    /// <summary>Redraws after values in a non-notifying collection are edited in place.</summary>
    public void Refresh() => InvalidateVisual();

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Sparkline);

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => new(
        double.IsInfinity(availableSize.Width) ? 120 : availableSize.Width,
        double.IsInfinity(availableSize.Height) ? 40 : availableSize.Height);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValuesProperty) ObserveValues();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        ObserveValues();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        ObserveValues();
        base.OnDetachedFromVisualTree(e);
    }

    private void ObserveValues()
    {
        if (_observed is not null) _observed.CollectionChanged -= OnValuesChanged;
        _observed = _isAttached ? Values as INotifyCollectionChanged : null;
        if (_observed is not null) _observed.CollectionChanged += OnValuesChanged;
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        // There is no template to hold a border, so the box is drawn here too. A pen has one width: the left side decides.
        var border = BorderThickness.Left;
        if (Background is not null || (BorderBrush is not null && border > 0))
            context.DrawRectangle(Background, border > 0 ? new Pen(BorderBrush, border) : null,
                new RoundedRect(new Rect(Bounds.Size).Deflate(border / 2), CornerRadius));

        var plot = new Rect(Bounds.Size).Deflate(BorderThickness + Padding);
        var values = Values?.Where(double.IsFinite).ToArray();
        if (values is not { Length: > 0 } || plot.Width <= 0 || plot.Height <= 0) return;
        using var origin = context.PushTransform(Matrix.CreateTranslation(plot.X, plot.Y));

        var stroke = Stroke ?? Brushes.RoyalBlue;
        var min = values.Min();
        var max = values.Max();
        // The length of a bar is its value, so bars start at zero.
        if (Kind == SparklineKind.Bar) { min = Math.Min(0, min); max = Math.Max(0, max); }
        if (Math.Abs(max - min) < 1e-9) { min -= 1; max += 1; }
        var inset = StrokeThickness + 2;
        var width = Math.Max(1, plot.Width - 2 * inset);
        var height = Math.Max(1, plot.Height - 2 * inset);
        double Y(double value) => inset + (max - value) / (max - min) * height;

        if (Kind == SparklineKind.Bar)
        {
            var slot = width / values.Length;
            for (var i = 0; i < values.Length; i++)
            {
                var x = inset + slot * i + slot * 0.15;
                var top = Y(Math.Max(0, values[i]));
                context.FillRectangle(stroke, new Rect(x, top, Math.Max(1, slot * 0.7), Y(Math.Min(0, values[i])) - top));
            }
            return;
        }

        if (values.Length == 1)
        {
            context.DrawEllipse(stroke, null, new Point(inset + width / 2, Y(values[0])), 3, 3);
            return;
        }

        Point At(int i) => new(inset + width * i / (values.Length - 1), Y(values[i]));
        var line = new StreamGeometry();
        using (var path = line.Open())
        {
            path.BeginFigure(At(0), false);
            for (var i = 1; i < values.Length; i++) path.LineTo(At(i));
            path.EndFigure(false);
        }

        if (Kind == SparklineKind.Area && Fill is not null)
        {
            var area = new StreamGeometry();
            using var path = area.Open();
            path.BeginFigure(new Point(inset, inset + height), true);
            path.LineTo(At(0));
            for (var i = 1; i < values.Length; i++) path.LineTo(At(i));
            path.LineTo(new Point(inset + width, inset + height));
            path.EndFigure(true);
            context.DrawGeometry(Fill, null, area);
        }

        context.DrawGeometry(null, new Pen(stroke, StrokeThickness, lineCap: PenLineCap.Round,
            lineJoin: PenLineJoin.Round), line);
        if (ShowLastPoint)
            context.DrawEllipse(stroke, null, At(values.Length - 1), StrokeThickness + 1, StrokeThickness + 1);
    }

    private void OnValuesChanged(object? sender, NotifyCollectionChangedEventArgs e) => InvalidateVisual();
}
