using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Millwork.Controls;

/// <summary>When a <see cref="BottomNavigation"/> shows the labels under its icons.</summary>
public enum BottomNavigationLabelPolicy
{
    /// <summary>Under every item.</summary>
    Always,
    /// <summary>Only under the selected item.</summary>
    SelectedOnly,
    /// <summary>Not at all. Screen readers still read them.</summary>
    Never,
}
public partial class BottomNavigation
{
    /// <summary>Identifies the LabelPolicy property.</summary>
    public static readonly StyledProperty<BottomNavigationLabelPolicy> LabelPolicyProperty = AvaloniaProperty.Register<BottomNavigation, BottomNavigationLabelPolicy>(nameof(LabelPolicy), inherits: true);
    /// <summary>Which items show their label.</summary>
    public BottomNavigationLabelPolicy LabelPolicy { get => GetValue(LabelPolicyProperty); set => SetValue(LabelPolicyProperty, value); }
}
public partial class BottomNavigationItem
{
    /// <summary>Identifies the LabelPolicy property.</summary>
    public static readonly StyledProperty<BottomNavigationLabelPolicy> LabelPolicyProperty = BottomNavigation.LabelPolicyProperty.AddOwner<BottomNavigationItem>();
    /// <summary>Whether this item shows its label. The bar sets it from its own <see cref="BottomNavigation.LabelPolicy"/>.</summary>
    public BottomNavigationLabelPolicy LabelPolicy { get => GetValue(LabelPolicyProperty); set => SetValue(LabelPolicyProperty, value); }
    private void UpdateLabelPolicy()
    {
        PseudoClasses.Set(":label-hidden", LabelPolicy == BottomNavigationLabelPolicy.Never || LabelPolicy == BottomNavigationLabelPolicy.SelectedOnly && !IsSelected);
        if (Label is { } label) Avalonia.Automation.AutomationProperties.SetName(this, label);
    }
}
public partial class TopAppBar
{
    /// <summary>Identifies the ScrollSource property.</summary>
    public static readonly StyledProperty<ScrollViewer?> ScrollSourceProperty = AvaloniaProperty.Register<TopAppBar, ScrollViewer?>(nameof(ScrollSource));
    /// <summary>Identifies the ElevateOnScroll property.</summary>
    public static readonly StyledProperty<bool> ElevateOnScrollProperty = AvaloniaProperty.Register<TopAppBar, bool>(nameof(ElevateOnScroll), true);
    /// <summary>Identifies the HideOnScroll property.</summary>
    public static readonly StyledProperty<bool> HideOnScrollProperty = AvaloniaProperty.Register<TopAppBar, bool>(nameof(HideOnScroll));
    /// <summary>The scroll viewer to follow for <see cref="ElevateOnScroll"/> and <see cref="HideOnScroll"/>.</summary>
    public ScrollViewer? ScrollSource { get => GetValue(ScrollSourceProperty); set => SetValue(ScrollSourceProperty, value); }
    /// <summary>Draws the shadow only after <see cref="ScrollSource"/> has been scrolled.</summary>
    public bool ElevateOnScroll { get => GetValue(ElevateOnScrollProperty); set => SetValue(ElevateOnScrollProperty, value); }
    /// <summary>Hides the bar while scrolling down and shows it again when scrolling up. Its space stays.</summary>
    public bool HideOnScroll { get => GetValue(HideOnScrollProperty); set => SetValue(HideOnScrollProperty, value); }
    private ScrollViewer? _observedScroll;
    private double _previousOffset;
    private void ObserveScrollSource()
    {
        if (_observedScroll is not null) _observedScroll.ScrollChanged -= SourceScrollChanged;
        _observedScroll = ScrollSource;
        if (_observedScroll is not null) { _previousOffset = _observedScroll.Offset.Y; _observedScroll.ScrollChanged += SourceScrollChanged; }
    }
    private void SourceScrollChanged(object? sender, ScrollChangedEventArgs args)
    {
        if (_observedScroll is not { } source) return;
        var offset = source.Offset.Y;
        if (ElevateOnScroll) SetCurrentValue(IsElevatedProperty, offset > 1);
        if (HideOnScroll && Math.Abs(offset - _previousOffset) > 2)
        { Opacity = offset > _previousOffset && offset > Bounds.Height ? 0 : 1; IsHitTestVisible = Opacity > 0; }
        _previousOffset = offset;
    }
    private void UpdateBarPresentation(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ScrollSourceProperty) ObserveScrollSource();
        if (change.Property == HideOnScrollProperty && !HideOnScroll) { Opacity = 1; IsHitTestVisible = true; }
    }
    /// <inheritdoc/>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); ObserveScrollSource(); }
    /// <inheritdoc/>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { if (_observedScroll is not null) _observedScroll.ScrollChanged -= SourceScrollChanged; _observedScroll = null; base.OnDetachedFromVisualTree(e); }
}
public partial class Steps
{
    private Grid? _stepLayout;
    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    { base.OnApplyTemplate(e); _stepLayout = e.NameScope.Find<Grid>("PART_Layout"); _stepList = e.NameScope.Find<Control>("PART_ItemsPresenter"); UpdateStepLayout(); }
    private Control? _stepList;
    private bool _stacked;
    /// <inheritdoc />
    protected override void OnSizeChanged(SizeChangedEventArgs e)
    { base.OnSizeChanged(e); if (e.WidthChanged) UpdateStepLayout(); }
    private bool _down;
    internal bool GoesDown => IsVertical || (ItemCount > 1 && Bounds.Width > 0 && Bounds.Width / ItemCount < MinStepWidth);
    private void TurnStep(StepItem step) { if (_down) step.SetCurrentValue(StepItem.IsVerticalProperty, true); else step.ClearValue(StepItem.IsVerticalProperty); }
    // A vertical list has its content beside it, or under it when there is no room for both.
    private void UpdateStepLayout()
    {
        _down = GoesDown;
        PseudoClasses.Set(":vertical", _down);
        foreach (var step in GetRealizedContainers().OfType<StepItem>()) TurnStep(step);
        ItemsPanelRoot?.InvalidateMeasure();
        _stacked = _down && Bounds.Width is > 0 and < 480;
        PseudoClasses.Set(":stacked", _stacked);
        if (_stepLayout is null) return;
        _stepLayout.ColumnDefinitions = new ColumnDefinitions(_down && !_stacked ? "Auto,*" : "*");
        _stepLayout.RowDefinitions = new RowDefinitions(_down && !_stacked ? "*" : "Auto,*");
        // Long descriptions wrap rather than push the content away.
        if (_stepList is not null) _stepList.MaxWidth = _down && !_stacked && Bounds.Width > 0 ? Bounds.Width * .6 : double.PositiveInfinity;
    }
    /// <summary>Identifies the IsVertical property.</summary>
    public static readonly StyledProperty<bool> IsVerticalProperty = AvaloniaProperty.Register<Steps, bool>(nameof(IsVertical), inherits: true);
    /// <summary>Defines the <see cref="MinStepWidth"/> property.</summary>
    public static readonly StyledProperty<double> MinStepWidthProperty = AvaloniaProperty.Register<Steps, double>(nameof(MinStepWidth), 110);
    /// <summary>
    /// The least room for one step across the top. When there is less, as on a phone, the steps go under each other.
    /// Set it to 0 to keep them across.
    /// </summary>
    public double MinStepWidth { get => GetValue(MinStepWidthProperty); set => SetValue(MinStepWidthProperty, value); }
    /// <summary>Lists the steps down the side in place of across the top.</summary>
    public bool IsVertical { get => GetValue(IsVerticalProperty); set => SetValue(IsVerticalProperty, value); }
}
public partial class StepItem
{
    private Grid? _stepItemLayout;
    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    { base.OnApplyTemplate(e); _stepItemLayout = e.NameScope.Find<Grid>("PART_StepLayout"); _note = e.NameScope.Find<TextBlock>("PART_Note"); UpdateStepItemLayout(); UpdateExplicitState(); }
    private void UpdateStepItemLayout()
    { if (_stepItemLayout is not null) { _stepItemLayout.ColumnDefinitions = new ColumnDefinitions(IsVertical ? "30,*" : "Auto,Auto,*"); _stepItemLayout.RowDefinitions = new RowDefinitions(IsVertical ? "Auto,*" : "*"); } }
    /// <summary>Identifies the IsVertical property.</summary>
    public static readonly StyledProperty<bool> IsVerticalProperty = Steps.IsVerticalProperty.AddOwner<StepItem>();
    /// <summary>Whether the step is laid out for a vertical list. <see cref="Steps"/> sets it.</summary>
    public bool IsVertical { get => GetValue(IsVerticalProperty); set => SetValue(IsVerticalProperty, value); }
}
