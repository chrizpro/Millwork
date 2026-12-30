# ListItem Class

One row, with optional leading, supporting and trailing content and an optional value at the trailing edge. It is the row a List is made of, and it works equally well on its own.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ListItem : ListBoxItem
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [ListBoxItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBoxItem) → [ListItem](/csharp/list-item)

<!-- inherits Avalonia.Controls.ListBoxItem -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var row = new ListItem
{
    Content = "Appearance",
    SupportingText = "Use your device preference.",
    Value = "System",
};
row.SelectionChanged += (_, _) => Update(row.IsSelected);
```

## Remarks

In a `List` the row is selectable, takes its density and divider from the list, and is created for each item. On its own it is a presentation row: set `IsSelected` yourself, or call `Select()`, and it adds no selection or click behavior of its own. A settings screen is a column of these with a `Value` on each.

## Constructors

| Name | Description |
| --- | --- |
| `ListItem()` | Creates a row with adaptive touch sizing. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DisableGuttersProperty` | `StyledProperty<bool>` | Identifies the `DisableGutters` property. |
| `DividerInsetProperty` | `StyledProperty<Thickness>` | Identifies the `DividerInset` property. |
| `HasDividerProperty` | `StyledProperty<bool>` | Identifies the `HasDivider` property. |
| `IsDenseProperty` | `StyledProperty<bool>` | Identifies the `IsDense` property. |
| `LeadingContentProperty` | `StyledProperty<object?>` | Identifies the `LeadingContent` property. |
| `LeadingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `LeadingContentTemplate` property. |
| `SupportingTextProperty` | `StyledProperty<string?>` | Identifies the `SupportingText` property. |
| `TrailingContentProperty` | `StyledProperty<object?>` | Identifies the `TrailingContent` property. |
| `TrailingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `TrailingContentTemplate` property. |
| `ValueContentProperty` | `StyledProperty<object?>` | Identifies the `ValueContent` property. |
| `ValueContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ValueContentTemplate` property. |
| `ValueProperty` | `StyledProperty<string?>` | Identifies the `Value` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DisableGutters` | `bool` | Removes horizontal padding, normally inherited from `List`. |
| `DividerInset` | `Thickness` | Insets the bottom rule, normally inherited from `List`. |
| `HasDivider` | `bool` | Whether the row has a bottom rule. Usually managed by `List`. |
| `IsDense` | `bool` | Compact spacing, normally inherited from `List`. |
| `LeadingContent` | `object?` | Icon or other content before the main text. |
| `LeadingContentTemplate` | `IDataTemplate?` | Template for leading content. |
| `SupportingText` | `string?` | Optional line under the main content. |
| `TrailingContent` | `object?` | Metadata or an action after the main text. |
| `TrailingContentTemplate` | `IDataTemplate?` | Template for trailing content, such as a secondary action. |
| `Value` | `string?` | A short value at the trailing edge, such as the current setting. `TrailingContent` and `ValueContent` take its place when they are set. |
| `ValueContent` | `object?` | Custom content in place of the text `Value`, such as a switch. |
| `ValueContentTemplate` | `IDataTemplate?` | Template for `ValueContent`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Deselect()` | `bool` | Clears selection while preserving its binding. |
| `OnSelectionChanged()` <span class="kit-access">protected</span> | `void` | Raises `SelectionChanged`. |
| `Select()` | `bool` | Selects the item while preserving its binding. |
| `ToggleSelection()` | `bool` | Toggles selection. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionChanged` | `EventArgs` | Raised after the selection state changes. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnSelectionChanged()` | Raises `SelectionChanged`. |

## See also

- [List and ListItem component](/components/list)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
