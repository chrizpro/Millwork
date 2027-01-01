using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;
using Millwork.Adaptive;

namespace Millwork.Controls;

/// <summary>A themed radio button that retains Avalonia's standard group selection behavior.</summary>
[PseudoClasses(":subtle", ":outline", ":small", ":medium", ":large", ":width-compact", ":width-medium", ":width-expanded", ":touch", ":pointer")]
public partial class RadioButton : Avalonia.Controls.RadioButton
{
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty =
        AvaloniaProperty.Register<RadioButton, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="Appearance"/> property.</summary>
    public static readonly StyledProperty<Appearance> AppearanceProperty =
        AvaloniaProperty.Register<RadioButton, Appearance>(nameof(Appearance), Appearance.Solid);

    /// <summary>
    /// How the checked state is drawn: <see cref="Appearance.Solid"/> fills the box, <see cref="Appearance.Subtle"/> tints it,
    /// and <see cref="Appearance.Outline"/> colors only the border and the mark.
    /// </summary>
    public Appearance Appearance
    {
        get => GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Size of the indicator and label. Defaults to <see cref="ControlSize.Medium"/>.</summary>
    public ControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    private readonly AdaptiveWatcher _adaptive;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(RadioButton);

    /// <summary>Creates a <see cref="RadioButton"/>.</summary>
    public RadioButton()
    {
        _adaptive = new AdaptiveWatcher(this, UpdatePseudoClasses);
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _adaptive.Attach();
        UpdatePseudoClasses();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _adaptive.Detach();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (AdaptiveWatcher.IsAdaptiveProperty(change.Property))
        {
            _adaptive.Refresh();
        }

        if (change.Property == SizeProperty || change.Property == AppearanceProperty)
        {
            UpdatePseudoClasses();
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
    {
        // The arrow keys choose the next or previous button of the group, and start again at the other end.
        var step = e.KeyModifiers != Avalonia.Input.KeyModifiers.None ? 0 : e.Key switch
        {
            Avalonia.Input.Key.Down => 1,
            Avalonia.Input.Key.Up => -1,
            Avalonia.Input.Key.Right => FlowDirection == Avalonia.Media.FlowDirection.RightToLeft ? -1 : 1,
            Avalonia.Input.Key.Left => FlowDirection == Avalonia.Media.FlowDirection.RightToLeft ? 1 : -1,
            _ => 0,
        };

        if (step != 0)
        {
            var group = Group();
            var at = group.IndexOf(this);

            if (at >= 0 && group.Count > 1)
            {
                var next = group[(at + step + group.Count) % group.Count];
                next.Focus(Avalonia.Input.NavigationMethod.Directional);
                next.OnClick();
                e.Handled = true;
                return;
            }
        }

        base.OnKeyDown(e);
    }

    // The buttons that unselect each other: those with the same group name in the window, or else those beside this one.
    private List<RadioButton> Group()
    {
        IEnumerable<object> near = string.IsNullOrEmpty(GroupName)
            ? ((ILogical)this).LogicalParent?.LogicalChildren.AsEnumerable<object>() ?? []
            : TopLevel.GetTopLevel(this)?.GetVisualDescendants() ?? [];
        return near.OfType<RadioButton>().Where(other => other.GroupName == GroupName && other.IsEffectivelyEnabled && other.IsEffectivelyVisible).ToList();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":width-compact", _adaptive.FormFactor == FormFactor.Compact);
        PseudoClasses.Set(":width-medium", _adaptive.FormFactor == FormFactor.Medium);
        PseudoClasses.Set(":width-expanded", _adaptive.FormFactor == FormFactor.Expanded);
        PseudoClasses.Set(":touch", _adaptive.IsTouch);
        PseudoClasses.Set(":pointer", !_adaptive.IsTouch);
        PseudoClasses.Set(":subtle", Appearance == Appearance.Subtle);
        PseudoClasses.Set(":outline", Appearance == Appearance.Outline);
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
    }
}



