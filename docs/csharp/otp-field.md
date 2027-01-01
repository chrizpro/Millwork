# OtpField Class

A one-time code or PIN entered into a row of single-character boxes.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class OtpField : TextBox
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox) → [OtpField](/csharp/otp-field)

<!-- inherits Avalonia.Controls.TextBox -->

## Remarks

It is one text box that draws its text in boxes. Pasting and the keyboard of a phone therefore work as in any text box.

## Constructors

| Name | Description |
| --- | --- |
| `OtpField()` | Creates a `OtpField`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AutoSubmitProperty` | `StyledProperty<bool>` | Identifies the `AutoSubmit` property. |
| `BlurOnCompleteProperty` | `StyledProperty<bool>` | Identifies the `BlurOnComplete` property. |
| `CellsProperty` | `DirectProperty<OtpField, IReadOnlyList<OtpCell>>` | Identifies the `Cells` property. |
| `DigitsOnlyProperty` | `StyledProperty<bool>` | Identifies the `DigitsOnly` property. |
| `HasErrorProperty` | `StyledProperty<bool>` | Identifies the `HasError` property. |
| `IsCompleteProperty` | `DirectProperty<OtpField, bool>` | Identifies the `IsComplete` property. |
| `IsMaskedProperty` | `StyledProperty<bool>` | Identifies the `IsMasked` property. |
| `LengthProperty` | `StyledProperty<int>` | Identifies the `Length` property. |
| `VariantProperty` | `StyledProperty<FieldVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AutoSubmit` | `bool` | Submits a completed code while the field has focus. Restoring a value without focus does not submit. |
| `BlurOnComplete` | `bool` | Removes focus after completion, letting the platform dismiss its input keyboard. |
| `Cells` | `IReadOnlyList<OtpCell>` | The boxes, as the template draws them. Read-only. |
| `DigitsOnly` | `bool` | Accepts digits alone, and asks the platform for its numeric keyboard. The default is `true`. |
| `HasError` | `bool` | Switches the boxes to their error appearance, for a code that was rejected. |
| `IsComplete` | `bool` | Whether every box is filled. Read-only. |
| `IsMasked` | `bool` | Shows a dot in place of each character. |
| `Length` | `int` | How many characters the code has. The default is `6`. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | How the boxes are drawn: outlined, the default; filled with a tint; or flushed, a line under each character with no box around it. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ClearCode(bool)` | `void` | Clears the code and, optionally, its error state without replacing bindings. |
| `OnCompleted()` <span class="millwork-access">protected</span> | `void` | Raises `Completed`. Override to add reusable completion behavior. |
| `OnSubmitted()` <span class="millwork-access">protected</span> | `void` | Raises `Submitted`. |
| `SetCode(string?)` | `void` | Sets a pasted or restored code through the same sanitization path as user input. |
| `TrySubmit()` | `bool` | Submits the current code when complete. |

::: details Declarations
```csharp
public void ClearCode(bool clearError = true);
protected virtual void OnCompleted();
protected virtual void OnSubmitted();
public void SetCode(string? code);
public bool TrySubmit();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Completed` | `EventArgs` | Raised when the last box is filled. |
| `Submitted` | `EventArgs` | Raised when `TrySubmit()` accepts a complete code. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnCompleted()` | Raises `Completed`. Override to add reusable completion behavior. |
| `void OnSubmitted()` | Raises `Submitted`. |

## See also

- [OtpField component](/components/otp-field)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
