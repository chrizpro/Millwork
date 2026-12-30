# TreeGrid Class

Expanded hierarchy with native grid columns, sibling sorting and ancestor-preserving filters.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class TreeGrid : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [TreeGrid](/csharp/tree-grid)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `TreeGrid()` | Creates a `TreeGrid`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ModelProperty` | `StyledProperty<HierarchyModel?>` | Identifies the `Model` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Columns` | `AvaloniaList<DataGridColumn>` | The first column presents the hierarchy; other column selectors receive HierarchyNode. |
| `Grid` | [`DataGrid`](/csharp/data-grid) | The grid that draws the rows. Add columns and set grid options here. |
| `Model` | [`HierarchyModel`](/csharp/hierarchy-model) | The nodes, and which are expanded and selected. |

## See also

- [TreeGrid component](/components/tree-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
