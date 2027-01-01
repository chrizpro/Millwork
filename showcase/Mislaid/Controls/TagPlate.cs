using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Mislaid.Controls;

/// <summary>The outline of a luggage label: two corners cut off and a hole for the string.</summary>
public sealed class TagPlate : Decorator
{
    public static readonly StyledProperty<IBrush?> BackgroundProperty = Border.BackgroundProperty.AddOwner<TagPlate>();
    public static readonly StyledProperty<IBrush?> BorderBrushProperty = Border.BorderBrushProperty.AddOwner<TagPlate>();
    public static readonly StyledProperty<double> LineProperty = AvaloniaProperty.Register<TagPlate, double>(nameof(Line), 1);
    public static readonly StyledProperty<double> CutProperty = AvaloniaProperty.Register<TagPlate, double>(nameof(Cut), 9);
    public static readonly StyledProperty<double> HoleProperty = AvaloniaProperty.Register<TagPlate, double>(nameof(Hole), 3);

    static TagPlate() => AffectsRender<TagPlate>(BackgroundProperty, BorderBrushProperty, LineProperty, CutProperty, HoleProperty);

    public IBrush? Background { get => GetValue(BackgroundProperty); set => SetValue(BackgroundProperty, value); }
    public IBrush? BorderBrush { get => GetValue(BorderBrushProperty); set => SetValue(BorderBrushProperty, value); }
    public double Line { get => GetValue(LineProperty); set => SetValue(LineProperty, value); }
    /// <summary>How much of the left corners is cut off.</summary>
    public double Cut { get => GetValue(CutProperty); set => SetValue(CutProperty, value); }
    /// <summary>Radius of the hole. Zero leaves it out.</summary>
    public double Hole { get => GetValue(HoleProperty); set => SetValue(HoleProperty, value); }

    public override void Render(DrawingContext context)
    {
        var area = new Rect(Bounds.Size).Deflate(Line / 2); var cut = Math.Min(Cut, area.Height / 2);
        var outline = new StreamGeometry();
        using (var pen = outline.Open())
        {
            pen.BeginFigure(new Point(area.Left + cut, area.Top), true);
            pen.LineTo(area.TopRight); pen.LineTo(area.BottomRight); pen.LineTo(new Point(area.Left + cut, area.Bottom));
            pen.LineTo(new Point(area.Left, area.Bottom - cut)); pen.LineTo(new Point(area.Left, area.Top + cut)); pen.EndFigure(true);
        }
        Geometry shape = outline;
        if (Hole > 0) shape = new CombinedGeometry(GeometryCombineMode.Exclude, outline, new EllipseGeometry(new Rect(area.Left + cut + 1, area.Center.Y - Hole, Hole * 2, Hole * 2)));
        context.DrawGeometry(Background, BorderBrush is null || Line <= 0 ? null : new Pen(BorderBrush, Line), shape);
    }
}
