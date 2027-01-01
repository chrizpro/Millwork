# File Upload

## Overview

A place to drop or choose files, with a list of the files under it. It checks the type, the size and the number of files, and
shows the progress of each.

It does not send anything. Your code does the upload and tells the control how far it is.

## Examples

### Basic use

```xml
<mw:FileUpload x:Name="Attachments"
               Accept=".png, .jpg, .pdf"
               MaxFileSize="10485760"
               MaxFiles="5"
               FilesAdded="OnFilesAdded" />
```

<Example example="file-upload" poster="/snapshots/fig-file-upload-light.png" posterDark="/snapshots/fig-file-upload-dark.png" :height="560" caption="Drag files in or use the native picker; type, size and count limits are checked first." />

`Accept` lists the allowed file extensions. `MaxFileSize` is in bytes, and zero means no limit, as it does for `MaxFiles`.

### Sending the files

`FilesAdded` gives you the files that passed the checks. Send each one, and set its `Status` and `Progress` as you go. The
list updates by itself.

```csharp
private async void OnFilesAdded(object? sender, IReadOnlyList<FileUploadEntry> entries)
{
    foreach (var entry in entries)
    {
        entry.Status = FileUploadStatus.Uploading;
        await uploader.SendAsync(entry.File!, value => entry.Progress = value);
        entry.Status = FileUploadStatus.Complete;
    }
}
```

When an upload fails, set `Status` to `Failed` and put the reason in `Error`.

## Usage notes

- **To tell people why a file was refused**, handle `FileRejected`. Its `Reason` is `FileType`, `TooLarge`, `TooSmall`,
  `TooMany` or `CustomValidation`.
- **For a check of your own**, set `ValidateFile`.
- **For a single file**, such as a profile picture, set `AllowMultiple="False"`. A new file then replaces the old one.
- **In a small space**, such as a comment box, set `IsCompact="True"`.
- `Title`, `Description` and `BrowseText` change the wording.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`FileUpload`](/csharp/file-upload) and [`FileUploadEntry`](/csharp/file-upload-entry) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accept` | `string?` | `null` | Comma-separated extensions or picker patterns. |
| `AllowDrop` | `bool` | `true` | Allows dropping files. Browse remains available when false. |
| `AllowMultiple` | `bool` | `true` | Allows a queue; false replaces the current file. |
| `BrowseText` | `string` | `"Choose files"` | The caption of the button that opens the picker. |
| `Description` | `string?` | `null` | A second line in the drop zone. Without one, the accepted types and limits are described instead. |
| `Files` | `ObservableCollection<`[`FileUploadEntry`](/csharp/file-upload-entry)`>` | `—` | Accepted queue displayed by the control. |
| `FileUploadEntry.Error` | `string?` | `null` | Why the upload failed. |
| `FileUploadEntry.File` | `IStorageFile?` | `—` | The platform file, to open and read. Null for an entry created in code. |
| `FileUploadEntry.IsFailed` | `bool` | `—` | Whether Status is Failed. |
| `FileUploadEntry.IsUploading` | `bool` | `—` | Whether Status is Uploading. |
| `FileUploadEntry.Name` | `string` | `—` | The file's name, with its extension. |
| `FileUploadEntry.Progress` | `double` | `0` | How far the upload is, from 0 to 100. |
| `FileUploadEntry.Size` | `long?` | `—` | Its size in bytes, when the platform reported one. |
| `FileUploadEntry.SizeText` | `string` | `—` | The size as a row shows it: 2.4 MB. |
| `FileUploadEntry.Status` | [`FileUploadStatus`](/csharp/file-upload-status) | `Pending` | Where the upload is. |
| `FileUploadEntry.StatusText` | `string` | `—` | The second line of the row: the size, the progress, or what went wrong. |
| `Hint` | `string` | `—` | Read-only description generated from limits unless Description is supplied. |
| `IsCompact` | `bool` | `false` | Uses a smaller attachment presentation. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `MaxFiles` | `int` | `0` | Queue limit; zero is unlimited. |
| `MaxFileSize` | `long` | `0` | Per-file byte limit; zero is unlimited. |
| `MinFileSize` | `long` | `0` | Smallest accepted size in bytes. Zero has no minimum; unknown sizes are accepted. |
| `RemoveCommand` | `ICommand` | `—` | Removes the entry passed as its parameter. The remove button on each row runs it. |
| `Title` | `string?` | `"Drop files here"` | The first line in the drop zone. |
| `ValidateFile` | `Func<`[`FileUploadEntry`](/csharp/file-upload-entry)`, bool>?` | `null` | Additional file acceptance rule, after built-in type, size, and count checks. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `AddEntries(IEnumerable<FileUploadEntry> entries)` | `IReadOnlyList<`[`FileUploadEntry`](/csharp/file-upload-entry)`>` | Validates and queues entries; useful for tests and custom pickers. |
| `AddFilesAsync(IEnumerable<IStorageFile> files)` | `Task<IReadOnlyList<`[`FileUploadEntry`](/csharp/file-upload-entry)`>>` | Reads platform metadata, validates and queues files. |
| `BrowseAsync()` | `Task` | Opens the platform picker and adds accepted files. |
| `FormatSize(long bytes)` | `string` | Formats bytes as the built-in queue does. |
| `Remove(FileUploadEntry entry)` | `bool` | Removes an entry and reports whether it was present. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `FilesAdded` | `IReadOnlyList<`[`FileUploadEntry`](/csharp/file-upload-entry)`>` | Accepted entries ready for application upload. |
| `FileRejected` | [`FileRejectedEventArgs`](/csharp/file-rejected-event-args) | A rejected name and reason. |
| `FileRemoved` | [`FileUploadEntry`](/csharp/file-upload-entry) | An entry removed by the user or code. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|FileUpload`. A name with a colon is a state: add it to the type, as in `mw|FileUpload:compact`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `FileUpload` | Apply styles or replace the control theme. FileUploadEntry holds queue data rather than a visual template. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:compact` | `IsCompact` is true. |
| `:drag-over` | Files are held over it and can be dropped. |
| `:has-files` | At least one file is listed. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Line of the dash. |
| `MillworkBrushDangerText` | Text of the text. |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushForegroundMuted` | Text of the hint; line of the icon; text of the text. |
| `MillworkBrushOutline` | Border of the frame. |
| `MillworkBrushOutlineStrong` | Border. |
| `MillworkBrushPrimary` | Line of the dash in `:drag-over`. |
| `MillworkBrushPrimarySubtle` | Background of the icon; background of the fill in `:drag-over`. |
| `MillworkBrushPrimaryText` | Line of the icon. |
| `MillworkBrushSurfaceRaised` | Background of the frame. |
| `MillworkBrushSurfaceVariant` | Background of the frame. |
| `MillworkFontSizeSm` | Text size of the hint; text size of the text. |
| `MillworkRadiusLg` | Corners. |
| `MillworkRadiusMd` | Corners of the frame. |
| `MillworkRadiusSm` | Corners of the frame. |
