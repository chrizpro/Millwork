# EditSession&lt;T&gt; Class

Isolated record draft with asynchronous validation/persistence and accepted-value restoration.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class EditSession<T> : IDisposable, IEditSession
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EditSession&lt;T&gt;](/csharp/edit-session)  
**Implements:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable), [IEditSession](/csharp/i-edit-session)

## Constructors

| Name | Description |
| --- | --- |
| `EditSession(T, Func<T, T>)` | Starts a session, already editing, with a copy of the value as its draft. |

::: details Declarations
```csharp
public EditSession(T value, Func<T, T> copy);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AreEqual` | `Func<T, T, bool>?` | Compares the draft with the accepted value, so undoing a change by hand counts as unchanged. |
| `Copy` | `Func<T, T>` | Application supplied copy strategy; mutable members must be copied as deeply as editing requires. |
| `Draft` | `T` | The copy being edited. |
| `Error` | `string?` | Why the last save did not work, or null. |
| `IsDirty` | `bool` | Whether the draft differs from the accepted value. |
| `IsEditing` | `bool` | Whether the draft is being edited. |
| `IsReadOnly` | `bool` | Stops the draft from being edited or saved. |
| `IsSaving` | `bool` | Whether the draft is being saved. |
| `SaveDraftAsync` | `Func<T, CancellationToken, Task<string?>>?` | Return an error on failure; the application owns persistence. Acceptance waits for success. |
| `ValidateAsync` | `Func<T, CancellationToken, Task<string?>>?` | Checks the draft before it is saved. Return what is wrong, or null. |
| `Value` | `T` | The last accepted value. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `BeginEdit()` | `bool` | Starts again with a fresh copy of the accepted value. |
| `Cancel()` | `void` | Puts the draft back to the accepted value and ignores a save in progress. |
| `Dispose()` | `void` | Stops any save and stops watching the draft. |
| `MarkChanged()` | `void` | Says that the draft changed. Only needed when the draft does not report its own changes. |
| `ResetValue(T)` | `void` | Replace accepted state after an application reload; active saves are canceled. |
| `SaveAsync(CancellationToken)` | `Task<bool>` | Checks the draft, saves it and accepts it. Returns false, with `Error` set, when either step fails. |

::: details Declarations
```csharp
public bool BeginEdit();
public void Cancel();
public void Dispose();
public void MarkChanged();
public void ResetValue(T value);
public Task<bool> SaveAsync(CancellationToken cancellationToken = default);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Accepted` | `EventArgs` | Raised after a draft has been saved and accepted. |
| `Canceled` | `EventArgs` | Raised after the draft is abandoned. |
| `PropertyChanged` | `PropertyChangedEventArgs` | Raised when one of the session's properties changes. |

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
