using Avalonia;
using Avalonia.Data.Converters;

namespace AvaloniaControls.Kit.Converters;

/// <summary>Small converters used by the control themes.</summary>
public static class KitConverters
{
    /// <summary>
    /// Turns a child's bounds into a left margin, so an element outside that child can be lined up
    /// with it.
    /// </summary>
    /// <remarks>
    /// The slider's value bubble uses this to follow the thumb. The alternative — putting the
    /// bubble inside the thumb's own template — makes the bubble part of the thumb's desired size,
    /// and <c>Track</c> positions the thumb from that size, so a wide bubble would shorten the
    /// travel of the slider it is reporting on.
    /// </remarks>
    public static readonly IValueConverter RectToLeftMargin =
        new FuncValueConverter<Rect, Thickness>(rect => new Thickness(rect.X, 0, 0, 0));

    /// <summary>The same, for a vertical track.</summary>
    public static readonly IValueConverter RectToTopMargin =
        new FuncValueConverter<Rect, Thickness>(rect => new Thickness(0, rect.Y, 0, 0));

    /// <summary>A margin that lets a child reach back over its parent's left, top and bottom padding.</summary>
    public static readonly IValueConverter PaddingToOutset =
        new FuncValueConverter<Thickness, Thickness>(padding => new Thickness(-padding.Left, -padding.Top, 0, -padding.Bottom));

    /// <summary>The part of the right padding that a scroll bar can run in. See <see cref="Primitives.ScrollGutter"/>.</summary>
    public static readonly IValueConverter PaddingToScrollInset =
        new FuncValueConverter<Thickness, Thickness>(padding => new Thickness(0, 0, Math.Min(Primitives.ScrollGutter.BarSize, padding.Right), 0));

    /// <summary>The stroke width of a shape that draws the control's border. A shape has one width, so the left side decides.</summary>
    public static readonly IValueConverter ThicknessToStroke =
        new FuncValueConverter<Thickness, double>(thickness => thickness.Left);

    /// <summary>The corner of a rectangle that draws the control's border. A rectangle has one radius, so the top left decides.</summary>
    public static readonly IValueConverter CornerRadiusToRadius =
        new FuncValueConverter<CornerRadius, double>(radius => radius.TopLeft);
}
