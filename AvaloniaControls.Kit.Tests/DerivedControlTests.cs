using System.Reflection;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class DerivedControlTests
{
    /// <summary>
    /// A control finds its theme by its own type unless it says otherwise, so an app that derives from a control without a
    /// style key gets one that draws nothing.
    /// </summary>
    [AvaloniaFact]
    public void A_control_derived_from_a_kit_control_keeps_its_theme()
    {
        var bare = typeof(Dialog).Assembly.GetExportedTypes()
            .Where(type => type is { IsSealed: false, IsAbstract: false } && typeof(TemplatedControl).IsAssignableFrom(type))
            .Where(type => type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Any(c => c.IsPublic || c.IsFamily))
            .Where(type => type.GetProperty("StyleKeyOverride", BindingFlags.Instance | BindingFlags.NonPublic)!.DeclaringType == typeof(StyledElement))
            .Select(type => type.Name).Order().ToArray();
        Assert.True(bare.Length == 0, "These controls lose their theme when an app derives from them: " + string.Join(", ", bare));
    }
}
