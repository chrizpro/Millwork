# DataGridColumnGroup Class

A spanning header above referenced columns or nested groups.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DataGridColumnGroup : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridColumnGroup](/csharp/data-grid-column-group)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `DataGridColumnGroup()` | Creates a `DataGridColumnGroup`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Columns` | `AvaloniaList<DataGridColumn>` | Columns referenced from DataGrid.Columns. |
| `Groups` | `AvaloniaList<DataGridColumnGroup>` | Nested header groups. |
| `Header` | `object?` | Spanning header content. |
| `HeaderTemplate` | `IDataTemplate?` | Builds custom header controls separately for each visible span. |

## Used by

- [`DataGrid.HeaderGroups`](/csharp/data-grid)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
