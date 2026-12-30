using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// The focus properties <see cref="Dialog"/>, <see cref="Sheet"/> and <see cref="NavigationDrawer"/> share.
/// Each adds itself as an owner, so the property, its default and its meaning are the same on all three.
/// </summary>
public sealed class ModalFocusProperties : AvaloniaObject
{
    private ModalFocusProperties() { }

    /// <summary>Whether Tab and Shift+Tab stay within the open surface. On by default.</summary>
    public static readonly StyledProperty<bool> TrapFocusProperty =
        AvaloniaProperty.Register<ModalFocusProperties, bool>("TrapFocus", true);

    /// <summary>Whether closing returns focus to where it was, or to <see cref="FinalFocusControlProperty"/>. On by default.</summary>
    public static readonly StyledProperty<bool> RestoreFocusProperty =
        AvaloniaProperty.Register<ModalFocusProperties, bool>("RestoreFocus", true);

    /// <summary>The first thing to focus when the surface opens.</summary>
    public static readonly StyledProperty<Control?> InitialFocusControlProperty =
        AvaloniaProperty.Register<ModalFocusProperties, Control?>("InitialFocusControl");

    /// <summary>What to focus when the surface closes.</summary>
    public static readonly StyledProperty<Control?> FinalFocusControlProperty =
        AvaloniaProperty.Register<ModalFocusProperties, Control?>("FinalFocusControl");
}
