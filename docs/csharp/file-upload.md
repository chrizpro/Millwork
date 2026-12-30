# FileUpload Class

Choose files to upload, by pressing a button or dropping them on the control, and see the chosen files listed with their sizes and progress.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class FileUpload : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [FileUpload](/csharp/file-upload)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Remarks

The button opens the file picker of the platform. Files are checked against `Accept`, `MaxFileSize` and `MaxFiles` before they are listed. `FileRejected` is raised for each one that fails.

## Constructors

| Name | Description |
| --- | --- |
| `FileUpload()` | Creates a `FileUpload`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AcceptProperty` | `StyledProperty<string?>` | Identifies the `Accept` property. |
| `AllowDropProperty` | `StyledProperty<bool>` | Identifies the `AllowDrop` property. |
| `AllowMultipleProperty` | `StyledProperty<bool>` | Identifies the `AllowMultiple` property. |
| `BrowseTextProperty` | `StyledProperty<string>` | Identifies the `BrowseText` property. |
| `DescriptionProperty` | `StyledProperty<string?>` | Identifies the `Description` property. |
| `HintProperty` | `DirectProperty<FileUpload, string>` | Identifies the `Hint` property. |
| `IsCompactProperty` | `StyledProperty<bool>` | Identifies the `IsCompact` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `MaxFileSizeProperty` | `StyledProperty<long>` | Identifies the `MaxFileSize` property. |
| `MaxFilesProperty` | `StyledProperty<int>` | Identifies the `MaxFiles` property. |
| `MinFileSizeProperty` | `StyledProperty<long>` | Identifies the `MinFileSize` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |
| `ValidateFileProperty` | `StyledProperty<Func<FileUploadEntry, bool>?>` | Identifies the `ValidateFile` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Accept` | `string?` | Extensions accepted, comma separated: `.png, .jpg, .pdf`. Empty accepts anything. |
| `AllowDrop` | `bool` | Allows dropping files. Browse remains available when false. The default is `true`. |
| `AllowMultiple` | `bool` | Whether more than one file can be chosen at a time. The default is `true`. |
| `BrowseText` | `string` | The caption of the button that opens the picker. The default is `"Choose files"`. |
| `Description` | `string?` | A second line in the drop zone. Without one, the accepted types and limits are described instead. |
| `Files` | `ObservableCollection<FileUploadEntry>` | The chosen files, in the order they were added. |
| `Hint` | `string` | The second line of the drop zone: the description, or the limits in words. Read-only. |
| `IsCompact` | `bool` | Just the button and the list, with no drop zone: for a form row, or a phone, where nothing is dragged. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `MaxFiles` | `int` | How many files the list can hold. Zero, the default, has no limit. |
| `MaxFileSize` | `long` | The largest file accepted, in bytes. Zero, the default, has no limit. |
| `MinFileSize` | `long` | Smallest accepted size in bytes. Zero has no minimum; unknown sizes are accepted. |
| `RemoveCommand` | `ICommand` | Removes the entry passed as its parameter. The remove button on each row runs it. |
| `Title` | `string?` | The first line in the drop zone. The default is `"Drop files here"`. |
| `ValidateFile` | `Func<FileUploadEntry, bool>?` | Additional file acceptance rule, after built-in type, size, and count checks. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `AddEntries(IEnumerable<FileUploadEntry>)` | `IReadOnlyList<FileUploadEntry>` | Checks entries against the limits and lists the ones that pass. |
| `AddFilesAsync(IEnumerable<IStorageFile>)` | `Task<IReadOnlyList<FileUploadEntry>>` | Checks platform files and adds the ones that pass. |
| `BrowseAsync()` | `Task` | Opens the platform file picker and adds what is chosen. |
| `FormatSize(long)` <span class="kit-access">static</span> | `string` | Formats a size the way a row shows it. |
| `Remove(FileUploadEntry)` | `bool` | Takes a file off the list. |

::: details Declarations
```csharp
public IReadOnlyList<FileUploadEntry> AddEntries(IEnumerable<FileUploadEntry> entries);
public Task<IReadOnlyList<FileUploadEntry>> AddFilesAsync(IEnumerable<IStorageFile> files);
public Task BrowseAsync();
public static string FormatSize(long bytes);
public bool Remove(FileUploadEntry entry);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `FileRejected` | [`FileRejectedEventArgs`](/csharp/file-rejected-event-args) | Raised for each file turned away. |
| `FileRemoved` | [`FileUploadEntry`](/csharp/file-upload-entry) | Raised when a listed file is removed. |
| `FilesAdded` | `IReadOnlyList<FileUploadEntry>` | Raised after files pass the checks and are listed. |

## See also

- [FileUpload component](/components/file-upload)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
