# DataGridCell Class

One cell of a DataGrid.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class DataGridCell : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [DataGridCell](/csharp/data-grid-cell)

<!-- inherits Avalonia.Controls.ContentControl -->

## Constructors

| Name | Description |
| --- | --- |
| `DataGridCell()` | Creates a cell that belongs to no column. Exists for the XAML previewer. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ValueProperty` | `StyledProperty<object?>` | Identifies the `Value` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Column` | [`DataGridColumn`](/csharp/data-grid-column)`?` | The column this cell belongs to. |
| `Value` | `object?` | The value the column produced for this cell's row. |

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
