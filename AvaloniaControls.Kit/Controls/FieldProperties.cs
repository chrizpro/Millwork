using Avalonia;

namespace AvaloniaControls.Kit.Controls;

/// <summary>
/// The properties every field shares. Each field adds itself as an owner, so <c>TextField.ErrorTextProperty</c>
/// and <c>Dropdown.ErrorTextProperty</c> are the same property.
/// </summary>
/// <remarks>
/// Fields keep the base classes that give them their behavior, such as <c>TextBox</c> and <c>ComboBox</c>, so
/// the properties are shared here instead of through a base class. To use them on a field of your own, call
/// <c>AddOwner</c>; validation then shows its message in that field's <see cref="ErrorTextProperty"/>.
/// </remarks>
public sealed class FieldProperties : AvaloniaObject
{
    private FieldProperties() { }

    /// <summary>Caption of the field.</summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<FieldProperties, string?>("Label");

    /// <summary>Guidance shown with the field.</summary>
    public static readonly StyledProperty<string?> HelperTextProperty =
        AvaloniaProperty.Register<FieldProperties, string?>("HelperText");

    /// <summary>Validation message. While it has text the field shows its error appearance.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty =
        AvaloniaProperty.Register<FieldProperties, string?>("ErrorText");

    /// <summary>Whether the value can be read but not changed.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<FieldProperties, bool>("IsReadOnly");
}
