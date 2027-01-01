using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Provenance;

/// <summary>A paper price tag on a string. It hangs from the top of whatever it is put on, and a style makes it swing.</summary>
public sealed class HangTag : Control
{
    public static readonly StyledProperty<string> PriceProperty = AvaloniaProperty.Register<HangTag, string>(nameof(Price), "");
    public static readonly StyledProperty<string> WasProperty = AvaloniaProperty.Register<HangTag, string>(nameof(Was), "");
    public static readonly StyledProperty<double> StringProperty = AvaloniaProperty.Register<HangTag, double>(nameof(String), 30);
    public static readonly StyledProperty<double> FontSizeProperty = AvaloniaProperty.Register<HangTag, double>(nameof(FontSize), 21);

    static HangTag()
    {
        AffectsMeasure<HangTag>(PriceProperty, WasProperty, StringProperty, FontSizeProperty);
        AffectsRender<HangTag>(PriceProperty, WasProperty, StringProperty, FontSizeProperty);
        RenderTransformOriginProperty.OverrideDefaultValue<HangTag>(new RelativePoint(0.5, 0, RelativeUnit.Relative));
    }

    public string Price { get => GetValue(PriceProperty); set => SetValue(PriceProperty, value); }
    /// <summary>The old price. A tag with one is red.</summary>
    public string Was { get => GetValue(WasProperty); set => SetValue(WasProperty, value); }
    /// <summary>How long the string is.</summary>
    public double String { get => GetValue(StringProperty); set => SetValue(StringProperty, value); }
    public double FontSize { get => GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }

    private static readonly Typeface Heavy = new(new FontFamily("avares://Provenance/Assets/Fonts#Bricolage Display"), FontStyle.Normal, FontWeight.ExtraBold);
    private static readonly Typeface Plain = new(new FontFamily("avares://Provenance/Assets/Fonts#Bricolage Grotesque"), FontStyle.Normal, FontWeight.SemiBold);
    private FormattedText Words(string text, Typeface face, double size, IBrush brush) => new(text, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, size, brush);

    private Size Paper()
    {
        var price = Words(Price, Heavy, FontSize, Brushes.Black); var was = Words(Was, Plain, FontSize * 0.56, Brushes.Black);
        return new Size(Math.Ceiling(Math.Max(price.Width, was.Width) + FontSize * 1.1), Math.Ceiling(FontSize * 0.95 + price.Height + (Was.Length > 0 ? was.Height * 0.95 : 0) + FontSize * 0.1));
    }

    protected override Size MeasureOverride(Size available) { var paper = Paper(); return new(paper.Width + 4, String + paper.Height + 4); }

    public override void Render(DrawingContext context)
    {
        var paper = Paper(); var left = (Bounds.Width - paper.Width) / 2; var middle = Bounds.Width / 2; var cut = FontSize * 0.5; var sale = Was.Length > 0;
        StreamGeometry Outline(double dy)
        {
            var shape = new StreamGeometry(); using var pen = shape.Open(); var top = String + dy;
            pen.BeginFigure(new(left + cut, top), true); pen.LineTo(new(left + paper.Width - cut, top)); pen.LineTo(new(left + paper.Width, top + cut));
            pen.LineTo(new(left + paper.Width, top + paper.Height)); pen.LineTo(new(left, top + paper.Height)); pen.LineTo(new(left, top + cut)); pen.EndFigure(true); return shape;
        }
        context.DrawGeometry(new SolidColorBrush(Color.FromArgb(46, 0, 0, 0)), null, Outline(2.5));
        context.DrawGeometry(sale ? new SolidColorBrush(Color.Parse("#E2402B")) : Brushes.White, sale ? null : new Pen(new SolidColorBrush(Color.Parse("#26000000")), 1), Outline(0));
        IBrush ink = sale ? Brushes.White : new SolidColorBrush(Color.Parse("#17161C")); var hole = new Point(middle, String + FontSize * 0.5);
        context.DrawEllipse(new SolidColorBrush(Color.Parse(sale ? "#8E2113" : "#C9C7CD")), new Pen(ink, 1.4), hole, FontSize * 0.15, FontSize * 0.15);
        var thread = new Pen(new SolidColorBrush(Color.Parse("#EFE6D6")), 1.6); context.DrawLine(thread, new(middle - 2.5, 0), hole); context.DrawLine(thread, new(middle + 2.5, 0), hole);
        var y = String + FontSize * 0.82; var price = Words(Price, Heavy, FontSize, ink);
        if (sale)
        {
            var was = Words(Was, Plain, FontSize * 0.56, new SolidColorBrush(Color.Parse("#FFD5CE"))); was.SetTextDecorations(TextDecorations.Strikethrough);
            context.DrawText(was, new(middle - was.Width / 2, y)); y += was.Height * 0.86;
        }
        context.DrawText(price, new(middle - price.Width / 2, y));
    }
}
