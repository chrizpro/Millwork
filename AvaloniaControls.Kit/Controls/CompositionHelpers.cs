using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A composition surface with an observable collection and optional external source.</summary>
public abstract class CompositionItemsControl : UserControl
{
    /// <summary>Identifies the ItemsSource property.</summary>
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty = AvaloniaProperty.Register<CompositionItemsControl, IEnumerable?>(nameof(ItemsSource));
    /// <summary>Identifies the ItemTemplate property.</summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty = AvaloniaProperty.Register<CompositionItemsControl, IDataTemplate?>(nameof(ItemTemplate));
    /// <summary>The items to show. When null, <see cref="Items"/> is used.</summary>
    public IEnumerable? ItemsSource { get => GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    /// <summary>How each item is drawn.</summary>
    public IDataTemplate? ItemTemplate { get => GetValue(ItemTemplateProperty); set => SetValue(ItemTemplateProperty, value); }
    /// <summary>The items, when they are listed in XAML or added in code.</summary>
    [Avalonia.Metadata.Content]
    public ObservableCollection<object> Items { get; } = [];
    /// <summary>The items being shown, from <see cref="ItemsSource"/> or <see cref="Items"/>.</summary>
    protected IReadOnlyList<object> SourceItems => ItemsSource?.Cast<object>().ToArray() ?? Items.ToArray();
    private INotifyCollectionChanged? _observedSource;
    /// <summary>Creates a <see cref="CompositionItemsControl"/>.</summary>
    protected CompositionItemsControl()
    {
        Items.CollectionChanged += (_, _) => OnItemsChanged();
        AttachedToVisualTree += (_, _) => ObserveSource();
        DetachedFromVisualTree += (_, _) => { if (_observedSource is not null) _observedSource.CollectionChanged -= SourceChanged; _observedSource = null; };
    }
    /// <summary>Called when the items or their template change, to build the content again.</summary>
    protected abstract void OnItemsChanged();
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == ItemsSourceProperty) ObserveSource(); }
    private void ObserveSource()
    {
        if (_observedSource is not null) _observedSource.CollectionChanged -= SourceChanged;
        _observedSource = ItemsSource as INotifyCollectionChanged;
        if (_observedSource is not null) _observedSource.CollectionChanged += SourceChanged;
        OnItemsChanged();
    }
    private void SourceChanged(object? sender, NotifyCollectionChangedEventArgs e) => OnItemsChanged();
}

/// <summary>An overlapping group of avatars with a visible overflow count.</summary>
public class AvatarGroup : CompositionItemsControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(AvatarGroup);

    /// <summary>Identifies the MaxVisible property.</summary>
    public static readonly StyledProperty<int> MaxVisibleProperty = AvaloniaProperty.Register<AvatarGroup, int>(nameof(MaxVisible), 4, coerce: (_, value) => Math.Max(1, value));
    /// <summary>Identifies the Overlap property.</summary>
    public static readonly StyledProperty<double> OverlapProperty = AvaloniaProperty.Register<AvatarGroup, double>(nameof(Overlap), 10, coerce: (_, value) => Math.Max(0, value));
    /// <summary>Identifies the TotalCount property.</summary>
    public static readonly StyledProperty<int?> TotalCountProperty = AvaloniaProperty.Register<AvatarGroup, int?>(nameof(TotalCount));
    /// <summary>How many avatars are shown before the rest become a count.</summary>
    public int MaxVisible { get => GetValue(MaxVisibleProperty); set => SetValue(MaxVisibleProperty, value); }
    /// <summary>How far each avatar covers the one before it, in device-independent pixels.</summary>
    public double Overlap { get => GetValue(OverlapProperty); set => SetValue(OverlapProperty, value); }
    /// <summary>How many people there are in all, when only some of them are loaded. The count at the end uses it.</summary>
    public int? TotalCount { get => GetValue(TotalCountProperty); set => SetValue(TotalCountProperty, value); }
    /// <summary>Defines the <see cref="SurplusFormatter"/> property.</summary>
    public static readonly StyledProperty<Func<int, object>?> SurplusFormatterProperty =
        AvaloniaProperty.Register<AvatarGroup, Func<int, object>?>(nameof(SurplusFormatter));
    /// <summary>Turns the number of people who did not fit into the content of the last circle. Unset, it reads <c>+3</c>.</summary>
    public Func<int, object>? SurplusFormatter { get => GetValue(SurplusFormatterProperty); set => SetValue(SurplusFormatterProperty, value); }
    private readonly StackPanel _avatars = new() { Orientation = Avalonia.Layout.Orientation.Horizontal };
    /// <summary>Creates a <see cref="AvatarGroup"/>.</summary>
    public AvatarGroup()
    {
        Content = _avatars;
    }
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == ItemsSourceProperty || change.Property == MaxVisibleProperty || change.Property == OverlapProperty || change.Property == TotalCountProperty || change.Property == ItemTemplateProperty || change.Property == SurplusFormatterProperty) Rebuild(); }
    private void Rebuild()
    {
        _avatars.Children.Clear(); var visible = SourceItems.Take(MaxVisible).ToArray();
        foreach (var item in visible)
        {
            var avatar = item as Control ?? ItemTemplate?.Build(item) ?? new Avatar { Content = item };
            avatar.Margin = new Thickness(_avatars.Children.Count > 0 ? -Overlap : 0, 0, 0, 0); _avatars.Children.Add(avatar);
            Separate(avatar);
        }
        var surplus = Math.Max(SourceItems.Count, TotalCount ?? 0) - visible.Length;
        if (surplus > 0)
        {
            // The last circle is the size of the ones before it.
            var like = _avatars.Children.OfType<Avatar>().LastOrDefault();
            var avatar = new Avatar { Size = like?.Size ?? ControlSize.Medium, Diameter = like?.Diameter ?? double.NaN, Content = SurplusFormatter?.Invoke(surplus) ?? $"+{surplus}", Margin = new Thickness(-Overlap, 0, 0, 0) };
            Avalonia.Automation.AutomationProperties.SetName(avatar, $"{surplus} more people"); _avatars.Children.Add(avatar); Separate(avatar);
        }
    }
    // A ring in the surface color keeps overlapping circles apart. An avatar with its own border keeps it.
    private void Separate(Control item)
    {
        if (item is not Avatar avatar || Overlap <= 0 || avatar.IsSet(Avatar.BorderThicknessProperty)) return;
        avatar.BorderThickness = new Thickness(2);
        if (!avatar.IsSet(Avatar.BorderBrushProperty)) avatar.Bind(Avatar.BorderBrushProperty, this.GetResourceObservable("KitBrushSurface"));
    }
    /// <inheritdoc/>
    protected override void OnItemsChanged() => Rebuild();
}

/// <summary>A badge anchored to any child; empty badges can be rendered as dots.</summary>
public class BadgeDecorator : UserControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(BadgeDecorator);

    /// <summary>Identifies the ChildContent property.</summary>
    public static readonly StyledProperty<object?> ChildContentProperty = AvaloniaProperty.Register<BadgeDecorator, object?>(nameof(ChildContent));
    /// <summary>Identifies the BadgeContent property.</summary>
    public static readonly StyledProperty<object?> BadgeContentProperty = AvaloniaProperty.Register<BadgeDecorator, object?>(nameof(BadgeContent));
    /// <summary>Identifies the IsBadgeVisible property.</summary>
    public static readonly StyledProperty<bool> IsBadgeVisibleProperty = AvaloniaProperty.Register<BadgeDecorator, bool>(nameof(IsBadgeVisible), true);
    /// <summary>Identifies the BadgeHorizontalAlignment property.</summary>
    public static readonly StyledProperty<Avalonia.Layout.HorizontalAlignment> BadgeHorizontalAlignmentProperty = AvaloniaProperty.Register<BadgeDecorator, Avalonia.Layout.HorizontalAlignment>(nameof(BadgeHorizontalAlignment), Avalonia.Layout.HorizontalAlignment.Right);
    /// <summary>Identifies the BadgeVerticalAlignment property.</summary>
    public static readonly StyledProperty<Avalonia.Layout.VerticalAlignment> BadgeVerticalAlignmentProperty = AvaloniaProperty.Register<BadgeDecorator, Avalonia.Layout.VerticalAlignment>(nameof(BadgeVerticalAlignment), Avalonia.Layout.VerticalAlignment.Top);
    /// <summary>The content the badge sits on.</summary>
    [Avalonia.Metadata.Content]
    public object? ChildContent { get => GetValue(ChildContentProperty); set => SetValue(ChildContentProperty, value); }
    /// <summary>What the badge shows: a number, text, or a control of your own.</summary>
    public object? BadgeContent { get => GetValue(BadgeContentProperty); set => SetValue(BadgeContentProperty, value); }
    /// <summary>Whether the badge is shown.</summary>
    public bool IsBadgeVisible { get => GetValue(IsBadgeVisibleProperty); set => SetValue(IsBadgeVisibleProperty, value); }
    /// <summary>Which side of the content the badge sits on.</summary>
    public Avalonia.Layout.HorizontalAlignment BadgeHorizontalAlignment { get => GetValue(BadgeHorizontalAlignmentProperty); set => SetValue(BadgeHorizontalAlignmentProperty, value); }
    /// <summary>Whether the badge sits at the top or the bottom of the content.</summary>
    public Avalonia.Layout.VerticalAlignment BadgeVerticalAlignment { get => GetValue(BadgeVerticalAlignmentProperty); set => SetValue(BadgeVerticalAlignmentProperty, value); }
    private readonly ContentControl _child = new();
    private readonly Badge _badge = new() { MinWidth = 10, MinHeight = 10, IsHitTestVisible = false };
    /// <summary>Creates a <see cref="BadgeDecorator"/>.</summary>
    public BadgeDecorator() { var panel = new Panel(); panel.Children.Add(_child); panel.Children.Add(_badge); _shown = _badge; Content = panel; Update(); }
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); Update(); }
    private Badge? _shown;
    private void Update()
    {
        if (_shown is null) return;
        _child.Content = ChildContent;
        // A whole Badge is anchored as it is, with its own variant and count. Anything else goes inside a plain one.
        var badge = BadgeContent as Badge ?? _badge;
        if (!ReferenceEquals(badge, _shown) && Content is Panel panel) { panel.Children.Remove(_shown); panel.Children.Add(badge); _shown = badge; }
        if (ReferenceEquals(badge, _badge)) _badge.Content = BadgeContent;
        badge.IsVisible = IsBadgeVisible; badge.HorizontalAlignment = BadgeHorizontalAlignment; badge.VerticalAlignment = BadgeVerticalAlignment;
    }
}

/// <summary>A set of adjacent buttons sharing size and visual treatment.</summary>
public class ButtonGroup : CompositionItemsControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ButtonGroup);

    /// <summary>Identifies the Size property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty = AvaloniaProperty.Register<ButtonGroup, ControlSize>(nameof(Size), ControlSize.Medium);
    /// <summary>Identifies the Variant property.</summary>
    public static readonly StyledProperty<ButtonVariant> VariantProperty = AvaloniaProperty.Register<ButtonGroup, ButtonVariant>(nameof(Variant), ButtonVariant.Outlined);
    /// <summary>Identifies the Orientation property.</summary>
    public static readonly StyledProperty<Avalonia.Layout.Orientation> OrientationProperty = AvaloniaProperty.Register<ButtonGroup, Avalonia.Layout.Orientation>(nameof(Orientation));
    /// <summary>The size of every button in the group.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    /// <summary>How every button in the group looks.</summary>
    public ButtonVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }
    /// <summary>Whether the buttons run across or down.</summary>
    public Avalonia.Layout.Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    private readonly StackPanel _buttons = new();
    /// <summary>Creates a <see cref="ButtonGroup"/>.</summary>
    public ButtonGroup() => Content = _buttons;
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change) { base.OnPropertyChanged(change); if (change.Property == ItemsSourceProperty || change.Property == ItemTemplateProperty || change.Property == SizeProperty || change.Property == VariantProperty || change.Property == OrientationProperty) Rebuild(); }
    private void Rebuild()
    {
        _buttons.Children.Clear(); _buttons.Orientation = Orientation;
        foreach (var item in SourceItems)
        {
            var button = item as Button ?? new Button { Content = item, ContentTemplate = ItemTemplate };
            button.SetCurrentValue(Button.SizeProperty, Size); button.SetCurrentValue(Button.VariantProperty, Variant);
            button.CornerRadius = new CornerRadius(0);
            var vertical = Orientation == Avalonia.Layout.Orientation.Vertical;
            // Outlined neighbors share one line instead of drawing two, and stacked buttons are all as wide as the widest.
            var shared = Variant is ButtonVariant.Outlined or ButtonVariant.DangerOutlined ? -1 : 0;
            button.Margin = _buttons.Children.Count == 0 ? default : vertical ? new Thickness(0, shared, 0, 0) : new Thickness(shared, 0, 0, 0);
            button.HorizontalAlignment = vertical ? Avalonia.Layout.HorizontalAlignment.Stretch : Avalonia.Layout.HorizontalAlignment.Left;
            _buttons.Children.Add(button);
        }
        if (_buttons.Children.OfType<Button>().ToArray() is { Length: > 0 } buttons)
        {
            buttons[0].CornerRadius = Orientation == Avalonia.Layout.Orientation.Horizontal ? new CornerRadius(6, 0, 0, 6) : new CornerRadius(6, 6, 0, 0);
            buttons[^1].CornerRadius = buttons.Length == 1 ? new CornerRadius(6) : Orientation == Avalonia.Layout.Orientation.Horizontal ? new CornerRadius(0, 6, 6, 0) : new CornerRadius(0, 0, 6, 6);
        }
    }
    /// <inheritdoc/>
    protected override void OnItemsChanged() => Rebuild();
}
