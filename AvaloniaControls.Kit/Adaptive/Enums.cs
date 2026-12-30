namespace AvaloniaControls.Kit.Adaptive;

/// <summary>
/// How much horizontal room a control has to work with, from the width of the window it is in.
/// </summary>
/// <remarks>
/// This is about the width of the window, not about the device. A phone, a narrow desktop window and a small browser window are all compact.
/// </remarks>
public enum FormFactor
{
    /// <summary>A single-column layout. Phones, snapped windows, narrow frames.</summary>
    Compact,

    /// <summary>Room for two columns. Tablets in portrait, half-screen windows.</summary>
    Medium,

    /// <summary>A full desktop window. The default when there is nothing to measure.</summary>
    Expanded,
}

/// <summary>What the person is most recently driving the application with.</summary>
/// <remarks>
/// Kept for each window, from the last pointer event. A laptop with a touch screen changes between the two as people use it.
/// </remarks>
public enum InputMode
{
    /// <summary>A mouse, trackpad or pen. Hover exists.</summary>
    Pointer,

    /// <summary>A finger. Hover does not exist, and 44px is the minimum target.</summary>
    Touch,
}

/// <summary>How a <see cref="Controls.Dropdown"/> presents its list.</summary>
public enum DropdownPresentation
{
    /// <summary>A sheet when the window is <see cref="FormFactor.Compact"/>, otherwise a popup.</summary>
    Auto,

    /// <summary>Always the anchored popup, whatever the window size.</summary>
    Popup,

    /// <summary>Always the bottom sheet, whatever the window size.</summary>
    Sheet,
}
