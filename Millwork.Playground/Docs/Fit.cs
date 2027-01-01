using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;

namespace Millwork.Playground.Docs;

/// <summary>
/// The width of an example. It is as wide as this, or as wide as the page allows on a phone. A plain width would be
/// cut off there, and a largest width would let the example shrink to its content.
/// </summary>
public static class Fit
{
    /// <summary>Defines the <c>Width</c> attached property.</summary>
    public static readonly AttachedProperty<double> WidthProperty =
        AvaloniaProperty.RegisterAttached<Control, double>("Width", typeof(Fit), double.NaN);

    static Fit() => WidthProperty.Changed.AddClassHandler<Control>((control, _) =>
    {
        control.AttachedToVisualTree += (_, _) => Follow(control);
        control.DetachedFromVisualTree += (_, _) => { if (Pages.Remove(control, out var stop)) stop(); };
        if (control.GetVisualParent() is not null) Follow(control);
    });

    private static readonly Dictionary<Control, Action> Pages = [];

    /// <summary>Gets the width the example would like.</summary>
    public static double GetWidth(Control control) => control.GetValue(WidthProperty);
    /// <summary>Sets the width the example would like.</summary>
    public static void SetWidth(Control control, double value) => control.SetValue(WidthProperty, value);

    private static void Follow(Control control)
    {
        if (Pages.ContainsKey(control)) return;
        var between = control.GetVisualAncestors().OfType<Control>().TakeWhile(a => !IsPage(a)).ToList();
        if (control.GetVisualAncestors().OfType<Control>().FirstOrDefault(IsPage) is not { } page) return;
        void Update()
        {
            if (page.Bounds.Width <= 0) return;
            var room = between.Append(page).Aggregate(page.Bounds.Width, (width, part) => width - Edges(part) - (part == page ? 0 : Sides(part.Margin)));
            // The margin on the right is the gap to a neighbor, which a full row does not have.
            control.Width = Math.Clamp(room - control.Margin.Left, 0, GetWidth(control));
        }
        void Changed(object? sender, SizeChangedEventArgs e) => Update();
        page.SizeChanged += Changed; Pages[control] = () => page.SizeChanged -= Changed; Update();
    }

    private static bool IsPage(Control control) => control is ScrollViewer or TopLevel || control.Name == "PART_PreviewHost";

    private static double Sides(Thickness edge) => edge.Left + edge.Right;

    private static double Edges(Control control) => control switch
    {
        Border border => Sides(border.Padding) + Sides(border.BorderThickness),
        ContentPresenter presenter => Sides(presenter.Padding) + Sides(presenter.BorderThickness),
        _ => 0
    };
}
