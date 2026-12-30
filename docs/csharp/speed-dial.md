# SpeedDial Class

A floating action button that fans out a few related actions when pressed: New, with Photo, Document and Folder behind it.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class SpeedDial : ItemsControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SpeedDial](/csharp/speed-dial)

<!-- inherits Avalonia.Controls.ItemsControl -->

## Constructors

| Name | Description |
| --- | --- |
| `SpeedDial()` | Creates a `SpeedDial`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CloseOnActionProperty` | `StyledProperty<bool>` | Identifies the `CloseOnAction` property. |
| `DirectionProperty` | `StyledProperty<SpeedDialDirection>` | Identifies the `Direction` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `OpenIconProperty` | `StyledProperty<object?>` | Identifies the `OpenIcon` property. |
| `OpenOnFocusProperty` | `StyledProperty<bool>` | Identifies the `OpenOnFocus` property. |
| `OpenOnHoverProperty` | `StyledProperty<bool>` | Identifies the `OpenOnHover` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CloseOnAction` | `bool` | Whether choosing an action closes the dial. The default is `true`. |
| `Direction` | [`SpeedDialDirection`](/csharp/speed-dial-direction) | Which way the actions open. The default is `Up`. |
| `Icon` | `object?` | What the main button shows. It turns a quarter-turn-and-a-half while open, so a plus reads as a close. The default is `"+"`. |
| `IsOpen` | `bool` | Whether the actions are showing. Binds two-way. |
| `OpenIcon` | `object?` | The icon on the button while the actions are shown. When null, the icon stays the same. |
| `OpenOnFocus` | `bool` | Shows the actions when the button gets the keyboard focus. |
| `OpenOnHover` | `bool` | Shows the actions when the pointer is over the button. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Close()` | `void` | Closes the actions. |
| `Open()` | `void` | Opens the actions. |

## See also

- [SpeedDial component](/components/speed-dial)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
