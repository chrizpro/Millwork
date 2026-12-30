using Avalonia;
using AvaloniaControls.Kit.Controls;

namespace MyApp;

#region customer
public sealed record Customer(string Name, bool IsArchived = false)
{
    public override string ToString() => IsArchived ? $"{Name} (archived)" : Name;
}
#endregion

#region picker
public class CustomerPicker : Dropdown
{
    public static readonly StyledProperty<bool> AllowsArchivedProperty =
        AvaloniaProperty.Register<CustomerPicker, bool>(nameof(AllowsArchived));

    /// <summary>Whether an archived customer can be chosen.</summary>
    public bool AllowsArchived
    {
        get => GetValue(AllowsArchivedProperty);
        set => SetValue(AllowsArchivedProperty, value);
    }

    protected override bool CanCommitSelection(object item) =>
        base.CanCommitSelection(item) && (AllowsArchived || item is not Customer { IsArchived: true });
}
#endregion

#region own-theme
public class CompactCustomerPicker : CustomerPicker
{
    protected override Type StyleKeyOverride => typeof(CompactCustomerPicker);
}
#endregion
