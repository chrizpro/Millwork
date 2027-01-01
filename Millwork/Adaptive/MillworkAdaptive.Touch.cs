using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Millwork.Adaptive;

public static partial class MillworkAdaptive
{
    /// <summary>
    /// The least height a control has while a finger is used. The theme sets it to 44 pixels on the controls people tap.
    /// It only ever makes a control taller. Set it to 0 to keep a control small.
    /// </summary>
    public static readonly AttachedProperty<double> TouchMinHeightProperty =
        AvaloniaProperty.RegisterAttached<Layoutable, double>("TouchMinHeight", typeof(MillworkAdaptive));

    /// <summary>The least width a control has while a finger is used, in the same way as <see cref="TouchMinHeightProperty"/>.</summary>
    public static readonly AttachedProperty<double> TouchMinWidthProperty =
        AvaloniaProperty.RegisterAttached<Layoutable, double>("TouchMinWidth", typeof(MillworkAdaptive));

    /// <summary>Gets the least height <paramref name="control"/> has while a finger is used.</summary>
    public static double GetTouchMinHeight(Layoutable control) => control.GetValue(TouchMinHeightProperty);
    /// <summary>Sets the least height <paramref name="control"/> has while a finger is used.</summary>
    public static void SetTouchMinHeight(Layoutable control, double value) => control.SetValue(TouchMinHeightProperty, value);
    /// <summary>Gets the least width <paramref name="control"/> has while a finger is used.</summary>
    public static double GetTouchMinWidth(Layoutable control) => control.GetValue(TouchMinWidthProperty);
    /// <summary>Sets the least width <paramref name="control"/> has while a finger is used.</summary>
    public static void SetTouchMinWidth(Layoutable control, double value) => control.SetValue(TouchMinWidthProperty, value);

    /// <summary>Makes sure the handlers in this class are in place. The theme calls it, so it is before the first control.</summary>
    internal static void Start() { }

    private static void WatchTouch()
    {
        // A smallest size that follows the finger. It is a coercion and not a style, because a style in a control
        // theme would win over a larger size that the application asked for.
        Layoutable.MinHeightProperty.OverrideMetadata<Control>(new StyledPropertyMetadata<double>(coerce: (o, value) => AtLeast(o, value, TouchMinHeightProperty)));
        Layoutable.MinWidthProperty.OverrideMetadata<Control>(new StyledPropertyMetadata<double>(coerce: (o, value) => AtLeast(o, value, TouchMinWidthProperty)));
        TouchMinHeightProperty.Changed.AddClassHandler<Control>((control, _) => control.CoerceValue(Layoutable.MinHeightProperty));
        TouchMinWidthProperty.Changed.AddClassHandler<Control>((control, _) => control.CoerceValue(Layoutable.MinWidthProperty));

        // Both arrive on every control, because they are inherited. The parent covers a control that starts in touch.
        InputModeProperty.Changed.AddClassHandler<Control>((control, _) => UpdateTouch(control));
        DetectedInputModeProperty.Changed.AddClassHandler<Control>((control, _) => UpdateTouch(control));
        Visual.VisualParentProperty.Changed.AddClassHandler<Control>((control, _) => UpdateTouch(control));
    }

    private static double AtLeast(AvaloniaObject control, double value, AttachedProperty<double> least) =>
        control.GetValue(least) is > 0 and var size && size > value && ResolveInputMode((StyledElement)control) == InputMode.Touch ? size : value;

    private static void UpdateTouch(Control control)
    {
        if (control is TemplatedControl) ((IPseudoClasses)control.Classes).Set(":touch", ResolveInputMode(control) == InputMode.Touch);
        if (control.GetValue(TouchMinHeightProperty) > 0) control.CoerceValue(Layoutable.MinHeightProperty);
        if (control.GetValue(TouchMinWidthProperty) > 0) control.CoerceValue(Layoutable.MinWidthProperty);
    }
}
