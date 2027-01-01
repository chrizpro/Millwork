using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Millwork.Controls;

namespace Mislaid.Controls;

public enum ChipCut { Pill, Rounded, Rectangle, Tag }

/// <summary>
/// A Millwork chip with a <see cref="Cut"/>, for the luggage label that the built-in <c>Shape</c> does not have. The property only sets a state;
/// Themes/Look.axaml decides what each state looks like, in the way Millwork's own variants work.
/// </summary>
[PseudoClasses(":softened", ":rectangle", ":tag")]
public class ShapedChip : Chip
{
    public static readonly StyledProperty<ChipCut> CutProperty = AvaloniaProperty.Register<ShapedChip, ChipCut>(nameof(Cut));

    /// <summary>Its own style key, so that a style for it leaves every other chip alone.</summary>
    protected override Type StyleKeyOverride => typeof(ShapedChip);

    public ChipCut Cut { get => GetValue(CutProperty); set => SetValue(CutProperty, value); }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != CutProperty) return;
        PseudoClasses.Set(":softened", Cut == ChipCut.Rounded);
        PseudoClasses.Set(":rectangle", Cut == ChipCut.Rectangle);
        PseudoClasses.Set(":tag", Cut == ChipCut.Tag);
    }
}
