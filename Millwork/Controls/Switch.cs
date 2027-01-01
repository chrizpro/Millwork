using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace Millwork.Controls;

/// <summary>A themed switch for immediately applied binary settings.</summary>
[PseudoClasses(":small", ":medium", ":large", ":raised", ":state-content")]
public partial class Switch : ToggleSwitch
{
    /// <summary>Defines the <see cref="Size"/> property.</summary>
    public static readonly StyledProperty<ControlSize> SizeProperty = AvaloniaProperty.Register<Switch, ControlSize>(nameof(Size), ControlSize.Medium);

    /// <summary>Defines the <see cref="IsRaised"/> property.</summary>
    public static readonly StyledProperty<bool> IsRaisedProperty = AvaloniaProperty.Register<Switch, bool>(nameof(IsRaised));

    /// <summary>Gives the thumb a soft shadow, so it sits above the track instead of flat on it.</summary>
    public bool IsRaised { get => GetValue(IsRaisedProperty); set => SetValue(IsRaisedProperty, value); }

    /// <summary>Visible track and thumb size.</summary>
    public ControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Switch);

    /// <summary>Creates a medium switch.</summary>
    public Switch() => UpdatePseudoClasses();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SizeProperty || change.Property == IsRaisedProperty || change.Property == OnContentProperty || change.Property == OffContentProperty) UpdatePseudoClasses();
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(":raised", IsRaised);
        // Avalonia gives both a value, "On" and "Off". Only what the app sets is shown.
        PseudoClasses.Set(":state-content", IsSet(OnContentProperty) || IsSet(OffContentProperty));
        PseudoClasses.Set(":small", Size == ControlSize.Small);
        PseudoClasses.Set(":medium", Size == ControlSize.Medium);
        PseudoClasses.Set(":large", Size == ControlSize.Large);
    }
}
