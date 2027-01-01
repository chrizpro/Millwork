using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Millwork.Controls;

/// <summary>
/// Lays the steps of a <see cref="Steps"/> across the top in equal parts, or down the page. It is one panel that does
/// both, because changing the panel makes every step again, and the task would lose its place when a phone is turned.
/// </summary>
internal sealed class StepPanel : Panel
{
    private bool IsDown => this.FindAncestorOfType<Steps>()?.GoesDown == true;

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var shown = Children.Where(c => c.IsVisible).ToList();
        var each = IsDown ? availableSize.WithHeight(double.PositiveInfinity) : availableSize.WithWidth(availableSize.Width / Math.Max(1, shown.Count));
        foreach (var child in shown) child.Measure(each);
        if (shown.Count == 0) return default;
        return IsDown
            ? new Size(shown.Max(c => c.DesiredSize.Width), shown.Sum(c => c.DesiredSize.Height))
            : new Size(shown.Max(c => c.DesiredSize.Width) * shown.Count, shown.Max(c => c.DesiredSize.Height));
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var shown = Children.Where(c => c.IsVisible).ToList(); var isDown = IsDown; var at = 0d;
        foreach (var child in shown)
        {
            var length = isDown ? child.DesiredSize.Height : finalSize.Width / shown.Count;
            child.Arrange(isDown ? new Rect(0, at, finalSize.Width, length) : new Rect(at, 0, length, finalSize.Height));
            at += length;
        }
        return finalSize;
    }
}
