#region field
using Avalonia;
using Avalonia.Data;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;

namespace MyApp;

public enum Priority { Low, Normal, High }

public class PriorityField : PickerField
{
    public static readonly StyledProperty<Priority?> ValueProperty =
        AvaloniaProperty.Register<PriorityField, Priority?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay);

    // Rules check this property without the view having to say so.
    static PriorityField() =>
        Validation.ValuePropertyProperty.OverrideDefaultValue<PriorityField>(ValueProperty);

    public static IReadOnlyList<Priority> Choices { get; } = Enum.GetValues<Priority>();

    /// <summary>The chosen priority, or null.</summary>
    public Priority? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
}
#endregion
