using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using K = global::AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Verification.Effects;

/// <summary>
/// Checks that a control which answers the pointer does so all over. Avalonia only sends pointer input to
/// what is drawn, so a control without a background misses presses in its gaps.
/// </summary>
public static class ReachChecks
{
    private static readonly string[] Handlers = ["OnPointerPressed", "OnPointerMoved", "OnPointerReleased", "OnPointerWheelChanged"];

    /// <summary>Controls with holes on purpose, and why.</summary>
    private static readonly Dictionary<string, string> Holes = new()
    {
        ["BreadcrumbItem"] = "The separator after the item is not part of the link.",
        ["NumericField"] = "The label and the help text are not part of the box.",
        ["Slider"] = "Only the track moves the value; pressing the label should not change a setting.",
    };

    /// <summary>Rounded corners may let the pointer through.</summary>
    private const double Corners = .1;

    public static int Run(bool all)
    {
        var failures = 0;
        var tested = 0;
        foreach (var definition in ComponentCatalog.All.Where(c => typeof(Control).IsAssignableFrom(c.Type) && (all || Answers(c.Type) && !Holes.ContainsKey(c.Name))))
        {
            var missed = (double)Stage.Run(definition.Create(), false, Shrink, scene => Missed((Control)scene.Control, scene.Settle().Window))!;
            tested++;
            if (all ? missed == 0 : missed <= Corners) continue;
            failures++;
            Console.WriteLine($"{definition.Name} ignores the pointer over {missed:P0} of its area.");
        }
        Console.WriteLine($"{tested} controls take the pointer; {failures} have gaps.");
        return failures == 0 ? 0 : 1;
    }

    private static bool Answers(Type type)
    {
        if (typeof(Button).IsAssignableFrom(type)) return true;
        for (var t = type; t is not null && t.Assembly == typeof(K.Button).Assembly; t = t.BaseType)
            if (Handlers.Any(name => t.GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly) is not null)) return true;
        return false;
    }

    /// <summary>At its own size: empty page around a stretched control is not a gap in it.</summary>
    private static void Shrink(object control)
    {
        ((Control)control).HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
        ((Control)control).VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
    }

    private static double Missed(Control control, Window window)
    {
        if (!control.IsEffectivelyVisible || control.Bounds.Width < 4 || control.Bounds.Height < 4) return 0;
        const int Steps = 15;
        int inside = 0, missed = 0;
        for (var x = 0; x < Steps; x++)
        for (var y = 0; y < Steps; y++)
        {
            var point = control.TranslatePoint(new Point(control.Bounds.Width * (x + .5) / Steps, control.Bounds.Height * (y + .5) / Steps), window)!.Value;
            if (!new Rect(window.Bounds.Size).Contains(point)) continue;
            inside++;
            if (window.InputHitTest(point) is not Visual hit || !hit.GetSelfAndVisualAncestors().Contains(control)) missed++;
        }
        return inside == 0 ? 0 : (double)missed / inside;
    }
}
