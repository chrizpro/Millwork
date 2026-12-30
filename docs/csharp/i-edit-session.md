# IEditSession Interface

A draft being edited, with the members an editor such as `RecordEditor` needs. `EditSession` implements it.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public interface IEditSession
```


## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Draft` | `object` | The isolated editable record. |
| `Error` | `string?` | The current validation or persistence error. |
| `IsDirty` | `bool` | Whether the draft differs from accepted state. |
| `IsEditing` | `bool` | Whether a draft is open for editing. |
| `IsReadOnly` | `bool` | Whether user edits and saves are prevented. |
| `IsSaving` | `bool` | Whether validation or persistence is pending. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `BeginEdit()` | `bool` | Start a fresh copy of accepted state. |
| `Cancel()` | `void` | Cancel a pending save and restore accepted state. |
| `MarkChanged()` | `void` | Notify the session about changes to a nonobservable draft. |
| `SaveAsync(CancellationToken)` | `Task<bool>` | Validate and persist the draft, then accept only on success. |

::: details Declarations
```csharp
bool BeginEdit();
void Cancel();
void MarkChanged();
Task<bool> SaveAsync(CancellationToken cancellationToken = default);
```
:::

## Used by

- [`RecordEditor.Session`](/csharp/record-editor)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
