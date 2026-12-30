using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A multiline <see cref="TextField"/> with the same label, validation and supporting-text contract.</summary>
[PseudoClasses(":multiline")]
public class TextArea : TextField
{
    /// <summary>Identifies the AutoSize property.</summary>
    public static readonly StyledProperty<bool> AutoSizeProperty = AvaloniaProperty.Register<TextArea, bool>(nameof(AutoSize));
    /// <summary>Identifies the MinRows property.</summary>
    public static readonly StyledProperty<int> MinRowsProperty = AvaloniaProperty.Register<TextArea, int>(nameof(MinRows), 3, coerce: (_, value) => Math.Max(1, value));
    /// <summary>Identifies the MaxRows property.</summary>
    public static readonly StyledProperty<int> MaxRowsProperty = AvaloniaProperty.Register<TextArea, int>(nameof(MaxRows), 10, coerce: (_, value) => Math.Max(1, value));
    /// <summary>Grows with the text, from <see cref="MinRows"/> to <see cref="MaxRows"/> lines, and scrolls after that. Off, the area keeps the height it is given.</summary>
    public bool AutoSize { get => GetValue(AutoSizeProperty); set => SetValue(AutoSizeProperty, value); }
    /// <summary>Fewest lines shown while <see cref="AutoSize"/> is on. Three by default.</summary>
    public int MinRows { get => GetValue(MinRowsProperty); set => SetValue(MinRowsProperty, value); }
    /// <summary>Most lines shown while <see cref="AutoSize"/> is on, before the text scrolls. Ten by default.</summary>
    public int MaxRows { get => GetValue(MaxRowsProperty); set => SetValue(MaxRowsProperty, value); }
    private IDisposable? _rows;

    /// <summary>Keeps the number of rows up to date.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == AutoSizeProperty || change.Property == MinRowsProperty || change.Property == MaxRowsProperty) UpdateRows();
    }
    private void UpdateRows()
    {
        // The text box already knows how to be some number of lines tall; a value set on it directly wins.
        _rows?.Dispose();
        _rows = null;
        if (!AutoSize) return;
        var least = SetValue(MinLinesProperty, MinRows, Avalonia.Data.BindingPriority.Style);
        var most = SetValue(MaxLinesProperty, Math.Max(MinRows, MaxRows), Avalonia.Data.BindingPriority.Style);
        _rows = new Rows(least, most);
    }
    private sealed class Rows(IDisposable? least, IDisposable? most) : IDisposable { public void Dispose() { least?.Dispose(); most?.Dispose(); } }
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(TextArea);

    /// <summary>Creates a multiline text area.</summary>
    public TextArea()
    {
        AcceptsReturn = true;
        TextWrapping = Avalonia.Media.TextWrapping.Wrap;
        PseudoClasses.Set(":multiline", true);
    }
}

