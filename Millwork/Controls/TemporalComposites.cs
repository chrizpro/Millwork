using Avalonia;
using Avalonia.Controls;

namespace Millwork.Controls;

/// <summary>An inclusive date interval with independently nullable endpoints.</summary>
/// <param name="Start">The first day, or null when the range has no start.</param>
/// <param name="End">The last day, or null when the range has no end.</param>
public readonly record struct DateRange(DateTimeOffset? Start, DateTimeOffset? End);
/// <summary>Two date editors whose interval is validated and committed atomically.</summary>
public class DateRangeField : UserControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(DateRangeField);

    /// <summary>Identifies the external form validation message.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = FieldProperties.ErrorTextProperty.AddOwner<DateRangeField>();
    /// <summary>An error of your own, shown under the field.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    private readonly TextBlock _validationError = FieldMessage.Create();
    /// <summary>Minimum separation of nonempty endpoints, measured in calendar days.</summary>
    public static readonly StyledProperty<TimeSpan?> MinimumDurationProperty = AvaloniaProperty.Register<DateRangeField, TimeSpan?>(nameof(MinimumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>The shortest range people can choose, or null.</summary>
    public TimeSpan? MinimumDuration { get => GetValue(MinimumDurationProperty); set => SetValue(MinimumDurationProperty, value); }
    /// <summary>Maximum separation of nonempty endpoints, measured in calendar days.</summary>
    public static readonly StyledProperty<TimeSpan?> MaximumDurationProperty = AvaloniaProperty.Register<DateRangeField, TimeSpan?>(nameof(MaximumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>The longest range people can choose, or null.</summary>
    public TimeSpan? MaximumDuration { get => GetValue(MaximumDurationProperty); set => SetValue(MaximumDurationProperty, value); }
    /// <summary>Identifies the Value property.</summary>
    public static readonly StyledProperty<DateRange> ValueProperty = AvaloniaProperty.Register<DateRangeField, DateRange>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the IsReadOnly property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = FieldProperties.IsReadOnlyProperty.AddOwner<DateRangeField>();
    /// <summary>The range that was accepted.</summary>
    public DateRange Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Shows the range without letting people change it.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Defines the <see cref="AllowOpenEnded"/> property.</summary>
    public static readonly StyledProperty<bool> AllowOpenEndedProperty =
        AvaloniaProperty.Register<DateRangeField, bool>(nameof(AllowOpenEnded));
    /// <summary>Whether a range with only a start or only an end is accepted.</summary>
    public bool AllowOpenEnded { get => GetValue(AllowOpenEndedProperty); set => SetValue(AllowOpenEndedProperty, value); }
    /// <summary>The field for the first day. Set its label, limits and other options here.</summary>
    public DateTimeField Start { get; } = new() { Label = "Start", UseCalendar = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>The field for the last day. Set its label, limits and other options here.</summary>
    public DateTimeField End { get; } = new() { Label = "End", UseCalendar = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>Defines the <see cref="IsRangeUnavailable"/> property.</summary>
    public static readonly StyledProperty<Func<DateRange, bool>?> IsRangeUnavailableProperty =
        AvaloniaProperty.Register<DateRangeField, Func<DateRange, bool>?>(nameof(IsRangeUnavailable));
    /// <summary>Refuses a complete range, such as one that overlaps a booking.</summary>
    public Func<DateRange, bool>? IsRangeUnavailable { get => GetValue(IsRangeUnavailableProperty); set => SetValue(IsRangeUnavailableProperty, value); }
    /// <summary>Raised when a range is accepted.</summary>
    public event EventHandler? Accepted;
    /// <summary>Raised when changes are abandoned.</summary>
    public event EventHandler? Canceled;
    /// <summary>Defines the <see cref="ValidationMessage"/> property.</summary>
    public static readonly DirectProperty<DateRangeField, string?> ValidationMessageProperty =
        AvaloniaProperty.RegisterDirect<DateRangeField, string?>(nameof(ValidationMessage), owner => owner.ValidationMessage);
    private string? _validationMessage;
    /// <summary>Why the last attempt to apply the range was refused, or null.</summary>
    public string? ValidationMessage => _validationMessage;
    private void WriteValidationMessage(string? value) => SetAndRaise(ValidationMessageProperty, ref _validationMessage, value);
    private readonly TextBlock _error = FieldMessage.Create();
    /// <summary>Creates a <see cref="DateRangeField"/>.</summary>
    public DateRangeField()
    {
        var body = new StackPanel { Spacing = 8 };
        var editors = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*"), ColumnSpacing = 12 };
        editors.Children.Add(Start); Grid.SetColumn(End, 1); editors.Children.Add(End); body.Children.Add(editors);
        var actions = new StackPanel { Spacing = 8, Orientation = Avalonia.Layout.Orientation.Horizontal };
        var accept = new Button { Content = "Apply range" }; var cancel = new Button { Content = "Cancel", Variant = ButtonVariant.Text };
        actions.Children.Add(accept); actions.Children.Add(cancel); body.Children.Add(_error); body.Children.Add(_validationError); body.Children.Add(actions); Content = body;
        accept.Click += (_, _) => Accept(); cancel.Click += (_, _) => Cancel();
    }
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change); if (change.Property == ErrorTextProperty) { _validationError.Text = ErrorText; PseudoClasses.Set(":error", !string.IsNullOrWhiteSpace(ErrorText)); }
        if (change.Property == ValueProperty) Synchronize();
        if (change.Property == IsReadOnlyProperty) Start.IsReadOnly = End.IsReadOnly = IsReadOnly;
    }
    private void Synchronize() { Start.Cancel(); End.Cancel(); Start.SetCurrentValue(DateTimeField.SelectedDateProperty, Value.Start); End.SetCurrentValue(DateTimeField.SelectedDateProperty, Value.End); }
    /// <summary>Checks both ends together and keeps them. Returns false, with a message, when they do not make a valid range.</summary>
    public bool Accept()
    {
        if (IsReadOnly || !IsEffectivelyEnabled || Start.ValidationReason != SelectionValidationReason.None || End.ValidationReason != SelectionValidationReason.None) return false;
        var candidate = new DateRange(Start.IsEditing ? Start.DraftValue : Start.SelectedDate, End.IsEditing ? End.DraftValue : End.SelectedDate);
        if (candidate.Start is { } first && !Start.IsDateSelectable(first) || candidate.End is { } last && !End.IsDateSelectable(last))
        { WriteValidationMessage(_error.Text = "An endpoint is unavailable."); return false; }
        if (candidate.Start is { } from && candidate.End is { } to && (MinimumDuration is { } minimum && to.Date - from.Date < minimum || MaximumDuration is { } maximum && to.Date - from.Date > maximum))
        { WriteValidationMessage(_error.Text = "The range duration is outside the allowed bounds."); return false; }
        if (!AllowOpenEnded && (candidate.Start is null) != (candidate.End is null) || candidate.Start is { } start && candidate.End is { } end && start.Date > end.Date || IsRangeUnavailable?.Invoke(candidate) == true)
        { WriteValidationMessage(_error.Text = "Choose an ordered, available range."); return false; }
        SetCurrentValue(ValueProperty, candidate); Synchronize(); WriteValidationMessage(_error.Text = null); Accepted?.Invoke(this, EventArgs.Empty); return true;
    }
    /// <summary>Puts both ends back to the last accepted range.</summary>
    public void Cancel() { Synchronize(); WriteValidationMessage(_error.Text = null); Canceled?.Invoke(this, EventArgs.Empty); }
}
