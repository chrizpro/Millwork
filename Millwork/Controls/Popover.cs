using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace Millwork.Controls;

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
    protected override Control CreatePresenter() => new PopoverPresenter { Owner = this, [!ContentControl.ContentProperty] = this[!ContentProperty] };

    /// <summary>Opens the popover beside a control.</summary>
    public void OpenFor(Control target)
    { ArgumentNullException.ThrowIfNull(target); ShowAt(target); }
}

/// <summary>The surface a <see cref="Popover"/> draws its content on.</summary>
public class PopoverPresenter : FlyoutPresenter
{
    internal Popover? Owner { get; init; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(PopoverPresenter);

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        // Avalonia closes the popup itself here. When the closing is canceled, its popup is left
        // half closed and nothing closes it any more; asking the flyout leaves it as it was.
        if (e is { Key: Key.Escape, Handled: false } && Owner is { } owner) { owner.Hide(); e.Handled = true; return; }
        base.OnKeyDown(e);
    }
}
