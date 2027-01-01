using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Markup.Xaml;
using Avalonia.Media;

namespace Mislaid.Controls;

/// <summary>A line icon that takes its color from the text around it.</summary>
public sealed class Picto : Control
{
    public static readonly StyledProperty<string?> KindProperty = AvaloniaProperty.Register<Picto, string?>(nameof(Kind));
    public static readonly StyledProperty<double> SizeProperty = AvaloniaProperty.Register<Picto, double>(nameof(Size), 18);
    public static readonly StyledProperty<double> WeightProperty = AvaloniaProperty.Register<Picto, double>(nameof(Weight), 2.2);
    public static readonly StyledProperty<IBrush?> ForegroundProperty = TextElement.ForegroundProperty.AddOwner<Picto>();
    private static readonly Dictionary<string, Geometry> Cache = [];

    static Picto()
    {
        AffectsRender<Picto>(KindProperty, WeightProperty, ForegroundProperty);
        AffectsMeasure<Picto>(SizeProperty);
    }

    public string? Kind { get => GetValue(KindProperty); set => SetValue(KindProperty, value); }
    public double Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double Weight { get => GetValue(WeightProperty); set => SetValue(WeightProperty, value); }
    public IBrush? Foreground { get => GetValue(ForegroundProperty); set => SetValue(ForegroundProperty, value); }

    public static Geometry? Find(string? kind)
    {
        if (kind is null || !PictoData.Paths.TryGetValue(kind, out var data)) return null;
        if (!Cache.TryGetValue(kind, out var geometry)) Cache[kind] = geometry = Geometry.Parse(data);
        return geometry;
    }

    protected override Size MeasureOverride(Size availableSize) => new(Size, Size);

    public override void Render(DrawingContext context)
    {
        if (Find(Kind) is not { } geometry || Foreground is null) return;
        var scale = Math.Min(Bounds.Width, Bounds.Height) / 24;
        using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation((Bounds.Width - 24 * scale) / 2, (Bounds.Height - 24 * scale) / 2)))
            context.DrawGeometry(null, new Pen(Foreground, Weight, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), geometry);
    }
}

/// <summary>Writes an icon as an attribute: <c>Icon="{m:Picto umbrella}"</c>.</summary>
public sealed class PictoExtension(string kind) : MarkupExtension
{
    public double Size { get; set; } = 18;
    public override object ProvideValue(IServiceProvider serviceProvider) => new Picto { Kind = kind, Size = Size };
}
