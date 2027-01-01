using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;

namespace Millwork.Tests.Usage;

/// <summary>Goes through every control with the Tab key, in an application that also has FluentTheme, as the guide says to set it up.</summary>
public class FocusTests
{
    // An open context menu is itself focused until an arrow key marks one of its items.
    public static IEnumerable<object[]> Controls() => ((IEnumerable<object[]>)LeakTests.Controls()).Where(row => (Type)row[0] != typeof(Millwork.Controls.ContextMenu));

    [AvaloniaTheory]
    [MemberData(nameof(Controls))]
    public void Focus_shows_once_and_in_our_own_way(Type type)
    {
        var control = (Control)Activator.CreateInstance(type)!; if (control is Tabs tabs) tabs.Items.Add(new Tab { Header = "One" });
        if (control is ItemsControl { ItemsSource: null, Items.Count: 0 } list) list.ItemsSource = new[] { "One", "Two" };
        using var person = new Person(new StackPanel { Margin = new(20), Children = { control } }, 500, 700); Person.Wait(20);
        var wrong = new List<string>(); var seen = new HashSet<object>(); var plain = Picture(person);
        for (var i = 0; i < 14; i++)
        {
            person.Key(PhysicalKey.Tab); if (person.Window.FocusManager!.GetFocusedElement() is not Control focused || !seen.Add(focused)) break;
            var name = $"{focused.GetType().Name} {focused.Name}";
            if (focused.Bounds.Width < 1 || focused.Bounds.Height < 1) { wrong.Add($"{name} has no size"); continue; }
            var rings = person.Window.GetVisualDescendants().OfType<AdornerLayer>().SelectMany(layer => layer.Children).Where(ring => ring.IsVisible && ring is Border { BorderThickness.Left: > 0 } or Border { Child: Border }).ToArray();
            if (rings.Any(ring => ring.Name != "MillworkFocusRing")) wrong.Add($"{name} has the frame of the base theme");
            else if (rings.Length == 0) { Person.Wait(250); if (Picture(person).SequenceEqual(plain)) wrong.Add($"{name} does not show that it has the focus"); }
        }

        Assert.True(wrong.Count == 0, $"{type.Name}: {string.Join("; ", wrong)}");
    }

    private static byte[] Picture(Person person) { Person.Settle(); using var frame = person.Window.CaptureRenderedFrame()!; using var into = new MemoryStream(); frame.Save(into); return into.ToArray(); }
}
