# ColorField Class

A field that shows a color and its hex value, and opens a ColorPicker to change it.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class ColorField : PickerField
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [PickerField](/csharp/picker-field) → [ColorField](/csharp/color-field)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Remarks

The picker opens in a popup under the field, or in a sheet when the window is compact.

## Constructors

| Name | Description |
| --- | --- |
| `ColorField()` | Creates a `ColorField`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectColorProperty` | `StyledProperty<Func<Color, bool>?>` | Identifies the `CanSelectColor` property. |
| `ColorProperty` | `StyledProperty<Color>` | Identifies the `Color` property. |
| `DraftColorProperty` | `DirectProperty<ColorField, Color>` | Identifies the `DraftColor` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `HexTextProperty` | `DirectProperty<ColorField, string>` | Identifies the `HexText` property. |
| `IsAlphaEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsAlphaEnabled` property. |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `PaletteProperty` | `StyledProperty<IEnumerable<Color>>` | Identifies the `Palette` property. |
| `PreviewBrushProperty` | `DirectProperty<ColorField, IBrush>` | Identifies the `PreviewBrush` property. |
| `RequireConfirmationProperty` | `StyledProperty<bool>` | Identifies the `RequireConfirmation` property. |
| `SupportingTextProperty` | `DirectProperty<PickerField, string?>` | Identifies the `SupportingText` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectColor` | `Func<Color, bool>?` | Decides which colors can be chosen. A refused color shows an error. |
| `Color` | `Color` | The chosen color. Binds two-way. |
| `DraftColor` | `Color` | The color being tried out while the picker is open. Read-only. |
| `ErrorText` | `string?` | Validation message. Non-empty switches to the error appearance and replaces `HelperText`. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `HelperText` | `string?` | Guidance below the picker. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `HexText` | `string` | The current color as the field writes it. Read-only. |
| `IsAlphaEnabled` | `bool` | Offers an opacity strip, and keeps the alpha channel of the color. |
| `IsOpen` | `bool` | Whether the picker is showing. Binds two-way. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `Label` | `string?` | Caption above the picker. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `Palette` | `IEnumerable<Color>` | The swatches offered in the picker. |
| `PreviewBrush` | `IBrush` | A brush of the current color, for the swatch in the field. Read-only. |
| `RequireConfirmation` | `bool` | Keeps a new color as a draft until it is applied, with Apply and Cancel buttons in the picker. |
| `SupportingText` | `string?` | The line under the picker: the error if there is one, the helper text otherwise. Read-only. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `UsesSheet` | `bool` | Whether the picker would open in a sheet rather than a popup right now. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `AcceptColor()` | `bool` | Keeps the draft color and closes the picker. |
| `CancelColor()` | `bool` | Goes back to the color from before the picker opened, and closes it. |
| `ClearColor()` | `void` | Clears the selected color to transparent. |
| `Close()` | `bool` | Closes the picker presentation. |
| `OnClosed()` <span class="millwork-access">protected</span> | `void` | Raises `Closed`. |
| `OnOpened()` <span class="millwork-access">protected</span> | `void` | Raises `Opened`. |
| `Open()` | `bool` | Opens the adaptive picker presentation. |
| `PreviewColor(Color, InputChangeSource)` | `bool` | Tries out a color. Without `RequireConfirmation`, the field takes it straight away. |
| `ReportSelectionError(string?)` <span class="millwork-access">protected</span> | `void` | Reports picker rejection without replacing an application-supplied ErrorText. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |

::: details Declarations
```csharp
public bool AcceptColor();
public bool CancelColor();
public void ClearColor();
public bool Close();
protected virtual void OnClosed();
protected virtual void OnOpened();
public bool Open();
public bool PreviewColor(Color color, InputChangeSource source = InputChangeSource.Programmatic);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Accepted` | [`PickerValueEventArgs<Color>`](/csharp/picker-value-event-args) | Raised when a color is kept. |
| `Canceled` | `EventArgs` | Raised when a draft color is abandoned. |
| `Closed` | `EventArgs` | Raised after the picker closes. |
| `Opened` | `EventArgs` | Raised after the picker opens. |
| `PreviewChanged` | [`PickerValueEventArgs<Color>`](/csharp/picker-value-event-args) | Raised while a color is being tried out. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnClosed()` | Raises `Closed`. |
| `void OnOpened()` | Raises `Opened`. |

## See also

- [ColorPicker component](/components/color-picker)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
