# PickList Class

Two lists side by side: what is available, and what has been chosen, with buttons to move items between them and to order the chosen ones. Columns for a report, members for a group.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class PickList : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [PickList](/csharp/pick-list)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Remarks

Items are moved between the two collections you give it, so use collections that report changes, such as ObservableCollection. Double-tapping an item moves it too.

## Constructors

| Name | Description |
| --- | --- |
| `PickList()` | Creates a `PickList`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanReorderProperty` | `StyledProperty<bool>` | Identifies the `CanReorder` property. |
| `ItemTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ItemTemplate` property. |
| `ItemTextSelectorProperty` | `StyledProperty<Func<object, string>?>` | Identifies the `ItemTextSelector` property. |
| `ShowFiltersProperty` | `StyledProperty<bool>` | Identifies the `ShowFilters` property. |
| `SourceFilterProperty` | `StyledProperty<string>` | Identifies the `SourceFilter` property. |
| `SourceHeaderProperty` | `StyledProperty<object?>` | Identifies the `SourceHeader` property. |
| `SourceItemsProperty` | `StyledProperty<IList?>` | Identifies the `SourceItems` property. |
| `TargetFilterProperty` | `StyledProperty<string>` | Identifies the `TargetFilter` property. |
| `TargetHeaderProperty` | `StyledProperty<object?>` | Identifies the `TargetHeader` property. |
| `TargetItemsProperty` | `StyledProperty<IList?>` | Identifies the `TargetItems` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanReorder` | `bool` | Whether the chosen list shows buttons to move items up and down. The default is `true`. |
| `ItemTemplate` | `IDataTemplate?` | Builds each row of both lists. |
| `ItemTextSelector` | `Func<object, string>?` | The text an item is searched by. Unset, the item's `ToString` is used. |
| `ShowFilters` | `bool` | Shows search fields and select-all actions above each list. |
| `SourceFilter` | `string` | Search text for available items. |
| `SourceHeader` | `object?` | Caption above the available list. The default is `"Available"`. |
| `SourceItems` | `IList?` | What can be chosen. Edited in place as items move. |
| `TargetFilter` | `string` | Search text for chosen items. |
| `TargetHeader` | `object?` | Caption above the chosen list. The default is `"Chosen"`. |
| `TargetItems` | `IList?` | What has been chosen, in order. Edited in place as items move. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `MoveAllToSource()` | `bool` | Moves every visible chosen item back to the available list. |
| `MoveAllToTarget()` | `bool` | Moves every visible available item to the chosen list. |
| `MoveDown()` | `bool` | Moves the selected chosen items one place later. |
| `MoveItems(IEnumerable<object>, PickListDirection)` | `bool` | Moves specific items from one list to the other, whichever they are in. |
| `MoveToSource()` | `bool` | Moves the selected chosen items back to the available list. |
| `MoveToTarget()` | `bool` | Moves the selected available items to the end of the chosen list. |
| `MoveUp()` | `bool` | Moves the selected chosen items one place earlier. |
| `RefreshFilters()` | `void` | Refreshes visible items after plain list or label changes. |
| `SelectAllVisibleSource(bool)` | `void` | Selects all visible available items, or clears their selection. |
| `SelectAllVisibleTarget(bool)` | `void` | Selects all visible chosen items, or clears their selection. |

::: details Declarations
```csharp
public bool MoveAllToSource();
public bool MoveAllToTarget();
public bool MoveDown();
public bool MoveItems(IEnumerable<object> items, PickListDirection direction);
public bool MoveToSource();
public bool MoveToTarget();
public bool MoveUp();
public void RefreshFilters();
public void SelectAllVisibleSource(bool select = true);
public void SelectAllVisibleTarget(bool select = true);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Moved` | [`PickListMovedEventArgs`](/csharp/pick-list-moved-event-args) | Raised after items move. |

## See also

- [PickList component](/components/pick-list)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
