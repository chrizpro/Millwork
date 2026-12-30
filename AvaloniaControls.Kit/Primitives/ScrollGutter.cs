using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>
/// Lets a scroll viewer reach into the padding on its right, so the scroll bar runs there instead of over
/// the content. Put the same amount of margin on the right of the content.
/// </summary>
/// <remarks>A negative margin would do this for a fixed size, but layout subtracts it twice from content that fills the width.</remarks>
public class ScrollGutter : Decorator
{
    /// <summary>The most a scroll bar needs.</summary>
    internal const double BarSize = 16;

    /// <summary>Defines the <see cref="Outset"/> property.</summary>
    public static readonly StyledProperty<Thickness> OutsetProperty = AvaloniaProperty.Register<ScrollGutter, Thickness>(nameof(Outset));

    static ScrollGutter() => AffectsMeasure<ScrollGutter>(OutsetProperty);

    /// <summary>How far the child reaches past each edge.</summary>
    public Thickness Outset { get => GetValue(OutsetProperty); set => SetValue(OutsetProperty, value); }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        if (Child is null) return default;
        Child.Measure(availableSize.Inflate(Outset));
        return Child.DesiredSize.Deflate(Outset);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        Child?.Arrange(new Rect(finalSize).Inflate(Outset));
        return finalSize;
    }
}
