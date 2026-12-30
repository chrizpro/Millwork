# ColumnFilterEditor Class

Stages typed column constraints; Apply replaces the accepted filter, Clear removes it.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ColumnFilterEditor : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [ColumnFilterEditor](/csharp/column-filter-editor)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `ColumnFilterEditor()` | Creates a `ColumnFilterEditor`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ColumnProperty` | `StyledProperty<DataGridColumn?>` | Identifies the `Column` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Column` | [`DataGridColumn`](/csharp/data-grid-column)`?` | The column to filter. Its value kind and choices decide what the editor offers. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Apply()` | `bool` | Puts the filter on the column. Returns false when a rule is incomplete. |
| `Clear()` | `void` | Removes the column's filter. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Applied` | `EventArgs` | Raised after a filter is put on the column. |
| `Cleared` | `EventArgs` | Raised after the column's filter is removed. |

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
