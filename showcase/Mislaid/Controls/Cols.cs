using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Mislaid.Controls;

/// <summary>Children side by side in shares of the width, or under each other when there is less room than <see cref="Below"/>.</summary>
public sealed class Cols : Panel
{
    public static readonly StyledProperty<double> GapProperty = AvaloniaProperty.Register<Cols, double>(nameof(Gap), 16);
    public static readonly StyledProperty<double> BelowProperty = AvaloniaProperty.Register<Cols, double>(nameof(Below), 760);
    public static readonly StyledProperty<string> SharesProperty = AvaloniaProperty.Register<Cols, string>(nameof(Shares), "");

    static Cols()
    {
        AffectsMeasure<Cols>(GapProperty, BelowProperty, SharesProperty);
        AffectsArrange<Cols>(GapProperty, BelowProperty, SharesProperty);
    }

    public double Gap { get => GetValue(GapProperty); set => SetValue(GapProperty, value); }
    public double Below { get => GetValue(BelowProperty); set => SetValue(BelowProperty, value); }
    /// <summary>Relative widths, such as "2,1". Missing ones count as 1.</summary>
    public string Shares { get => GetValue(SharesProperty); set => SetValue(SharesProperty, value); }

    protected override Size MeasureOverride(Size available) => Lay(available, (child, slot) => child.Measure(slot.Size), measuring: true);
    protected override Size ArrangeOverride(Size final) { Lay(final, (child, slot) => child.Arrange(slot), measuring: false); return final; }

    private Size Lay(Size room, Action<Control, Rect> place, bool measuring)
    {
        var shown = Children.Where(child => child.IsVisible).ToArray();
        if (shown.Length == 0) return default;
        var width = double.IsInfinity(room.Width) ? 1200 : room.Width;
        if (width < Below)
        {
            var y = 0d;
            foreach (var child in shown)
            {
                place(child, new Rect(0, y, width, measuring ? double.PositiveInfinity : child.DesiredSize.Height));
                y += child.DesiredSize.Height + Gap;
            }
            return new Size(width, y - Gap);
        }
        var given = Shares.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();
        var shares = shown.Select((_, i) => i < given.Length ? given[i] : 1).ToArray();
        var free = width - Gap * (shown.Length - 1); var x = 0d;
        for (var i = 0; i < shown.Length; i++)
        {
            var w = free * shares[i] / shares.Sum();
            place(shown[i], new Rect(x, 0, w, measuring ? double.PositiveInfinity : room.Height)); x += w + Gap;
        }
        return new Size(width, shown.Max(child => child.DesiredSize.Height));
    }
}
