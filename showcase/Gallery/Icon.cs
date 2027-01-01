using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Gallery;

/// <summary>A Lucide icon by name, drawn in the text color around it.</summary>
public sealed class Icon : Control
{
    public static readonly StyledProperty<string?> KindProperty = AvaloniaProperty.Register<Icon, string?>(nameof(Kind));
    public static readonly StyledProperty<double> SizeProperty = AvaloniaProperty.Register<Icon, double>(nameof(Size), 18);
    public static readonly StyledProperty<double> WeightProperty = AvaloniaProperty.Register<Icon, double>(nameof(Weight), 2);
    public static readonly StyledProperty<bool> IsFilledProperty = AvaloniaProperty.Register<Icon, bool>(nameof(IsFilled));
    public static readonly StyledProperty<IBrush?> ForegroundProperty = Avalonia.Controls.Documents.TextElement.ForegroundProperty.AddOwner<Icon>();

    private static readonly Dictionary<string, Geometry> Known = [];

    static Icon()
    {
        AffectsRender<Icon>(KindProperty, SizeProperty, WeightProperty, IsFilledProperty, ForegroundProperty);
        AffectsMeasure<Icon>(SizeProperty);
        VerticalAlignmentProperty.OverrideDefaultValue<Icon>(Avalonia.Layout.VerticalAlignment.Center);
        HorizontalAlignmentProperty.OverrideDefaultValue<Icon>(Avalonia.Layout.HorizontalAlignment.Center);
    }

    public string? Kind { get => GetValue(KindProperty); set => SetValue(KindProperty, value); }
    public double Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double Weight { get => GetValue(WeightProperty); set => SetValue(WeightProperty, value); }
    public bool IsFilled { get => GetValue(IsFilledProperty); set => SetValue(IsFilledProperty, value); }
    public IBrush? Foreground { get => GetValue(ForegroundProperty); set => SetValue(ForegroundProperty, value); }

    protected override Size MeasureOverride(Size available) => new(Size, Size);

    public override void Render(DrawingContext context)
    {
        if (Kind is not { } kind || !IconData.Paths.TryGetValue(kind, out var path)) return;
        if (!Known.TryGetValue(kind, out var geometry)) Known[kind] = geometry = Geometry.Parse(path);
        using var scale = context.PushTransform(Matrix.CreateScale(Size / 24, Size / 24));
        context.DrawGeometry(IsFilled ? Foreground : null, new Pen(Foreground, Weight, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), geometry);
    }
}
