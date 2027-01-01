using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Metadata;

namespace Millwork.Controls;

/// <summary>The side of a <see cref="SidebarLayout"/> that the sidebar is on.</summary>
public enum SidebarPlacement
{
    /// <summary>On the left, and above the content when they are stacked.</summary>
    Left,
    /// <summary>On the right, and below the content when they are stacked.</summary>
    Right,
}

/// <summary>
/// Content with something beside it, such as filters or a summary. When there is no room for both, one goes under the other.
/// </summary>
/// <remarks>
/// It measures the room it has itself, not the window. When the sidebar is hidden, the content gets all the room.
/// </remarks>
[PseudoClasses(":stacked")]
public class SidebarLayout : Control
{
    /// <summary>Defines the <see cref="Content"/> property.</summary>
    public static readonly StyledProperty<Control?> ContentProperty = AvaloniaProperty.Register<SidebarLayout, Control?>(nameof(Content));
    /// <summary>Defines the <see cref="Sidebar"/> property.</summary>
    public static readonly StyledProperty<Control?> SidebarProperty = AvaloniaProperty.Register<SidebarLayout, Control?>(nameof(Sidebar));
    /// <summary>Defines the <see cref="SidebarWidth"/> property.</summary>
    public static readonly StyledProperty<GridLength> SidebarWidthProperty = AvaloniaProperty.Register<SidebarLayout, GridLength>(nameof(SidebarWidth), new GridLength(280));
    /// <summary>Defines the <see cref="SidebarPlacement"/> property.</summary>
    public static readonly StyledProperty<SidebarPlacement> SidebarPlacementProperty = AvaloniaProperty.Register<SidebarLayout, SidebarPlacement>(nameof(SidebarPlacement));
    /// <summary>Defines the <see cref="Spacing"/> property.</summary>
    public static readonly StyledProperty<double> SpacingProperty = AvaloniaProperty.Register<SidebarLayout, double>(nameof(Spacing), 24, coerce: (_, v) => double.IsFinite(v) ? Math.Max(0, v) : 0);
    /// <summary>Defines the <see cref="StackBelow"/> property.</summary>
    public static readonly StyledProperty<double> StackBelowProperty = AvaloniaProperty.Register<SidebarLayout, double>(nameof(StackBelow), 720, coerce: (_, v) => double.IsNaN(v) ? 0 : Math.Max(0, v));
    /// <summary>Defines the <see cref="IsStacked"/> property.</summary>
    public static readonly DirectProperty<SidebarLayout, bool> IsStackedProperty = AvaloniaProperty.RegisterDirect<SidebarLayout, bool>(nameof(IsStacked), o => o.IsStacked);

    private bool _isStacked;

    static SidebarLayout() => AffectsMeasure<SidebarLayout>(SidebarWidthProperty, SidebarPlacementProperty, SpacingProperty, StackBelowProperty);

    /// <summary>The main part.</summary>
    [Content] public Control? Content { get => GetValue(ContentProperty); set => SetValue(ContentProperty, value); }
    /// <summary>What is beside the main part.</summary>
    public Control? Sidebar { get => GetValue(SidebarProperty); set => SetValue(SidebarProperty, value); }
    /// <summary>
    /// How wide the sidebar is while the two are beside each other: a number of pixels, <c>Auto</c> for the width it asks for, or a
    /// share such as <c>0.5*</c>, where the content has a share of 1.
    /// </summary>
    public GridLength SidebarWidth { get => GetValue(SidebarWidthProperty); set => SetValue(SidebarWidthProperty, value); }
    /// <summary>The side the sidebar is on. It also decides which of the two is on top when they are stacked.</summary>
    public SidebarPlacement SidebarPlacement { get => GetValue(SidebarPlacementProperty); set => SetValue(SidebarPlacementProperty, value); }
    /// <summary>The room between the two.</summary>
    public double Spacing { get => GetValue(SpacingProperty); set => SetValue(SpacingProperty, value); }
    /// <summary>In less width than this, the two are put under each other. Zero keeps them side by side.</summary>
    public double StackBelow { get => GetValue(StackBelowProperty); set => SetValue(StackBelowProperty, value); }
    /// <summary>Whether the two are under each other now. The state <c>:stacked</c> says the same to a style.</summary>
    public bool IsStacked => _isStacked;

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != ContentProperty && change.Property != SidebarProperty) return;
        if (change.OldValue is Control old) { VisualChildren.Remove(old); LogicalChildren.Remove(old); }
        if (change.NewValue is Control added) { LogicalChildren.Add(added); VisualChildren.Add(added); }
        // Tab goes through them in the order in which they are read.
        SortChildren(); InvalidateMeasure();
    }

    private void SortChildren()
    {
        if (Content is not { } content || Sidebar is not { } sidebar || VisualChildren.Count < 2) return; var first = SidebarPlacement == SidebarPlacement.Left ? sidebar : content;
        if (VisualChildren[0] != first) VisualChildren.Move(1, 0);
    }

    private bool HasSidebar => Sidebar is { IsVisible: true };
    private bool Stacks(double width) => HasSidebar && Content is { IsVisible: true } && width < StackBelow;

    private double WidthOfSidebar(double all)
    {
        if (Sidebar is not { IsVisible: true } sidebar) return 0; if (Content is not { IsVisible: true } && !double.IsInfinity(all)) return all;
        var width = SidebarWidth;
        if (width.IsAuto || (width.IsStar && double.IsInfinity(all))) { sidebar.Measure(new Size(all, double.PositiveInfinity)); return Math.Min(all, sidebar.DesiredSize.Width); }
        return Math.Min(all, width.IsStar ? Math.Max(0, all - Spacing) * width.Value / (1 + width.Value) : width.Value);
    }

    private double Gap => HasSidebar && Content is { IsVisible: true } ? Spacing : 0;

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize)
    {
        SortChildren(); var isStacked = Stacks(availableSize.Width);
        if (SetAndRaise(IsStackedProperty, ref _isStacked, isStacked)) PseudoClasses.Set(":stacked", isStacked);
        if (isStacked)
        {
            var open = new Size(availableSize.Width, double.PositiveInfinity); Content!.Measure(open); Sidebar!.Measure(open);
            return new Size(Math.Max(Content.DesiredSize.Width, Sidebar.DesiredSize.Width), Content.DesiredSize.Height + Spacing + Sidebar.DesiredSize.Height);
        }
        var side = WidthOfSidebar(availableSize.Width); Sidebar?.Measure(new Size(side, availableSize.Height)); Content?.Measure(new Size(Math.Max(0, availableSize.Width - side - Gap), availableSize.Height));
        return new Size(side + Gap + (Content?.DesiredSize.Width ?? 0), Math.Max(Content?.DesiredSize.Height ?? 0, Sidebar?.DesiredSize.Height ?? 0));
    }

    /// <inheritdoc/>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var isLeft = SidebarPlacement == SidebarPlacement.Left;
        if (_isStacked)
        {
            var (top, bottom) = isLeft ? (Sidebar!, Content!) : (Content!, Sidebar!); var y = top.DesiredSize.Height + Spacing;
            top.Arrange(new Rect(0, 0, finalSize.Width, top.DesiredSize.Height)); bottom.Arrange(new Rect(0, y, finalSize.Width, Math.Max(bottom.DesiredSize.Height, finalSize.Height - y)));
            return finalSize;
        }
        var side = WidthOfSidebar(finalSize.Width);
        Sidebar?.Arrange(new Rect(isLeft ? 0 : finalSize.Width - side, 0, side, finalSize.Height));
        Content?.Arrange(new Rect(isLeft ? side + Gap : 0, 0, Math.Max(0, finalSize.Width - side - Gap), finalSize.Height));
        return finalSize;
    }
}
