# DataGridRowDraft Class

The edited values of one row, before they are saved.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DataGridRowDraft : INotifyPropertyChanged
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataGridRowDraft](/csharp/data-grid-row-draft)  
**Implements:** [INotifyPropertyChanged](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifypropertychanged)

## Constructors

| Name | Description |
| --- | --- |
| `DataGridRowDraft(object, Dictionary<DataGridColumn, object?>)` | The edited values of one row, before they are saved. |

::: details Declarations
```csharp
public DataGridRowDraft(object item, Dictionary<DataGridColumn, object?> values);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Item` | `object` | The row being edited. |
| `Values` | `IReadOnlyDictionary<DataGridColumn, object?>` | The draft value of each column that can be written to. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `SetValue(DataGridColumn, object?)` | `void` | Changes one draft value. |

::: details Declarations
```csharp
public void SetValue(DataGridColumn column, object? value);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `PropertyChanged` | `PropertyChangedEventArgs` | Raised when a draft value changes. |

## Used by

- [`DataGrid.SaveRowAsync`](/csharp/data-grid)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
