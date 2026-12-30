# FileUploadEntry Class

One file in a `FileUpload`: its name and size, and how its upload is going.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class FileUploadEntry : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [FileUploadEntry](/csharp/file-upload-entry)

<!-- inherits Avalonia.AvaloniaObject -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new FileUpload();
control.FilesAdded += (sender, e) =>
{
    // e is a FileUploadEntry.
};
```

## Remarks

The control lists files and does not send them. Read `File`, upload it, and set `Status` and `Progress`. The row follows them.

## Constructors

| Name | Description |
| --- | --- |
| `FileUploadEntry(string, long?, IStorageFile?)` | One file in a `FileUpload`: its name and size, and how its upload is going. |

::: details Declarations
```csharp
public FileUploadEntry(string name, long? size, IStorageFile? file = null);
```
:::

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ErrorProperty` | `StyledProperty<string?>` | Identifies the `Error` property. |
| `IsFailedProperty` | `DirectProperty<FileUploadEntry, bool>` | Identifies the `IsFailed` property. |
| `IsUploadingProperty` | `DirectProperty<FileUploadEntry, bool>` | Identifies the `IsUploading` property. |
| `ProgressProperty` | `StyledProperty<double>` | Identifies the `Progress` property. |
| `StatusProperty` | `StyledProperty<FileUploadStatus>` | Identifies the `Status` property. |
| `StatusTextProperty` | `DirectProperty<FileUploadEntry, string>` | Identifies the `StatusText` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Error` | `string?` | Why the upload failed. |
| `File` | `IStorageFile?` | The platform file, to open and read. Null for an entry created in code. |
| `IsFailed` | `bool` | Whether `Status` is `Failed`. Read-only. |
| `IsUploading` | `bool` | Whether `Status` is `Uploading`. Read-only. |
| `Name` | `string` | The file's name, with its extension. |
| `Progress` | `double` | How far the upload is, from 0 to 100. |
| `Size` | `long?` | Its size in bytes, when the platform reported one. |
| `SizeText` | `string` | The size as a row shows it: `2.4 MB`. |
| `Status` | [`FileUploadStatus`](/csharp/file-upload-status) | Where the upload is. |
| `StatusText` | `string` | The second line of the row: the size, the progress, or what went wrong. Read-only. |

## Used by

- [`FileUpload.Files`](/csharp/file-upload)
- [`FileUpload.ValidateFile`](/csharp/file-upload)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
