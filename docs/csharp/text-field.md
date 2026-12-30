# TextField Class

A themed single-line text field with label, supporting text, validation and a clear affordance.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class TextField : TextBox
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox) → [TextField](/csharp/text-field)  
**Derived:** [NumericField](/csharp/numeric-field), [SearchBar](/csharp/search-bar), [TextArea](/csharp/text-area)

<!-- inherits Avalonia.Controls.TextBox -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var email = new TextField
{
    Label = "Email",
    HelperText = "We never share it.",
    Variant = FieldVariant.Outlined,
    IsClearable = true,
};

email.Submitted += (_, _) => System.Diagnostics.Debug.WriteLine(email.Text);
```

## Constructors

| Name | Description |
| --- | --- |
| `TextField()` | Creates a single-line text field. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CharacterCountTextProperty` | `DirectProperty<TextField, string>` | Identifies the `CharacterCountText` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `IsClearableProperty` | `StyledProperty<bool>` | Identifies the `IsClearable` property. |
| `IsPasswordProperty` | `StyledProperty<bool>` | Identifies the `IsPassword` property. |
| `IsPasswordRevealedProperty` | `StyledProperty<bool>` | Identifies the `IsPasswordRevealed` property. |
| `IsRequiredProperty` | `StyledProperty<bool>` | Identifies the `IsRequired` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `LeadingContentProperty` | `StyledProperty<object?>` | Identifies the `LeadingContent` property. |
| `LeadingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `LeadingContentTemplate` property. |
| `MaskProperty` | `StyledProperty<string?>` | Identifies the `Mask` property. |
| `RequiredMarkerProperty` | `StyledProperty<string>` | Identifies the `RequiredMarker` property. |
| `ReserveHelperSpaceProperty` | `StyledProperty<bool>` | Identifies the `ReserveHelperSpace` property. |
| `ShowCharacterCountProperty` | `StyledProperty<bool>` | Identifies the `ShowCharacterCount` property. |
| `ShowRevealButtonProperty` | `StyledProperty<bool>` | Identifies the `ShowRevealButton` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `SubmitOnEnterProperty` | `StyledProperty<bool>` | Identifies the `SubmitOnEnter` property. |
| `TrailingContentProperty` | `StyledProperty<object?>` | Identifies the `TrailingContent` property. |
| `TrailingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `TrailingContentTemplate` property. |
| `UnmaskedTextProperty` | `DirectProperty<TextField, string>` | Identifies the `UnmaskedText` property. |
| `VariantProperty` | `StyledProperty<FieldVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CharacterCountText` | `string` | The text of the counter, such as "12 / 80". Read-only. |
| `ErrorText` | `string?` | Validation text which replaces `HelperText`. |
| `HelperText` | `string?` | Supporting text displayed below the surface unless an error is present. |
| `IsClearable` | `bool` | Shows a clear action while text is present. |
| `IsPassword` | `bool` | Masks what is typed, as in a password box: the text shows as dots and cannot be copied out. A reveal button is shown at the end of the field unless `ShowRevealButton` is off. |
| `IsPasswordRevealed` | `bool` | Whether a password field shows its text instead of masking it. Binds two-way, and the reveal button sets it. |
| `IsRequired` | `bool` | Shows a required marker. Use Form validation to enforce required input. |
| `Label` | `string?` | Caption displayed above the entry surface. |
| `LeadingContent` | `object?` | Content before the editor, such as a search icon or currency symbol. |
| `LeadingContentTemplate` | `IDataTemplate?` | How the content at the start is drawn. |
| `Mask` | `string?` | A pattern the text is shaped to as it is typed or pasted, such as `(000) 000-0000` for a phone number or `0000 0000 0000 0000` for a card number. `0` takes a digit, `A` a letter and `*` a letter or digit. Every other character is shown as it is. `UnmaskedText` is what was typed, without them. |
| `RequiredMarker` | `string` | The mark after the label of a required field. The default is `"*"`. |
| `ReserveHelperSpace` | `bool` | Retains a supporting-text row to prevent validation layout jumps. |
| `ShowCharacterCount` | `bool` | Shows how many characters have been typed under the field, at its right edge: "12 / 80" when `MaxLength` is set, and just "12" when it is not. |
| `ShowRevealButton` | `bool` | Shows a Show and Hide button in a password field. Turn it off to reveal from your own control by binding `IsPasswordRevealed`. The default is `true`. |
| `Size` | [`ControlSize`](/csharp/control-size) | Shared control size ramp. The default is `Medium`. |
| `SubmitOnEnter` | `bool` | Whether Enter invokes `Submit()` instead of being ignored. |
| `TrailingContent` | `object?` | Content after the editor. Action controls retain their own keyboard focus. |
| `TrailingContentTemplate` | `IDataTemplate?` | How the content at the end is drawn. |
| `UnmaskedText` | `string` | The characters typed into a masked field, without the mask's own punctuation: `5551234567` for `(555) 123-4567`. Read-only. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | Outlined or filled treatment. The default is `Outlined`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ClearText()` | `bool` | Clears the current text. |
| `Conceal()` | `bool` | Masks the password text. False when the field is not a password field or already masks it. |
| `OnRevealChanged()` <span class="kit-access">protected</span> | `void` | Raises `RevealChanged`. |
| `OnSubmitted()` <span class="kit-access">protected</span> | `void` | Raises `Submitted`. |
| `OnTextCleared()` <span class="kit-access">protected</span> | `void` | Raises `TextCleared`. |
| `Reveal()` | `bool` | Shows the password text. False when the field is not a password field or already shows it. |
| `SetText(string?)` | `void` | Replaces the text without replacing an existing binding. |
| `Submit()` | `bool` | Commits the current text as an intent. Returns false when disabled or read-only. |
| `ToggleReveal()` | `bool` | Toggles between masked and revealed display. |

::: details Declarations
```csharp
public bool ClearText();
public bool Conceal();
protected virtual void OnRevealChanged();
protected virtual void OnSubmitted();
protected virtual void OnTextCleared();
public bool Reveal();
public void SetText(string? text);
public bool Submit();
public bool ToggleReveal();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `RevealChanged` | `EventArgs` | Raised after the reveal state changes. |
| `Submitted` | `EventArgs` | Raised when `Submit()` is invoked. |
| `TextCleared` | `EventArgs` | Raised after non-empty text is cleared through `ClearText()`. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnRevealChanged()` | Raises `RevealChanged`. |
| `void OnSubmitted()` | Raises `Submitted`. |
| `void OnTextCleared()` | Raises `TextCleared`. |

## See also

- [TextField component](/components/text-field)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
