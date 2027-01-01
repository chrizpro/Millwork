using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Millwork.Controls;

/// <summary>A mobile screen header with navigation, title, and action slots.</summary>
[PseudoClasses(":elevated", ":has-navigation", ":has-actions")]
public partial class TopAppBar : ContentControl
{
    /// <summary>Defines the <see cref="NavigationContent"/> property.</summary>
    public static readonly StyledProperty<object?> NavigationContentProperty = AvaloniaProperty.Register<TopAppBar, object?>(nameof(NavigationContent));
    /// <summary>Defines the <see cref="Actions"/> property.</summary>
    public static readonly StyledProperty<object?> ActionsProperty = AvaloniaProperty.Register<TopAppBar, object?>(nameof(Actions));
    /// <summary>Defines the <see cref="IsElevated"/> property.</summary>
    public static readonly StyledProperty<bool> IsElevatedProperty = AvaloniaProperty.Register<TopAppBar, bool>(nameof(IsElevated));
    /// <summary>What stands before the title, usually a back or menu button.</summary>
    public object? NavigationContent { get => GetValue(NavigationContentProperty); set => SetValue(NavigationContentProperty, value); }
    /// <summary>What stands after the title, usually icon buttons.</summary>
    public object? Actions { get => GetValue(ActionsProperty); set => SetValue(ActionsProperty, value); }
    /// <summary>Draws a shadow under the bar.</summary>
    public bool IsElevated { get => GetValue(IsElevatedProperty); set => SetValue(IsElevatedProperty, value); }
    /// <inheritdoc/>
    protected override Type StyleKeyOverride => typeof(TopAppBar);
    /// <summary>Creates a <see cref="TopAppBar"/>.</summary>
    public TopAppBar() => UpdateStates();
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) 
    {
        base.OnPropertyChanged(change); UpdateBarPresentation(change);
        if (change.Property == NavigationContentProperty)
        {
            if (change.OldValue is Control old) old.PropertyChanged -= OnNavigationChanged;
            if (change.NewValue is Control now) now.PropertyChanged += OnNavigationChanged;
        }
        UpdateStates();
    }
    // A back button that is hidden on the first page leaves no gap before the title.
    private void OnNavigationChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property != IsVisibleProperty) return;
        UpdateStates();
        // A binding on the button can settle while the bar is being measured, and the bar would then keep the room it had measured for it.
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            for (var holder = (NavigationContent as Control)?.GetVisualParent<Control>(); holder is not null && holder != this; holder = holder.GetVisualParent<Control>()) holder.InvalidateMeasure();
        });
    }
    private void UpdateStates() { PseudoClasses.Set(":elevated", IsElevated); PseudoClasses.Set(":has-navigation", NavigationContent is not null and not Control { IsVisible: false }); PseudoClasses.Set(":has-actions", Actions is not null); }
}

/// <summary>A thumb-reachable selector for three to five primary destinations.</summary>
public partial class BottomNavigation : ListBox
{
    // Every item is in view already. The framework's own scrolling would also move the page, which then opens part way down.
    static BottomNavigation() => AutoScrollToSelectedItemProperty.OverrideDefaultValue<BottomNavigation>(false);

    /// <summary>Defines the <see cref="CanSelectIndex"/> property.</summary>
    public static readonly StyledProperty<Func<int, bool>?> CanSelectIndexProperty = AvaloniaProperty.Register<BottomNavigation, Func<int, bool>?>(nameof(CanSelectIndex));
    private int _lastSelectedIndex = -1;
    /// <summary>Creates a <see cref="BottomNavigation"/>.</summary>
    public BottomNavigation()
    {
        SelectionPolicy.Install(this, () => CanSelectIndex, SelectIndex);
        SelectionChanged += (_, _) =>
        {
            if (_lastSelectedIndex == SelectedIndex) return;
            var previous = _lastSelectedIndex;
            _lastSelectedIndex = SelectedIndex;
            SelectionCommitted?.Invoke(this, new IndexSelectionChangedEventArgs(previous, SelectedIndex));
        };
    }
    /// <summary>Decides which destinations can be chosen by a tap, a key or <see cref="SelectIndex"/>.</summary>
    public Func<int, bool>? CanSelectIndex { get => GetValue(CanSelectIndexProperty); set => SetValue(CanSelectIndexProperty, value); }
    /// <summary>Raised after another destination is selected, with the previous and current index.</summary>
    public event EventHandler<IndexSelectionChangedEventArgs>? SelectionCommitted;
    /// <summary>Selects a destination, keeping the selection binding. Returns false when the index is out of range or refused.</summary>
    public bool SelectIndex(int index) { if (index < 0 || index >= ItemCount || CanSelectIndex?.Invoke(index) == false) return false; SetCurrentValue(SelectedIndexProperty, index); return SelectedIndex == index; }
    /// <inheritdoc/>
    protected override Type StyleKeyOverride => typeof(BottomNavigation);
    /// <inheritdoc/>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new BottomNavigationItem();
    /// <inheritdoc/>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) => NeedsContainer<BottomNavigationItem>(item, out recycleKey);
    /// <inheritdoc/>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        // A name to start with, for a list of plain names. An ItemContainerTheme that sets Label replaces it.
        if (container is BottomNavigationItem destination && item is not Control && !destination.IsSet(BottomNavigationItem.LabelProperty))
            destination.SetCurrentValue(BottomNavigationItem.LabelProperty, item?.ToString());
    }
}

/// <summary>One destination in a <see cref="BottomNavigation"/>.</summary>
[PseudoClasses(":has-badge")]
public partial class BottomNavigationItem : ListBoxItem
{
    /// <summary>Defines the <see cref="Icon"/> property.</summary>
    public static readonly StyledProperty<object?> IconProperty = AvaloniaProperty.Register<BottomNavigationItem, object?>(nameof(Icon));
    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty = AvaloniaProperty.Register<BottomNavigationItem, string?>(nameof(Label));
    /// <summary>Defines the <see cref="Badge"/> property.</summary>
    public static readonly StyledProperty<string?> BadgeProperty = AvaloniaProperty.Register<BottomNavigationItem, string?>(nameof(Badge));
    /// <summary>The picture above the label.</summary>
    public object? Icon { get => GetValue(IconProperty); set => SetValue(IconProperty, value); }
    /// <summary>The name of the destination.</summary>
    public string? Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
    /// <summary>A short note on the icon, such as an unread count.</summary>
    public string? Badge { get => GetValue(BadgeProperty); set => SetValue(BadgeProperty, value); }
    /// <inheritdoc/>
    protected override Type StyleKeyOverride => typeof(BottomNavigationItem);
    /// <summary>Creates a <see cref="BottomNavigationItem"/>.</summary>
    public BottomNavigationItem() => UpdateStates();
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); UpdateLabelPolicy(); if (change.Property == BadgeProperty) UpdateStates(); }
    private void UpdateStates() => PseudoClasses.Set(":has-badge", !string.IsNullOrWhiteSpace(Badge));
}

/// <summary>A high-emphasis mobile action that can collapse to its icon.</summary>
[PseudoClasses(":extended")]
public class FloatingActionButton : Button
{
    /// <summary>Defines the <see cref="IsExtended"/> property.</summary>
    public static readonly StyledProperty<bool> IsExtendedProperty = AvaloniaProperty.Register<FloatingActionButton, bool>(nameof(IsExtended), true);
    /// <summary>Shows the label beside the icon. Off, only the icon is shown.</summary>
    public bool IsExtended { get => GetValue(IsExtendedProperty); set => SetValue(IsExtendedProperty, value); }
    /// <inheritdoc/>
    protected override Type StyleKeyOverride => typeof(FloatingActionButton);
    /// <summary>Creates a <see cref="FloatingActionButton"/>.</summary>
    public FloatingActionButton() { Shape = ButtonShape.Pill; Size = ControlSize.Large; UpdateStates(); }
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == IsExtendedProperty) UpdateStates(); }
    private void UpdateStates() => PseudoClasses.Set(":extended", IsExtended);
}

/// <summary>Which actions of a <see cref="SwipeActionRow"/> are uncovered.</summary>
public enum SwipeRevealSide
{
    /// <summary>Neither side.</summary>
    None,
    /// <summary>The actions at the start of the row.</summary>
    Leading,
    /// <summary>The actions at the end of the row.</summary>
    Trailing,
}

/// <summary>A mobile row that exposes contextual actions from either edge.</summary>
[PseudoClasses(":leading", ":trailing")]
public class SwipeActionRow : ContentControl
{
    /// <summary>Defines the <see cref="LeadingActions"/> property.</summary>
    public static readonly StyledProperty<object?> LeadingActionsProperty = AvaloniaProperty.Register<SwipeActionRow, object?>(nameof(LeadingActions));
    /// <summary>Defines the <see cref="TrailingActions"/> property.</summary>
    public static readonly StyledProperty<object?> TrailingActionsProperty = AvaloniaProperty.Register<SwipeActionRow, object?>(nameof(TrailingActions));
    /// <summary>Defines the <see cref="RevealSide"/> property.</summary>
    public static readonly StyledProperty<SwipeRevealSide> RevealSideProperty = AvaloniaProperty.Register<SwipeActionRow, SwipeRevealSide>(nameof(RevealSide), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Defines the <see cref="CanRevealSide"/> property.</summary>
    public static readonly StyledProperty<Func<SwipeRevealSide, bool>?> CanRevealSideProperty = AvaloniaProperty.Register<SwipeActionRow, Func<SwipeRevealSide, bool>?>(nameof(CanRevealSide));
    /// <summary>What is uncovered when the row is swiped toward its end.</summary>
    public object? LeadingActions { get => GetValue(LeadingActionsProperty); set => SetValue(LeadingActionsProperty, value); }
    /// <summary>What is uncovered when the row is swiped toward its start.</summary>
    public object? TrailingActions { get => GetValue(TrailingActionsProperty); set => SetValue(TrailingActionsProperty, value); }
    /// <summary>Which side is uncovered now.</summary>
    public SwipeRevealSide RevealSide { get => GetValue(RevealSideProperty); set => SetValue(RevealSideProperty, value); }
    /// <summary>Decides whether a side can be uncovered, or closed again.</summary>
    public Func<SwipeRevealSide, bool>? CanRevealSide { get => GetValue(CanRevealSideProperty); set => SetValue(CanRevealSideProperty, value); }
    /// <summary>Raised when another side is uncovered, or both are covered.</summary>
    public event EventHandler? RevealChanged;
    private Point? _start;
    private bool _swiping;
    /// <inheritdoc/>
    protected override Type StyleKeyOverride => typeof(SwipeActionRow);
    /// <summary>Creates a <see cref="SwipeActionRow"/>.</summary>
    public SwipeActionRow()
    {
        UpdateStates();
        // Whatever is inside may keep the end of the press to itself.
        AddHandler(PointerReleasedEvent, (_, _) => EndSwipe(), RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(PointerCaptureLostEvent, (_, e) => { if (ReferenceEquals(e.Source, this)) EndSwipe(); }, RoutingStrategies.Bubble, handledEventsToo: true);
    }
    private void EndSwipe() { _start = null; _swiping = false; }
    /// <summary>Uncovers the leading actions.</summary>
    public bool RevealLeading() => Reveal(SwipeRevealSide.Leading);
    /// <summary>Uncovers the trailing actions.</summary>
    public bool RevealTrailing() => Reveal(SwipeRevealSide.Trailing);
    /// <summary>Covers the actions again.</summary>
    public bool CloseActions() => Reveal(SwipeRevealSide.None);
    /// <summary>Uncovers a side, keeping the binding. Returns false when nothing changes or it is refused.</summary>
    public bool Reveal(SwipeRevealSide side) { if (side == RevealSide || CanRevealSide?.Invoke(side) == false) return false; SetCurrentValue(RevealSideProperty, side); return RevealSide == side; }
    /// <summary>Raises <see cref="RevealChanged"/>.</summary>
    protected virtual void OnRevealChanged() => RevealChanged?.Invoke(this, EventArgs.Empty);
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == RevealSideProperty) { UpdateStates(); OnRevealChanged(); } }
    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e) { base.OnPointerPressed(e); _start = e.GetPosition(this); _swiping = false; }
    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e) { base.OnPointerMoved(e); if (_start is not { } start) return; var delta = e.GetPosition(this) - start; if (!_swiping && Math.Abs(delta.X) > 12 && Math.Abs(delta.X) > Math.Abs(delta.Y)) { _swiping = true; e.Pointer.Capture(this); } if (_swiping) { Reveal(delta.X > 0 ? SwipeRevealSide.Leading : SwipeRevealSide.Trailing); e.Handled = true; } }
    /// <inheritdoc/>
    protected override void OnPointerReleased(PointerReleasedEventArgs e) { base.OnPointerReleased(e); if (_swiping) e.Handled = true; EndSwipe(); if (e.Pointer.Captured == this) e.Pointer.Capture(null); }
    private void UpdateStates() { PseudoClasses.Set(":leading", RevealSide == SwipeRevealSide.Leading); PseudoClasses.Set(":trailing", RevealSide == SwipeRevealSide.Trailing); }
}

/// <summary>A touch surface that converts a downward pull into a refresh command.</summary>
[PseudoClasses(":pulling", ":refreshing")]
public class PullToRefresh : ContentControl
{
    /// <summary>Defines the <see cref="IsRefreshing"/> property.</summary>
    public static readonly StyledProperty<bool> IsRefreshingProperty = AvaloniaProperty.Register<PullToRefresh, bool>(nameof(IsRefreshing), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Defines the <see cref="Threshold"/> property.</summary>
    public static readonly StyledProperty<double> ThresholdProperty = AvaloniaProperty.Register<PullToRefresh, double>(nameof(Threshold), 72d);
    /// <summary>Defines the <see cref="PullProgress"/> property.</summary>
    public static readonly StyledProperty<double> PullProgressProperty = AvaloniaProperty.Register<PullToRefresh, double>(nameof(PullProgress));
    /// <summary>Defines the <see cref="RefreshCommand"/> property.</summary>
    public static readonly StyledProperty<ICommand?> RefreshCommandProperty = AvaloniaProperty.Register<PullToRefresh, ICommand?>(nameof(RefreshCommand));
    /// <summary>Defines the <see cref="RefreshCommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> RefreshCommandParameterProperty = AvaloniaProperty.Register<PullToRefresh, object?>(nameof(RefreshCommandParameter));
    private Point? _start;
    private bool _pulling;
    private bool _wasRefreshing;
    /// <summary>Whether a refresh is running. Set it to false when your work is done.</summary>
    public bool IsRefreshing { get => GetValue(IsRefreshingProperty); set => SetValue(IsRefreshingProperty, value); }
    /// <summary>How far down to pull before letting go refreshes, in device-independent pixels.</summary>
    public double Threshold { get => GetValue(ThresholdProperty); set => SetValue(ThresholdProperty, value); }
    /// <summary>How far the pull has come, from 0 to 1.</summary>
    public double PullProgress { get => GetValue(PullProgressProperty); }
    /// <summary>The command to run when a refresh starts.</summary>
    public ICommand? RefreshCommand { get => GetValue(RefreshCommandProperty); set => SetValue(RefreshCommandProperty, value); }
    /// <summary>What is passed to <see cref="RefreshCommand"/>.</summary>
    public object? RefreshCommandParameter { get => GetValue(RefreshCommandParameterProperty); set => SetValue(RefreshCommandParameterProperty, value); }
    /// <summary>Raised when a refresh starts.</summary>
    public event EventHandler? RefreshRequested;
    /// <summary>Raised when a refresh ends.</summary>
    public event EventHandler? RefreshCompleted;
    /// <summary>Creates a <see cref="PullToRefresh"/>.</summary>
    public PullToRefresh()
    {
        // Whatever is inside may keep the end of the press to itself. Without this, the next move of the mouse would pull.
        AddHandler(PointerReleasedEvent, (_, _) => EndPull(), RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(PointerCaptureLostEvent, (_, e) => { if (ReferenceEquals(e.Source, this)) EndPull(); }, RoutingStrategies.Bubble, handledEventsToo: true);
    }
    private void EndPull() { _start = null; _pulling = false; SetValue(PullProgressProperty, 0d); }
    /// <inheritdoc/>
    protected override Type StyleKeyOverride => typeof(PullToRefresh);
    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e) { base.OnPointerPressed(e); if (!IsRefreshing) { _start = e.GetPosition(this); _pulling = false; } }
    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e) { base.OnPointerMoved(e); if (_start is not { } start) return; var delta = e.GetPosition(this) - start; if (!_pulling && delta.Y > 12 && delta.Y > Math.Abs(delta.X) && IsAtTop(e.Source as Visual)) { _pulling = true; e.Pointer.Capture(this); } if (_pulling) { SetValue(PullProgressProperty, Math.Clamp(delta.Y / Math.Max(1, Threshold), 0, 1)); e.Handled = true; } }
    /// <inheritdoc/>
    protected override void OnPointerReleased(PointerReleasedEventArgs e) { base.OnPointerReleased(e); if (_pulling && PullProgress >= 1) RequestRefresh(); if (_pulling) e.Handled = true; EndPull(); if (e.Pointer.Captured == this) e.Pointer.Capture(null); }
    // A list that is scrolled down still has somewhere to go, so the drag belongs to it.
    private bool IsAtTop(Visual? source) { for (var visual = source; visual is not null && visual != this; visual = visual.GetVisualParent()) if (visual is ScrollViewer { Offset.Y: > 0 }) return false; return true; }
    /// <summary>Starts a refresh as if someone had pulled. Returns false when one is running or the command refuses.</summary>
    public bool RequestRefresh() { if (IsRefreshing || RefreshCommand?.CanExecute(RefreshCommandParameter) == false) return false; SetCurrentValue(IsRefreshingProperty, true); OnRefreshRequested(); RefreshCommand?.Execute(RefreshCommandParameter); return true; }
    /// <summary>Ends the refresh. Returns false when none is running.</summary>
    public bool CompleteRefresh() { if (!IsRefreshing) return false; SetCurrentValue(IsRefreshingProperty, false); return true; }
    /// <summary>Raises <see cref="RefreshRequested"/>.</summary>
    protected virtual void OnRefreshRequested() => RefreshRequested?.Invoke(this, EventArgs.Empty);
    /// <summary>Raises <see cref="RefreshCompleted"/>.</summary>
    protected virtual void OnRefreshCompleted() => RefreshCompleted?.Invoke(this, EventArgs.Empty);
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); PseudoClasses.Set(":pulling", PullProgress > 0); PseudoClasses.Set(":refreshing", IsRefreshing); if (change.Property == IsRefreshingProperty) { if (_wasRefreshing && !IsRefreshing) OnRefreshCompleted(); _wasRefreshing = IsRefreshing; } }
}


