namespace AvaloniaControls.Kit.Controls;

/// <summary>Origin of an accepted edit.</summary>
public enum InputChangeSource
{
    /// <summary>Code changed it.</summary>
    Programmatic,
    /// <summary>A mouse, a pen or a finger.</summary>
    Pointer,
    /// <summary>A key, such as an arrow.</summary>
    Keyboard,
    /// <summary>A wheel in a picker, or the mouse wheel.</summary>
    Wheel,
    /// <summary>A shortcut button in the picker.</summary>
    Shortcut,
    /// <summary>Typing in the field.</summary>
    Text,
}

/// <summary>Machine-readable reason a picker request cannot be accepted.</summary>
public enum SelectionValidationReason
{
    /// <summary>Nothing is wrong.</summary>
    None,
    /// <summary>Only part of the value has been typed.</summary>
    Incomplete,
    /// <summary>What was typed cannot be read as a value.</summary>
    InvalidText,
    /// <summary>The value is before the earliest one allowed.</summary>
    BeforeMinimum,
    /// <summary>The value is after the latest one allowed.</summary>
    AfterMaximum,
    /// <summary>The value is within the limits, but it is one of those ruled out.</summary>
    Excluded,
    /// <summary>The value is not a possible date or time.</summary>
    InvalidRange,
}

/// <summary>Validation feedback, independently of application-provided error text.</summary>
public sealed class SelectionValidationEventArgs(SelectionValidationReason reason, string? message) : EventArgs
{
    /// <summary>Which rule the draft breaks, or <see cref="SelectionValidationReason.None"/>.</summary>
    public SelectionValidationReason Reason { get; } = reason;
    /// <summary>What the field tells the person, or null.</summary>
    public string? Message { get; } = message;
}

/// <summary>A labeled, lazily computed picker shortcut. Null means clear.</summary>
/// <param name="Label">What the button says.</param>
/// <param name="GetValue">Works out the value when the button is pressed, so "Today" is always today.</param>
/// <param name="Accept">Whether the value is accepted at once, or only put in the draft.</param>
public sealed record PickerShortcut<T>(string Label, Func<T?> GetValue, bool Accept = true) where T : struct;

/// <summary>Preview or acceptance context for a nullable picker value.</summary>
public sealed class PickerValueEventArgs<T>(T? previousValue, T? value, InputChangeSource source, string? shortcut = null) : EventArgs where T : struct
{
    /// <summary>The value before the change.</summary>
    public T? PreviousValue { get; } = previousValue;
    /// <summary>The value after the change.</summary>
    public T? Value { get; } = value;
    /// <summary>How the change was made.</summary>
    public InputChangeSource Source { get; } = source;
    /// <summary>The label of the shortcut that was used, or null.</summary>
    public string? Shortcut { get; } = shortcut;
}
