# DataGridGroupDescriptor Class

A level of row grouping. Keys use value equality, including a null key.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DataGridGroupDescriptor : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridGroupDescriptor](/csharp/data-grid-group-descriptor)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `DataGridGroupDescriptor()` | Creates a `DataGridGroupDescriptor`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ComparerProperty` | `StyledProperty<IComparer?>` | Identifies the `Comparer` property. |
| `HeaderProperty` | `StyledProperty<string?>` | Identifies the `Header` property. |
| `KeySelectorProperty` | `StyledProperty<Func<object, object?>?>` | Identifies the `KeySelector` property. |
| `SortDirectionProperty` | `StyledProperty<DataGridSortDirection>` | Identifies the `SortDirection` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Comparer` | `IComparer?` | Orders group keys, independently of equality; null uses the column default comparer. |
| `Header` | `string?` | Prefix such as Status or Region. |
| `KeySelector` | `Func<object, object?>?` | Returns a stable key for a row. Null disables this descriptor. |
| `SortDirection` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | None preserves first occurrence in the sorted data; ascending/descending orders group keys. The default is `None`. |

## Used by

- [`DataGrid.GroupDescriptions`](/csharp/data-grid)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
