using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

public partial class NavigationDrawer
{
    /// <summary>Defines the TrapFocus property.</summary>
    public static readonly StyledProperty<bool> TrapFocusProperty = ModalFocusProperties.TrapFocusProperty.AddOwner<NavigationDrawer>();
    /// <summary>Cycles Tab and Shift+Tab within the open surface.</summary>
    public bool TrapFocus { get => GetValue(TrapFocusProperty); set => SetValue(TrapFocusProperty, value); }
    /// <summary>Defines the RestoreFocus property.</summary>
    public static readonly StyledProperty<bool> RestoreFocusProperty = ModalFocusProperties.RestoreFocusProperty.AddOwner<NavigationDrawer>();
    /// <summary>Returns focus to the trigger or FinalFocusControl when closed.</summary>
    public bool RestoreFocus { get => GetValue(RestoreFocusProperty); set => SetValue(RestoreFocusProperty, value); }
    /// <summary>Defines the InitialFocusControl property.</summary>
    public static readonly StyledProperty<Control?> InitialFocusControlProperty = ModalFocusProperties.InitialFocusControlProperty.AddOwner<NavigationDrawer>();
    /// <summary>Optional first focus target inside the open surface.</summary>
    public Control? InitialFocusControl { get => GetValue(InitialFocusControlProperty); set => SetValue(InitialFocusControlProperty, value); }
    /// <summary>Defines the FinalFocusControl property.</summary>
    public static readonly StyledProperty<Control?> FinalFocusControlProperty = ModalFocusProperties.FinalFocusControlProperty.AddOwner<NavigationDrawer>();
    /// <summary>Optional focus target when the surface closes.</summary>
    public Control? FinalFocusControl { get => GetValue(FinalFocusControlProperty); set => SetValue(FinalFocusControlProperty, value); }

    private readonly ModalFocus _modalFocus = new();
    private Control? _focusSurface;
    private void BeginModalFocus() { if (EffectiveMode == NavigationDrawerMode.Overlay) _modalFocus.Open(this, () => _focusSurface, () => InitialFocusControl, () => TrapFocus); }
    private void EndModalFocus() => _modalFocus.Close(FinalFocusControl, RestoreFocus);
}
