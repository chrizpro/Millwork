using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Controls;

public partial class Breadcrumb
{
    /// <summary>Identifies the ItemsBeforeCollapse property.</summary>
    public static readonly StyledProperty<int> ItemsBeforeCollapseProperty = AvaloniaProperty.Register<Breadcrumb, int>(nameof(ItemsBeforeCollapse), 1, coerce: (_, value) => Math.Max(1, value));
    /// <summary>Identifies the ItemsAfterCollapse property.</summary>
    public static readonly StyledProperty<int> ItemsAfterCollapseProperty = AvaloniaProperty.Register<Breadcrumb, int>(nameof(ItemsAfterCollapse), 0, coerce: (_, value) => Math.Max(0, value));
    /// <summary>Identifies the ExpandLabel property.</summary>
    public static readonly StyledProperty<string> ExpandLabelProperty = AvaloniaProperty.Register<Breadcrumb, string>(nameof(ExpandLabel), "Show full path");
    /// <summary>How many items stay at the start when the trail is too long and the middle collapses.</summary>
    public int ItemsBeforeCollapse { get => GetValue(ItemsBeforeCollapseProperty); set => SetValue(ItemsBeforeCollapseProperty, value); }
    /// <summary>How many items stay at the end when the trail is too long and the middle collapses.</summary>
    public int ItemsAfterCollapse { get => GetValue(ItemsAfterCollapseProperty); set => SetValue(ItemsAfterCollapseProperty, value); }
    /// <summary>What a screen reader calls the button that shows the collapsed items.</summary>
    public string ExpandLabel { get => GetValue(ExpandLabelProperty); set => SetValue(ExpandLabelProperty, value); }
    private (int Ellipsis, int TailStart) CollapsePath()
    {
        var before = Math.Min(ItemsBeforeCollapse, Math.Max(1, ItemCount - 1));
        var after = Math.Min(ItemsAfterCollapse > 0 ? ItemsAfterCollapse : Math.Max(1, MaxItems - before), Math.Max(1, ItemCount - before));
        return IsExpanded || MaxItems <= 0 || ItemCount <= MaxItems || before + after >= ItemCount ? (-1, -1) : (before, ItemCount - after);
    }
}
public partial class StepItem
{
    /// <summary>Identifies the IsComplete property.</summary>
    public static readonly StyledProperty<bool?> IsCompleteProperty = AvaloniaProperty.Register<StepItem, bool?>(nameof(IsComplete));
    /// <summary>Identifies the IsOptional property.</summary>
    public static readonly StyledProperty<bool> IsOptionalProperty = AvaloniaProperty.Register<StepItem, bool>(nameof(IsOptional));
    /// <summary>Identifies the IsSkipped property.</summary>
    public static readonly StyledProperty<bool> IsSkippedProperty = AvaloniaProperty.Register<StepItem, bool>(nameof(IsSkipped));
    /// <summary>Whether the step shows as done. Null, the default, follows how far the task has got.</summary>
    public bool? IsComplete { get => GetValue(IsCompleteProperty); set => SetValue(IsCompleteProperty, value); }
    /// <summary>Says "Optional" under the title. It informs; it does not change which steps can be reached.</summary>
    public bool IsOptional { get => GetValue(IsOptionalProperty); set => SetValue(IsOptionalProperty, value); }
    /// <summary>Shows that the step was passed over: a dash in the marker, a muted title and "Skipped" under it.</summary>
    public bool IsSkipped { get => GetValue(IsSkippedProperty); set => SetValue(IsSkippedProperty, value); }
    private bool _implicitComplete;
    private TextBlock? _note;
    private void UpdateExplicitState()
    {
        PseudoClasses.Set(":complete", !IsSkipped && (IsComplete ?? _implicitComplete));
        PseudoClasses.Set(":optional", IsOptional); PseudoClasses.Set(":skipped", IsSkipped);
        var strings = KitPreferences.GetStrings(this);
        if (_note is not null) _note.Text = IsSkipped ? strings.Skipped : strings.Optional;
        Avalonia.Automation.AutomationProperties.SetHelpText(this, IsSkipped ? strings.Skipped : IsComplete == true ? strings.Completed : IsOptional ? strings.Optional : Description);
    }
}
