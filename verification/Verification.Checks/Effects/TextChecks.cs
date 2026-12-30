using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AvaloniaControls.Verification.Effects;

/// <summary>
/// Checks that the text settings every control inherits, <c>Foreground</c>, <c>FontSize</c>, <c>FontWeight</c> and
/// <c>FontFamily</c>, reach the text it draws.
/// </summary>
public static class TextChecks
{
    private static readonly (string Name, AvaloniaProperty Property, object Value)[] Settings =
    [
        ("Foreground", TemplatedControl.ForegroundProperty, Brushes.Lime),
        ("FontSize", TemplatedControl.FontSizeProperty, 26d),
        ("FontWeight", TemplatedControl.FontWeightProperty, FontWeight.Black),
        ("FontFamily", TemplatedControl.FontFamilyProperty, new FontFamily("Courier New")),
    ];

    private const string Children = "Its text is in items or controls inside it, which have a look of their own. Style those.";
    private const string Weight = "Only the heading is heavier. The control's own weight would reach its content too.";

    /// <summary>Settings a control does not use, and why.</summary>
    private static readonly (string Components, string Settings, string Reason)[] Exceptions =
    [
        ("ActionSheet AvatarGroup BadgeDecorator Breadcrumb ButtonGroup ColorPicker ContextMenu DateRangeField DateTimeRangeField Form List MenuFlyoutPresenter PickList SegmentedControl SelectionSheet Sheet SpeedDial Timeline TimeRangeField Tree TreeGrid ChartLegend", "Foreground FontSize FontWeight FontFamily", Children),
        ("Accordion", "Foreground FontWeight", Children),
        ("AccordionItem StepItem", "FontWeight", Weight),
        ("TimelineItem", "Foreground", "Colors the heading. The body under it stays quieter."),
        ("Slider", "Foreground", "Colors the value beside the label, which this example does not show."),
        ("DateTimeField TimeField", "Foreground", "Colors the chosen value. The example is empty, and its prompts stay quiet."),
        ("TreeSelect", "Foreground", "Colors the chosen node. The example is empty, and its prompt stays quiet."),
    ];

    public static int Run()
    {
        var failures = 0;
        var tested = 0;
        foreach (var definition in ComponentCatalog.All.Where(c => typeof(TemplatedControl).IsAssignableFrom(c.Type)))
        {
            var plain = Shoot(definition, null, out var text);
            if (text.Length == 0) continue;
            var ignored = Settings.Where(s => !Exceptions.Any(e => e.Components.Split(' ').Contains(definition.Name) && e.Settings.Split(' ').Contains(s.Name))).Where(s => { tested++; return Shoot(definition, s, out _).LooksLike(plain); }).Select(s => s.Name).ToArray();
            if (ignored.Length == 0) continue;
            failures += ignored.Length;
            Console.WriteLine($"{definition.Name} ignores {string.Join(", ", ignored)}. It shows “{(text.Length > 70 ? text[..70] + "…" : text)}”.");
        }
        Console.WriteLine($"{tested} inherited text settings checked; {failures} ignored.");
        return failures == 0 ? 0 : 1;
    }

    private static Picture Shoot(ComponentDefinition definition, (string Name, AvaloniaProperty Property, object Value)? setting, out string text)
    {
        var read = "";
        var picture = (Picture)Stage.Run(definition.Create(), false, c =>
        {
            if (setting is { } s) ((TemplatedControl)c).SetValue(s.Property, s.Value);
        }, scene =>
        {
            if (scene.Control is global::AvaloniaControls.Kit.Controls.Sheet sheet) sheet.IsOpen = true;
            if (scene.Control is global::AvaloniaControls.Kit.Controls.Dialog dialog) dialog.IsOpen = true;
            var shot = scene.Picture();
            read = scene.Text();
            return shot;
        })!;
        text = read;
        return picture;
    }
}
