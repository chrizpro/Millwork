using Avalonia;
using Avalonia.Controls;

namespace Millwork.Controls;

/// <summary>Two times of day. Either end can be open.</summary>
/// <param name="Start">The first time, or null when the range has no start.</param>
/// <param name="End">The last time, or null when the range has no end.</param>
public readonly record struct TimeRange(TimeSpan? Start, TimeSpan? End);
/// <summary>Two moments, each with its own offset from UTC. Either end can be open.</summary>
/// <param name="Start">The first moment, or null when the range has no start.</param>
/// <param name="End">The last moment, or null when the range has no end.</param>
public readonly record struct DateTimeRange(DateTimeOffset? Start, DateTimeOffset? End);
/// <summary>A time-of-day interval, optionally crossing midnight.</summary>
public class TimeRangeField : UserControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(TimeRangeField);

    /// <summary>Identifies the external form validation message.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = FieldProperties.ErrorTextProperty.AddOwner<TimeRangeField>();
    /// <summary>An error of your own, shown under the field.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    private readonly TextBlock _validationError = FieldMessage.Create();
    /// <summary>Identifies the Value property.</summary>
    public static readonly StyledProperty<TimeRange> ValueProperty = AvaloniaProperty.Register<TimeRangeField, TimeRange>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the IsReadOnly property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = FieldProperties.IsReadOnlyProperty.AddOwner<TimeRangeField>();
    /// <summary>The range that was accepted.</summary>
    public TimeRange Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Shows the range without letting people change it.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Defines the <see cref="AllowOvernight"/> property.</summary>
    public static readonly StyledProperty<bool> AllowOvernightProperty =
        AvaloniaProperty.Register<TimeRangeField, bool>(nameof(AllowOvernight), true);
    /// <summary>Whether the end may be earlier than the start, meaning the next day. On by default.</summary>
    public bool AllowOvernight { get => GetValue(AllowOvernightProperty); set => SetValue(AllowOvernightProperty, value); }
    /// <summary>Defines the <see cref="MinimumDuration"/> property.</summary>
    public static readonly StyledProperty<TimeSpan?> MinimumDurationProperty = AvaloniaProperty.Register<TimeRangeField, TimeSpan?>(nameof(MinimumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>The shortest range people can choose, or null.</summary>
    public TimeSpan? MinimumDuration { get => GetValue(MinimumDurationProperty); set => SetValue(MinimumDurationProperty, value); }
    /// <summary>Defines the <see cref="MaximumDuration"/> property.</summary>
    public static readonly StyledProperty<TimeSpan?> MaximumDurationProperty = AvaloniaProperty.Register<TimeRangeField, TimeSpan?>(nameof(MaximumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>The longest range people can choose, or null.</summary>
    public TimeSpan? MaximumDuration { get => GetValue(MaximumDurationProperty); set => SetValue(MaximumDurationProperty, value); }
    /// <summary>The field for the first time. Set its label, limits and other options here.</summary>
    public TimeField Start { get; } = new() { Label = "Start time", Is24Hour = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>The field for the last time. Set its label, limits and other options here.</summary>
    public TimeField End { get; } = new() { Label = "End time", Is24Hour = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>Raised when a range is accepted.</summary>
    public event EventHandler? Accepted;
    /// <summary>Raised when changes are abandoned.</summary>
    public event EventHandler? Canceled;
    /// <summary>Defines the <see cref="ValidationMessage"/> property.</summary>
    public static readonly DirectProperty<TimeRangeField, string?> ValidationMessageProperty =
        AvaloniaProperty.RegisterDirect<TimeRangeField, string?>(nameof(ValidationMessage), owner => owner.ValidationMessage);
    private string? _validationMessage;
    /// <summary>Why the last attempt to apply the range was refused, or null.</summary>
    public string? ValidationMessage => _validationMessage;
    private void WriteValidationMessage(string? value) => SetAndRaise(ValidationMessageProperty, ref _validationMessage, value);
    private readonly TextBlock _error = FieldMessage.Create();
    /// <summary>Creates a <see cref="TimeRangeField"/>.</summary>
    public TimeRangeField()
    {
        var body = new StackPanel { Spacing = 8 }; body.Children.Add(Start); body.Children.Add(End); body.Children.Add(_error); body.Children.Add(_validationError);
        var actions = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
        var accept = new Button { Content = "Apply time range" }; var cancel = new Button { Content = "Cancel", Variant = ButtonVariant.Text };
        accept.Click += (_, _) => Accept(); cancel.Click += (_, _) => Cancel(); actions.Children.Add(accept); actions.Children.Add(cancel); body.Children.Add(actions); Content = body;
    }
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    { base.OnPropertyChanged(change); if (change.Property == ErrorTextProperty) { _validationError.Text = ErrorText; PseudoClasses.Set(":error", !string.IsNullOrWhiteSpace(ErrorText)); } if (change.Property == ValueProperty) Synchronize(); if (change.Property == IsReadOnlyProperty) Start.IsReadOnly = End.IsReadOnly = IsReadOnly; }
    private void Synchronize() { Start.Cancel(); End.Cancel(); Start.SetCurrentValue(TimeField.SelectedTimeProperty, Value.Start); End.SetCurrentValue(TimeField.SelectedTimeProperty, Value.End); }
    /// <summary>Checks both ends together and keeps them. Returns false, with a message, when they do not make a valid range.</summary>
    public bool Accept()
    {
        if (IsReadOnly || !IsEffectivelyEnabled || Start.ValidationReason != SelectionValidationReason.None || End.ValidationReason != SelectionValidationReason.None) return false;
        var candidate = new TimeRange(Start.IsEditing ? Start.DraftValue : Start.SelectedTime, End.IsEditing ? End.DraftValue : End.SelectedTime);
        if ((candidate.Start is null) != (candidate.End is null)) return Reject("Complete both endpoints.");
        if (candidate.Start is { } start && candidate.End is { } end)
        {
            if (!Start.IsTimeSelectable(start) || !End.IsTimeSelectable(end)) return Reject("An endpoint is unavailable.");
            var duration = end - start; if (duration < TimeSpan.Zero) { if (!AllowOvernight) return Reject("The end must follow the start."); duration += TimeSpan.FromDays(1); }
            if (MinimumDuration is { } min && duration < min || MaximumDuration is { } max && duration > max) return Reject("The duration is outside the allowed bounds.");
        }
        SetCurrentValue(ValueProperty, candidate); Synchronize(); WriteValidationMessage(_error.Text = null); Accepted?.Invoke(this, EventArgs.Empty); return true;
    }
    private bool Reject(string message) { WriteValidationMessage(_error.Text = message); return false; }
    /// <summary>Puts both ends back to the last accepted range.</summary>
    public void Cancel() { Synchronize(); WriteValidationMessage(_error.Text = null); Canceled?.Invoke(this, EventArgs.Empty); }
}
/// <summary>An interval of instants. Each endpoint is a date field that includes the time of day.</summary>
public class DateTimeRangeField : UserControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(DateTimeRangeField);

    /// <summary>Identifies the external form validation message.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = FieldProperties.ErrorTextProperty.AddOwner<DateTimeRangeField>();
    /// <summary>An error of your own, shown under the field.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    private readonly TextBlock _validationError = FieldMessage.Create();
    /// <summary>Identifies the Value property.</summary>
    public static readonly StyledProperty<DateTimeRange> ValueProperty = AvaloniaProperty.Register<DateTimeRangeField, DateTimeRange>(nameof(Value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the IsReadOnly property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = FieldProperties.IsReadOnlyProperty.AddOwner<DateTimeRangeField>();
    /// <summary>The range that was accepted.</summary>
    public DateTimeRange Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Shows the range without letting people change it.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Defines the <see cref="MinimumDuration"/> property.</summary>
    public static readonly StyledProperty<TimeSpan?> MinimumDurationProperty = AvaloniaProperty.Register<DateTimeRangeField, TimeSpan?>(nameof(MinimumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>The shortest range people can choose, or null.</summary>
    public TimeSpan? MinimumDuration { get => GetValue(MinimumDurationProperty); set => SetValue(MinimumDurationProperty, value); }
    /// <summary>Defines the <see cref="MaximumDuration"/> property.</summary>
    public static readonly StyledProperty<TimeSpan?> MaximumDurationProperty = AvaloniaProperty.Register<DateTimeRangeField, TimeSpan?>(nameof(MaximumDuration), validate: value => value is null || value >= TimeSpan.Zero);
    /// <summary>The longest range people can choose, or null.</summary>
    public TimeSpan? MaximumDuration { get => GetValue(MaximumDurationProperty); set => SetValue(MaximumDurationProperty, value); }
    /// <summary>The field for the first moment. Set its label, limits and other options here.</summary>
    public DateTimeField Start { get; } = new() { Label = "Start", IncludeTime = true, UseCalendar = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>The field for the last moment. Set its label, limits and other options here.</summary>
    public DateTimeField End { get; } = new() { Label = "End", IncludeTime = true, UseCalendar = true, UseTextEntry = true, RequireConfirmation = true };
    /// <summary>Raised when a range is accepted.</summary>
    public event EventHandler? Accepted;
    /// <summary>Raised when changes are abandoned.</summary>
    public event EventHandler? Canceled;
    /// <summary>Defines the <see cref="ValidationMessage"/> property.</summary>
    public static readonly DirectProperty<DateTimeRangeField, string?> ValidationMessageProperty =
        AvaloniaProperty.RegisterDirect<DateTimeRangeField, string?>(nameof(ValidationMessage), owner => owner.ValidationMessage);
    private string? _validationMessage;
    /// <summary>Why the last attempt to apply the range was refused, or null.</summary>
    public string? ValidationMessage => _validationMessage;
    private void WriteValidationMessage(string? value) => SetAndRaise(ValidationMessageProperty, ref _validationMessage, value);
    private readonly TextBlock _error = FieldMessage.Create();
    /// <summary>Creates a <see cref="DateTimeRangeField"/>.</summary>
    public DateTimeRangeField()
    {
        var body = new StackPanel { Spacing = 8 }; body.Children.Add(Start); body.Children.Add(End); body.Children.Add(_error); body.Children.Add(_validationError);
        var actions = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
        var accept = new Button { Content = "Apply date-time range" }; var cancel = new Button { Content = "Cancel", Variant = ButtonVariant.Text };
        accept.Click += (_, _) => Accept(); cancel.Click += (_, _) => Cancel(); actions.Children.Add(accept); actions.Children.Add(cancel); body.Children.Add(actions); Content = body;
    }
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    { base.OnPropertyChanged(change); if (change.Property == ErrorTextProperty) { _validationError.Text = ErrorText; PseudoClasses.Set(":error", !string.IsNullOrWhiteSpace(ErrorText)); } if (change.Property == ValueProperty) Synchronize(); if (change.Property == IsReadOnlyProperty) Start.IsReadOnly = End.IsReadOnly = IsReadOnly; }
    private void Synchronize() { Start.Cancel(); End.Cancel(); Start.SetCurrentValue(DateTimeField.SelectedDateProperty, Value.Start); End.SetCurrentValue(DateTimeField.SelectedDateProperty, Value.End); }
    /// <summary>Checks both ends together and keeps them. Returns false, with a message, when they do not make a valid range.</summary>
    public bool Accept()
    {
        if (IsReadOnly || !IsEffectivelyEnabled || Start.ValidationReason != SelectionValidationReason.None || End.ValidationReason != SelectionValidationReason.None) return false;
        var start = Start.IsEditing ? Start.DraftValue : Start.SelectedDate;
        var end = End.IsEditing ? End.DraftValue : End.SelectedDate;
        if (start is { } first && !Start.IsDateSelectable(first) || end is { } last && !End.IsDateSelectable(last))
        { WriteValidationMessage(_error.Text = "An endpoint is unavailable."); return false; }
        if ((start is null) != (end is null) || start is { } from && end is { } to && (to < from || MinimumDuration is { } min && to - from < min || MaximumDuration is { } max && to - from > max))
        { WriteValidationMessage(_error.Text = "Choose an ordered interval within the duration bounds."); return false; }
        SetCurrentValue(ValueProperty, new(start, end)); Synchronize(); WriteValidationMessage(_error.Text = null); Accepted?.Invoke(this, EventArgs.Empty); return true;
    }
    /// <summary>Puts both ends back to the last accepted range.</summary>
    public void Cancel() { Synchronize(); WriteValidationMessage(_error.Text = null); Canceled?.Invoke(this, EventArgs.Empty); }
}
