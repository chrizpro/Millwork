# FileUploadStatus Enum

Where a `FileUploadEntry` is in its upload.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum FileUploadStatus
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [FileUploadStatus](/csharp/file-upload-status)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var entry = new FileUploadEntry("report.pdf", 48_000) { Status = FileUploadStatus.Uploading, Progress = 40 };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Pending` | 0 | Chosen, not yet sent. |
| `Uploading` | 1 | Being sent; `Progress` says how far. |
| `Complete` | 2 | Sent. |
| `Failed` | 3 | Sending failed; `Error` says why. |

## Used by

- [`FileUploadEntry.Status`](/csharp/file-upload-entry)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
