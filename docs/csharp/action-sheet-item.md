# ActionSheetItem Class

One action in an ActionSheet: a full-width, touch-height row.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ActionSheetItem : Button
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button) → [ActionSheetItem](/csharp/action-sheet-item)

<!-- inherits Avalonia.Controls.Button -->

## Constructors

| Name | Description |
| --- | --- |
| `ActionSheetItem()` | Creates a `ActionSheetItem`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IsDestructiveProperty` | `StyledProperty<bool>` | Identifies the `IsDestructive` property. |
| `StaysOpenProperty` | `StyledProperty<bool>` | Identifies the `StaysOpen` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Icon` | `object?` | Content shown before the label. |
| `IsDestructive` | `bool` | Marks an action that deletes or cannot be undone. |
| `StaysOpen` | `bool` | Keeps the sheet open after this action runs. |

## Used by

- [`ActionSheetInvokedEventArgs.Item`](/csharp/action-sheet-invoked-event-args)

## See also

- [ActionSheet component](/components/action-sheet)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
