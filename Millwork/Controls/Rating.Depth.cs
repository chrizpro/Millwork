using System.Globalization;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

namespace Millwork.Controls;

public partial class Rating
{
    /// <summary>Identifies the Precision property.</summary>
    public static readonly StyledProperty<double> PrecisionProperty = AvaloniaProperty.Register<Rating, double>(nameof(Precision), 1d,
        validate: value => double.IsFinite(value) && value > 0 && value <= 1);
    /// <summary>Identifies the HighlightSelectedOnly property.</summary>
    public static readonly StyledProperty<bool> HighlightSelectedOnlyProperty = AvaloniaProperty.Register<Rating, bool>(nameof(HighlightSelectedOnly));
    /// <summary>Identifies the EmptySymbolGeometry property.</summary>
    public static readonly StyledProperty<Geometry?> EmptySymbolGeometryProperty = AvaloniaProperty.Register<Rating, Geometry?>(nameof(EmptySymbolGeometry));
    /// <summary>Identifies the ValueTextFormatter property.</summary>
    public static readonly StyledProperty<Func<double, string>?> ValueTextFormatterProperty = AvaloniaProperty.Register<Rating, Func<double, string>?>(nameof(ValueTextFormatter));
    /// <summary>Identifies the HoverValue property.</summary>
    public static readonly DirectProperty<Rating, double?> HoverValueProperty = AvaloniaProperty.RegisterDirect<Rating, double?>(nameof(HoverValue), owner => owner.HoverValue);
    /// <summary>Identifies the ValueText property.</summary>
    public static readonly DirectProperty<Rating, string> ValueTextProperty = AvaloniaProperty.RegisterDirect<Rating, string>(nameof(ValueText), owner => owner.ValueText);
    /// <summary>The smallest step people can choose, between zero and one. A value set by the app is not rounded to it.</summary>
    public double Precision { get => GetValue(PrecisionProperty); set => SetValue(PrecisionProperty, value); }
    /// <summary>Fills only the chosen star, not the ones before it.</summary>
    public bool HighlightSelectedOnly { get => GetValue(HighlightSelectedOnlyProperty); set => SetValue(HighlightSelectedOnlyProperty, value); }
    /// <summary>The shape of an empty star. When null, the same shape as a filled one.</summary>
    public Geometry? EmptySymbolGeometry { get => GetValue(EmptySymbolGeometryProperty); set => SetValue(EmptySymbolGeometryProperty, value); }
    /// <summary>Writes the score as words, such as "Good", for the label and for screen readers.</summary>
    public Func<double, string>? ValueTextFormatter { get => GetValue(ValueTextFormatterProperty); set => SetValue(ValueTextFormatterProperty, value); }
    /// <summary>The score under the pointer, or null.</summary>
    public double? HoverValue => _hoverValue;
    private void WriteHoverValue(double? value) { if (SetAndRaise(HoverValueProperty, ref _hoverValue, value)) { HoverChanged?.Invoke(this, EventArgs.Empty); UpdateStars(); } }
    /// <summary>The score as text, such as "4 of 5".</summary>
    public string ValueText => ValueTextFormatter?.Invoke(Value) ?? $"{Value.ToString("0.##", CultureInfo.CurrentCulture)} of {Maximum}";
    private string? _reportedText;
    private void ReportText()
    {
        var text = ValueText; if (text == _reportedText) return;
        var before = _reportedText ?? ""; _reportedText = text; RaisePropertyChanged(ValueTextProperty, before, text);
    }
    /// <summary>Raised when the pointer moves to another score.</summary>
    public event EventHandler? HoverChanged;
    private double? _hoverValue;
    private double RatingStep => Precision == 1 && AllowHalf ? 0.5 : Precision;

    // The stars are drawn again whenever the score changes. A finger lands and presses in one go, before the next layout.
    private void ArrangeStars()
    {
        if (_stars is { IsArrangeValid: false }) _stars.UpdateLayout();
    }

    private double RatingAt(Point point)
    {
        if (_stars is null) return Value;
        ArrangeStars();
        for (var i = 0; i < _stars.Children.Count; i++)
        {
            var bounds = _stars.Children[i].Bounds;
            if (point.X <= bounds.Right)
            {
                var fraction = Math.Clamp((point.X - bounds.Left) / Math.Max(1, bounds.Width), 0, 1);
                return Math.Clamp(Math.Ceiling((i + fraction) / RatingStep) * RatingStep, RatingStep, Maximum);
            }
        }
        return Maximum;
    }

    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (!IsReadOnly && IsEffectivelyEnabled && _stars is not null) WriteHoverValue(RatingAt(e.GetPosition(_stars)));
    }
    /// <inheritdoc/>
    protected override void OnPointerExited(PointerEventArgs e) { base.OnPointerExited(e); WriteHoverValue(null); }
}
