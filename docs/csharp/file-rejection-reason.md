# FileRejectionReason Enum

Why a `FileUpload` turned a file away.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum FileRejectionReason
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [FileRejectionReason](/csharp/file-rejection-reason)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `FileType` | 0 | Its extension is not among `Accept`. |
| `TooLarge` | 1 | It is larger than `MaxFileSize`. |
| `TooMany` | 2 | It would take the list past `MaxFiles`. |
| `TooSmall` | 3 | It is smaller than the minimum file size. |
| `CustomValidation` | 4 | The application validation rule refused it. |

## Used by

- [`FileRejectedEventArgs.Reason`](/csharp/file-rejected-event-args)

## See also

- [FileUpload component](/components/file-upload)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
