using Avalonia;
using Avalonia.Controls;

namespace Gallery;

/// <summary>Gives a view the class <c>narrow</c> while it is narrower than a width, so that styles can follow.</summary>
public static class Responsive
{
    public static readonly AttachedProperty<double> NarrowBelowProperty = AvaloniaProperty.RegisterAttached<Control, double>("NarrowBelow", typeof(Responsive));
    public static double GetNarrowBelow(Control control) => control.GetValue(NarrowBelowProperty);
    public static void SetNarrowBelow(Control control, double value) => control.SetValue(NarrowBelowProperty, value);

    static Responsive() => NarrowBelowProperty.Changed.AddClassHandler<Control>((control, _) =>
        control.SizeChanged += (_, e) => control.Classes.Set("narrow", e.NewSize.Width < GetNarrowBelow(control)));
}
