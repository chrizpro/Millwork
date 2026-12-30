using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AvaloniaControls.Kit.Controls;

public abstract partial class PickerField
{
    private static readonly string[] BoxParts = ["PART_Picker", "PART_Calendar", "PART_Time", "PART_Digital", "PART_TextEntry"];

    private static readonly AvaloniaProperty[] BoxProperties =
        [BackgroundProperty, BorderBrushProperty, BorderThicknessProperty, CornerRadiusProperty];

    private readonly Dictionary<(Control Box, AvaloniaProperty Property), IDisposable> _boxValues = [];
    private Control[] _boxes = [];

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        foreach (var value in _boxValues.Values) value.Dispose();
        _boxValues.Clear();
        _boxes = [.. BoxParts.Select(name => e.NameScope.Find<Control>(name)).OfType<Control>()];
        foreach (var property in BoxProperties) ForwardToBoxes(property);
    }

    // The box is the framework's own picker, which gets its look from whichever theme the application uses.
    // A template binding would replace that look with this control's empty defaults, so a value is passed on
    // only once one has been set. Template priority leaves the error styles in charge of the border.
    private void ForwardToBoxes(AvaloniaProperty property)
    {
        foreach (var box in _boxes)
        {
            if (_boxValues.Remove((box, property), out var previous)) previous.Dispose();
            if (IsSet(property) && box.SetValue(property, GetValue(property), BindingPriority.Template) is { } value)
                _boxValues[(box, property)] = value;
        }
    }
}
