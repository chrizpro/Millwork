# FilterChoice Record

One entry in a filter's list of values.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record FilterChoice
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [FilterChoice](/csharp/filter-choice)

## Constructors

| Name | Description |
| --- | --- |
| `FilterChoice(string, FilterValue)` | One entry in a filter's list of values. |

::: details Declarations
```csharp
public FilterChoice(string Label, FilterValue Value);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Label` | `string` | What the choice is called. |
| `Value` | [`FilterValue`](/csharp/filter-value) | The value a cell is compared with. |

## Used by

- [`DataGridColumn.FilterChoices`](/csharp/data-grid-column)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
