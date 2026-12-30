# RecordEditor Class

Template-driven record editing actions for any IEditSession.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class RecordEditor : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [RecordEditor](/csharp/record-editor)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `RecordEditor()` | Creates a `RecordEditor`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `EditorTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `EditorTemplate` property. |
| `SessionProperty` | `StyledProperty<IEditSession?>` | Identifies the `Session` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `EditorTemplate` | `IDataTemplate?` | The fields to show, bound to the draft. |
| `Session` | [`IEditSession`](/csharp/i-edit-session)`?` | The draft to edit. The editor's buttons start, save and cancel it. |

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
