# TextArea Class

A multiline TextField with the same label, validation and supporting-text contract.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class TextArea : TextField
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox) → [TextField](/csharp/text-field) → [TextArea](/csharp/text-area)

<!-- inherits Avalonia.Controls.TextBox -->

## Examples

```csharp
using Avalonia.Controls;
using Millwork.Controls;

var notes = new TextArea
{
    Label = "Notes",
    HelperText = "Shown to the reviewer.",
};
```

## Constructors

| Name | Description |
| --- | --- |
| `TextArea()` | Creates a multiline text area. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AutoSizeProperty` | `StyledProperty<bool>` | Identifies the `AutoSize` property. |
| `CharacterCountTextProperty` | `DirectProperty<TextField, string>` | Identifies the `CharacterCountText` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsClearableProperty` | `StyledProperty<bool>` | Identifies the `IsClearable` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsPasswordProperty` | `StyledProperty<bool>` | Identifies the `IsPassword` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsPasswordRevealedProperty` | `StyledProperty<bool>` | Identifies the `IsPasswordRevealed` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsRequiredProperty` | `StyledProperty<bool>` | Identifies the `IsRequired` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContentProperty` | `StyledProperty<object?>` | Identifies the `LeadingContent` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `LeadingContentTemplate` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `MaskProperty` | `StyledProperty<string?>` | Identifies the `Mask` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `MaxRowsProperty` | `StyledProperty<int>` | Identifies the `MaxRows` property. |
| `MinRowsProperty` | `StyledProperty<int>` | Identifies the `MinRows` property. |
| `RequiredMarkerProperty` | `StyledProperty<string>` | Identifies the `RequiredMarker` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ReserveHelperSpaceProperty` | `StyledProperty<bool>` | Identifies the `ReserveHelperSpace` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowCharacterCountProperty` | `StyledProperty<bool>` | Identifies the `ShowCharacterCount` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowRevealButtonProperty` | `StyledProperty<bool>` | Identifies the `ShowRevealButton` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `SubmitOnEnterProperty` | `StyledProperty<bool>` | Identifies the `SubmitOnEnter` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TrailingContentProperty` | `StyledProperty<object?>` | Identifies the `TrailingContent` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TrailingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `TrailingContentTemplate` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `UnmaskedTextProperty` | `DirectProperty<TextField, string>` | Identifies the `UnmaskedText` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `VariantProperty` | `StyledProperty<FieldVariant>` | Identifies the `Variant` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AutoSize` | `bool` | Grows with the text, from `MinRows` to `MaxRows` lines, and scrolls after that. Off, the area keeps the height it is given. |
| `CharacterCountText` | `string` | The text of the counter, such as "12 / 80". Read-only. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ErrorText` | `string?` | Validation text which replaces `HelperText`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `HelperText` | `string?` | Supporting text displayed below the surface unless an error is present. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsClearable` | `bool` | Shows a clear action while text is present. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsPassword` | `bool` | Masks what is typed, as in a password box: the text shows as dots and cannot be copied out. A reveal button is shown at the end of the field unless `ShowRevealButton` is off. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsPasswordRevealed` | `bool` | Whether a password field shows its text instead of masking it. Binds two-way, and the reveal button sets it. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsRequired` | `bool` | Shows a required marker. Use Form validation to enforce required input. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Label` | `string?` | Caption displayed above the entry surface. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContent` | `object?` | Content before the editor, such as a search icon or currency symbol. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContentTemplate` | `IDataTemplate?` | How the content at the start is drawn. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Mask` | `string?` | A pattern the text is shaped to as it is typed or pasted, such as `(000) 000-0000` for a phone number or `0000 0000 0000 0000` for a card number. `0` takes a digit, `A` a letter and `*` a letter or digit. Every other character is shown as it is. `UnmaskedText` is what was typed, without them. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `MaxRows` | `int` | Most lines shown while `AutoSize` is on, before the text scrolls. Ten by default. |
| `MinRows` | `int` | Fewest lines shown while `AutoSize` is on. Three by default. |
| `RequiredMarker` | `string` | The mark after the label of a required field. The default is `"*"`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ReserveHelperSpace` | `bool` | Retains a supporting-text row to prevent validation layout jumps. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowCharacterCount` | `bool` | Shows how many characters have been typed under the field, at its right edge: "12 / 80" when `MaxLength` is set, and just "12" when it is not. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowRevealButton` | `bool` | Shows a Show and Hide button in a password field. Turn it off to reveal from your own control by binding `IsPasswordRevealed`. The default is `true`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Size` | [`ControlSize`](/csharp/control-size) | Shared control size ramp. The default is `Medium`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `SubmitOnEnter` | `bool` | Whether Enter invokes `Submit()` instead of being ignored. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TrailingContent` | `object?` | Content after the editor. Action controls retain their own keyboard focus. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TrailingContentTemplate` | `IDataTemplate?` | How the content at the end is drawn. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `UnmaskedText` | `string` | The characters typed into a masked field, without the mask's own punctuation: `5551234567` for `(555) 123-4567`. Read-only. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | Outlined or filled treatment. The default is `Outlined`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ClearText()` | `bool` | Clears the current text. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Conceal()` | `bool` | Masks the password text. False when the field is not a password field or already masks it. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `OnRevealChanged()` <span class="millwork-access">protected</span> | `void` | Raises `RevealChanged`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `OnSubmitted()` <span class="millwork-access">protected</span> | `void` | Raises `Submitted`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `OnTextCleared()` <span class="millwork-access">protected</span> | `void` | Raises `TextCleared`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Reveal()` | `bool` | Shows the password text. False when the field is not a password field or already shows it. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `SetText(string?)` | `void` | Replaces the text without replacing an existing binding. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Submit()` | `bool` | Commits the current text as an intent. Returns false when disabled or read-only. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ToggleReveal()` | `bool` | Toggles between masked and revealed display. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `RevealChanged` | `EventArgs` | Raised after the reveal state changes. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Submitted` | `EventArgs` | Raised when `Submit()` is invoked. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TextCleared` | `EventArgs` | Raised after non-empty text is cleared through `ClearText()`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnRevealChanged()` | Raises `RevealChanged`. |
| `void OnSubmitted()` | Raises `Submitted`. |
| `void OnTextCleared()` | Raises `TextCleared`. |

## See also

- [TextArea component](/components/text-area)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
