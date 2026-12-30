using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Kit.Controls;

/// <summary>An anchored surface built on Avalonia's native light-dismiss and placement handling.</summary>
public class Popover : Flyout
{
    /// <summary>Raised after the popover opens.</summary>
    public event EventHandler? OpenedForTarget;
    /// <summary>Raised before the popover closes. Set <c>Cancel</c> to keep it open.</summary>
    public event EventHandler<CancelEventArgs>? CloseRequested;
    /// <summary>Creates a <see cref="Popover"/>.</summary>
    public Popover()
    {
        Opened += (_, _) => OpenedForTarget?.Invoke(this, EventArgs.Empty);
        Closing += (_, args) => CloseRequested?.Invoke(this, args);
        Placement = PlacementMode.Bottom;
    }
    /// <inheritdoc />
    protected override Control CreatePresenter() => new PopoverPresenter { [!ContentControl.ContentProperty] = this[!ContentProperty] };

    /// <summary>Opens the popover beside a control.</summary>
    public void OpenFor(Control target)
    { ArgumentNullException.ThrowIfNull(target); ShowAt(target); }
}

/// <summary>The surface a <see cref="Popover"/> draws its content on.</summary>
public class PopoverPresenter : FlyoutPresenter
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(PopoverPresenter);
}
