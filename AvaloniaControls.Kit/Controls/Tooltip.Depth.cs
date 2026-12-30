using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Controls;

public partial class Tooltip
{
    /// <summary>Defines the <see cref="ShowOnFocus"/> property.</summary>
    public static readonly StyledProperty<bool> ShowOnFocusProperty =
        AvaloniaProperty.Register<Tooltip, bool>(nameof(ShowOnFocus), true);
    /// <summary>Whether the tip shows when its target gets keyboard focus.</summary>
    public bool ShowOnFocus { get => GetValue(ShowOnFocusProperty); set => SetValue(ShowOnFocusProperty, value); }
    /// <summary>Defines the <see cref="LeaveDelay"/> property.</summary>
    public static readonly StyledProperty<int> LeaveDelayProperty =
        AvaloniaProperty.Register<Tooltip, int>(nameof(LeaveDelay), 150);
    /// <summary>How long the tip stays after the pointer leaves, in milliseconds.</summary>
    public int LeaveDelay { get => GetValue(LeaveDelayProperty); set => SetValue(LeaveDelayProperty, value); }
    /// <summary>Defines the <see cref="RecentOpenDelay"/> property.</summary>
    public static readonly StyledProperty<int> RecentOpenDelayProperty =
        AvaloniaProperty.Register<Tooltip, int>(nameof(RecentOpenDelay), 800);
    /// <summary>For how long after one tip closes the next one opens without waiting, in milliseconds.</summary>
    public int RecentOpenDelay { get => GetValue(RecentOpenDelayProperty); set => SetValue(RecentOpenDelayProperty, value); }
    /// <summary>Defines the <see cref="TouchEnterDelay"/> property.</summary>
    public static readonly StyledProperty<int> TouchEnterDelayProperty =
        AvaloniaProperty.Register<Tooltip, int>(nameof(TouchEnterDelay), 700);
    /// <summary>How long a finger must rest on the target before the tip shows, in milliseconds.</summary>
    public int TouchEnterDelay { get => GetValue(TouchEnterDelayProperty); set => SetValue(TouchEnterDelayProperty, value); }
    /// <summary>Defines the <see cref="TouchLeaveDelay"/> property.</summary>
    public static readonly StyledProperty<int> TouchLeaveDelayProperty =
        AvaloniaProperty.Register<Tooltip, int>(nameof(TouchLeaveDelay), 1500);
    /// <summary>How long the tip stays after the finger lifts, in milliseconds.</summary>
    public int TouchLeaveDelay { get => GetValue(TouchLeaveDelayProperty); set => SetValue(TouchLeaveDelayProperty, value); }
    /// <summary>Defines the <see cref="AccessibleDescription"/> property.</summary>
    public static readonly StyledProperty<string?> AccessibleDescriptionProperty =
        AvaloniaProperty.Register<Tooltip, string?>(nameof(AccessibleDescription));
    /// <summary>What assistive technology reads for the target. Unset, a tip that is plain text is read as it is.</summary>
    public string? AccessibleDescription { get => GetValue(AccessibleDescriptionProperty); set => SetValue(AccessibleDescriptionProperty, value); }
    private Control? _target;
    private string? _description;
    private bool _heldByFocus;
    private int _enterDelay;
    private Point? _touchStart;
    private readonly DispatcherTimer _delayTimer = new();
    private Action? _pendingAction;
    private static DateTimeOffset _lastClosed;
    private void InitializeTooltipDepth()
    {
        _delayTimer.Tick += (_, _) => { _delayTimer.Stop(); var action = _pendingAction; _pendingAction = null; action?.Invoke(); };
        PointerEntered += (_, _) => _delayTimer.Stop();
        PointerExited += (_, _) => ScheduleHide(LeaveDelay);
    }
    private void InstallTarget(Control target, int delay)
    {
        Detach(); _target = target; _enterDelay = Math.Max(0, delay);
        ToolTip.SetTip(target, this); ToolTip.SetServiceEnabled(target, false);
        target.PointerEntered += TargetPointerEntered; target.PointerExited += TargetPointerExited;
        target.GotFocus += TargetGotFocus; target.LostFocus += TargetLostFocus;
        // Handled events too: a button marks every press as handled, and a finger rests on buttons most of all.
        target.AddHandler(InputElement.PointerPressedEvent, TargetPointerPressed, Avalonia.Interactivity.RoutingStrategies.Bubble, handledEventsToo: true);
        target.AddHandler(InputElement.PointerReleasedEvent, TargetPointerReleased, Avalonia.Interactivity.RoutingStrategies.Bubble, handledEventsToo: true);
        target.PointerMoved += TargetPointerMoved; target.DetachedFromVisualTree += TargetDetached;
        target.KeyDown += TargetKeyDown;
        DescribeTarget();
    }

    /// <summary>Reads the tip out with its target. Help text the application wrote on the target itself is only replaced by an <see cref="AccessibleDescription"/>.</summary>
    private void DescribeTarget()
    {
        if (_target is not { } target) return;
        var current = Avalonia.Automation.AutomationProperties.GetHelpText(target);
        if (AccessibleDescription is null && !string.IsNullOrEmpty(current) && current != _description) return;
        _description = AccessibleDescription ?? Content as string;
        if (_description is null) target.ClearValue(Avalonia.Automation.AutomationProperties.HelpTextProperty);
        else Avalonia.Automation.AutomationProperties.SetHelpText(target, _description);
    }

    /// <summary>Takes the tooltip off the control it was attached to.</summary>
    public void Detach()
    {
        _delayTimer.Stop(); _pendingAction = null; _heldByFocus = false;
        if (_target is not { } target) return;
        target.PointerEntered -= TargetPointerEntered; target.PointerExited -= TargetPointerExited;
        target.GotFocus -= TargetGotFocus; target.LostFocus -= TargetLostFocus;
        target.RemoveHandler(InputElement.PointerPressedEvent, TargetPointerPressed);
        target.RemoveHandler(InputElement.PointerReleasedEvent, TargetPointerReleased);
        target.PointerMoved -= TargetPointerMoved; target.DetachedFromVisualTree -= TargetDetached;
        target.KeyDown -= TargetKeyDown;
        if (_description is not null && Avalonia.Automation.AutomationProperties.GetHelpText(target) == _description) target.ClearValue(Avalonia.Automation.AutomationProperties.HelpTextProperty);
        _description = null;
        if (ReferenceEquals(ToolTip.GetTip(target), this)) { HideFor(target); ToolTip.SetServiceEnabled(target, true); ToolTip.SetTip(target, null); }
        _target = null;
    }
    private void Schedule(int milliseconds, Action action)
    { _delayTimer.Stop(); _pendingAction = action; _delayTimer.Interval = TimeSpan.FromMilliseconds(Math.Max(1, milliseconds)); _delayTimer.Start(); }
    private void ScheduleHide(int delay)
    {
        Schedule(delay, () =>
        {
            if (_target is not { } target || IsPointerOver || target.IsPointerOver || _heldByFocus) return;
            HideFor(target); _lastClosed = DateTimeOffset.UtcNow;
        });
    }
    private void TargetPointerEntered(object? sender, PointerEventArgs e)
    {
        if (e.Pointer.Type == PointerType.Touch) return;
        Schedule(DateTimeOffset.UtcNow - _lastClosed < TimeSpan.FromMilliseconds(RecentOpenDelay) ? 1 : _enterDelay, () => { if (_target is { } target) ShowFor(target); });
    }
    private void TargetPointerExited(object? sender, PointerEventArgs e) => ScheduleHide(LeaveDelay);
    private void TargetGotFocus(object? sender, GotFocusEventArgs e)
    {
        // A press focuses its target too. That is not the keyboard: hovering and resting a finger have delays of their own.
        if (!ShowOnFocus || e.NavigationMethod == NavigationMethod.Pointer || _target is not { } target) return;
        _heldByFocus = true;
        _delayTimer.Stop();
        ShowFor(target);
    }
    private void TargetLostFocus(object? sender, Avalonia.Interactivity.RoutedEventArgs e) { _heldByFocus = false; ScheduleHide(LeaveDelay); }
    private void TargetPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Pointer.Type != PointerType.Touch || _target is not { } target) return;
        _touchStart = e.GetPosition(target); Schedule(TouchEnterDelay, () => ShowFor(target));
    }
    private void TargetPointerReleased(object? sender, PointerReleasedEventArgs e)
    { if (_touchStart is not null) { _touchStart = null; _delayTimer.Stop(); ScheduleHide(TouchLeaveDelay); } }
    private void TargetPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_touchStart is { } start && _target is { } target)
        { var point = e.GetPosition(target); if (Math.Abs(start.X - point.X) + Math.Abs(start.Y - point.Y) > 12) { _touchStart = null; _delayTimer.Stop(); } }
    }
    private void TargetDetached(object? sender, VisualTreeAttachmentEventArgs e) { _delayTimer.Stop(); if (_target is { } target) HideFor(target); }
    private void TargetKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape || _target is not { } target || !ToolTip.GetIsOpen(target)) return;
        _delayTimer.Stop(); _pendingAction = null; HideFor(target); _lastClosed = DateTimeOffset.UtcNow; e.Handled = true;
    }
}
