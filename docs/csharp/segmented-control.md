# SegmentedControl Class

A track of mutually exclusive segments, one of which is selected.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class SegmentedControl : ListBox
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox) → [SegmentedControl](/csharp/segmented-control)

<!-- inherits Avalonia.Controls.ListBox -->

## Remarks

Items, selection and arrow keys come from Avalonia's ListBox.

## Constructors

| Name | Description |
| --- | --- |
| `SegmentedControl()` | Creates a segmented control. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndexProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanSelectIndex` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `VariantProperty` | `StyledProperty<SegmentedControlVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | Decides which segments can be chosen by a tap, a key or a method. Null, the default, allows them all. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Size` | [`ControlSize`](/csharp/control-size) | Visible height and typography scale of every segment. The default is `Medium`. |
| `Variant` | [`SegmentedControlVariant`](/csharp/segmented-control-variant) | Draws one shared track (the default) or separate outlined segments. Set `SelectionMode` to `Multiple` or `Toggle` for a row where several segments, or none, can be on. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `OnSelectionCommitted(IndexSelectionChangedEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `SelectionCommitted`. |
| `SelectIndex(int)` | `bool` | Selects a segment by index. |
| `SelectNext()` | `bool` | Selects the next segment. |
| `SelectPrevious()` | `bool` | Selects the previous segment. |

::: details Declarations
```csharp
protected virtual void OnSelectionCommitted(IndexSelectionChangedEventArgs e);
public bool SelectIndex(int index);
public bool SelectNext();
public bool SelectPrevious();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Raised after the selected segment changes. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnSelectionCommitted(IndexSelectionChangedEventArgs e)` | Raises `SelectionCommitted`. |

## See also

- [SegmentedControl component](/components/segmented-control)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
