using Avalonia.Data.Converters;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Primitives;

/// <summary>
/// The font behind the arrows and marks in the Kit's own templates: ‹ › « » ⌃ ⌄ ↑ ↓ ↔ ↕ ✓ ● … and play and pause.
/// </summary>
/// <remarks>
/// Few text fonts have these symbols, and a browser has no other font to take them from. Set this font on text that uses one.
/// </remarks>
public static class KitSymbols
{
    internal const string Mask = "●";

    /// <summary>The symbol font.</summary>
    public static FontFamily Font { get; } = new("avares://AvaloniaControls.Kit/Assets/KitSymbols.ttf#Kit Symbols");

    /// <summary>Gives this font to a mask dot and leaves any other text in the font around it.</summary>
    public static readonly IValueConverter ForMask =
        new FuncValueConverter<string?, object?>(text => text == Mask ? Font : Avalonia.AvaloniaProperty.UnsetValue);
}
