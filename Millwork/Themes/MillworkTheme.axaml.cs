using Avalonia.Styling;

namespace Millwork.Themes;

/// <summary>
/// The Millwork theme. Add it to your application's styles, after whichever base theme
/// styles the built-in Avalonia controls:
/// <code>
/// &lt;Application.Styles&gt;
///     &lt;FluentTheme /&gt;
///     &lt;mw:MillworkTheme /&gt;
/// &lt;/Application.Styles&gt;
/// </code>
/// This brings in the design tokens and the control themes for every control in the library.
/// Override any token by declaring a resource with the same key in your own application resources.
/// </summary>
public class MillworkTheme : Styles
{
    static MillworkTheme() => Adaptive.MillworkAdaptive.Start();
}
