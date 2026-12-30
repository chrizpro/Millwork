# FileRejectedEventArgs Class

Carries a file a `FileUpload` turned away, and why.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class FileRejectedEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [FileRejectedEventArgs](/csharp/file-rejected-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new FileUpload();
control.FileRejected += (sender, e) =>
{
    // e is a FileRejectedEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `FileRejectedEventArgs(string, FileRejectionReason)` | Carries a file a `FileUpload` turned away, and why. |

::: details Declarations
```csharp
public FileRejectedEventArgs(string name, FileRejectionReason reason);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Name` | `string` | The file's name. |
| `Reason` | [`FileRejectionReason`](/csharp/file-rejection-reason) | Why it was refused. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
