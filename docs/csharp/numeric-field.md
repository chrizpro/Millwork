# NumericField Class

A TextField that maintains a bounded numeric value alongside its editable text.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class NumericField : TextField
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox) → [TextField](/csharp/text-field) → [NumericField](/csharp/numeric-field)

<!-- inherits Avalonia.Controls.TextBox -->

## Examples

```csharp
using Avalonia.Controls;
using Millwork.Controls;

var quantity = new NumericField
{
    Label = "Quantity",
    Minimum = 1,
    Maximum = 10,
    Step = 1,
    Value = 2,
};

quantity.Increase();
```

## Constructors

| Name | Description |
| --- | --- |
| `NumericField()` | Creates a numeric field. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllowMouseWheelProperty` | `StyledProperty<bool>` | Identifies the `AllowMouseWheel` property. |
| `CanChangeValueProperty` | `StyledProperty<Func<double, bool>?>` | Identifies the `CanChangeValue` property. |
| `CharacterCountTextProperty` | `DirectProperty<TextField, string>` | Identifies the `CharacterCountText` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `CultureProperty` | `StyledProperty<CultureInfo?>` | Identifies the `Culture` property. |
| `DecimalPlacesProperty` | `StyledProperty<int>` | Identifies the `DecimalPlaces` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `FormatStringProperty` | `StyledProperty<string>` | Identifies the `FormatString` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsClearableProperty` | `StyledProperty<bool>` | Identifies the `IsClearable` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsPasswordProperty` | `StyledProperty<bool>` | Identifies the `IsPassword` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsPasswordRevealedProperty` | `StyledProperty<bool>` | Identifies the `IsPasswordRevealed` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsRequiredProperty` | `StyledProperty<bool>` | Identifies the `IsRequired` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsSpinEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsSpinEnabled` property. |
| `IsTextEditableProperty` | `StyledProperty<bool>` | Identifies the `IsTextEditable` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LargeStepProperty` | `StyledProperty<double>` | Identifies the `LargeStep` property. |
| `LeadingContentProperty` | `StyledProperty<object?>` | Identifies the `LeadingContent` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `LeadingContentTemplate` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `MaskProperty` | `StyledProperty<string?>` | Identifies the `Mask` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |
| `MinimumProperty` | `StyledProperty<double>` | Identifies the `Minimum` property. |
| `RequiredMarkerProperty` | `StyledProperty<string>` | Identifies the `RequiredMarker` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ReserveHelperSpaceProperty` | `StyledProperty<bool>` | Identifies the `ReserveHelperSpace` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowCharacterCountProperty` | `StyledProperty<bool>` | Identifies the `ShowCharacterCount` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowRevealButtonProperty` | `StyledProperty<bool>` | Identifies the `ShowRevealButton` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowStepButtonsProperty` | `StyledProperty<bool>` | Identifies the `ShowStepButtons` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `StepProperty` | `StyledProperty<double>` | Identifies the `Step` property. |
| `SubmitOnEnterProperty` | `StyledProperty<bool>` | Identifies the `SubmitOnEnter` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TrailingContentProperty` | `StyledProperty<object?>` | Identifies the `TrailingContent` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TrailingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `TrailingContentTemplate` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `UnmaskedTextProperty` | `DirectProperty<TextField, string>` | Identifies the `UnmaskedText` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `UpdateTriggerProperty` | `StyledProperty<NumericUpdateTrigger>` | Identifies the `UpdateTrigger` property. |
| `ValueProperty` | `StyledProperty<double>` | Identifies the `Value` property. |
| `VariantProperty` | `StyledProperty<FieldVariant>` | Identifies the `Variant` property. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AllowMouseWheel` | `bool` | Allows wheel stepping while focused, enabled, editable, and spin-enabled. False leaves wheel events to scrolling. |
| `CanChangeValue` | `Func<double, bool>?` | Decides whether a method or a step button can set a value. |
| `CharacterCountText` | `string` | The text of the counter, such as "12 / 80". Read-only. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Culture` | `CultureInfo?` | Parsing and formatting culture; null uses CurrentCulture. |
| `DecimalPlaces` | `int` | Value rounding precision, or -1 for no rounding. The default is `-1`. |
| `ErrorText` | `string?` | Validation text which replaces `HelperText`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `FormatString` | `string` | Standard numeric format used when synchronizing `Value` into text. The default is `"0.##"`. |
| `HelperText` | `string?` | Supporting text displayed below the surface unless an error is present. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsClearable` | `bool` | Shows a clear action while text is present. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsPassword` | `bool` | Masks what is typed, as in a password box: the text shows as dots and cannot be copied out. A reveal button is shown at the end of the field unless `ShowRevealButton` is off. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsPasswordRevealed` | `bool` | Whether a password field shows its text instead of masking it. Binds two-way, and the reveal button sets it. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsRequired` | `bool` | Shows a required marker. Use Form validation to enforce required input. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsSpinEnabled` | `bool` | Enables Up/Down and Shift+Up/Down keyboard stepping. The default is `true`. |
| `IsTextEditable` | `bool` | Whether the number can be typed. Turn it off with `ShowStepButtons` for a counter that changes only through its buttons and the arrow keys. The default is `true`. |
| `Label` | `string?` | Caption displayed above the entry surface. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LargeStep` | `double` | Step used with Shift+Up/Down. The default is `10`. |
| `LeadingContent` | `object?` | Content before the editor, such as a search icon or currency symbol. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContentTemplate` | `IDataTemplate?` | How the content at the start is drawn. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Mask` | `string?` | A pattern the text is shaped to as it is typed or pasted, such as `(000) 000-0000` for a phone number or `0000 0000 0000 0000` for a card number. `0` takes a digit, `A` a letter and `*` a letter or digit. Every other character is shown as it is. `UnmaskedText` is what was typed, without them. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Maximum` | `double` | Largest accepted value. The default is `100`. |
| `Minimum` | `double` | Smallest accepted value. |
| `RequiredMarker` | `string` | The mark after the label of a required field. The default is `"*"`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ReserveHelperSpace` | `bool` | Retains a supporting-text row to prevent validation layout jumps. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowCharacterCount` | `bool` | Shows how many characters have been typed under the field, at its right edge: "12 / 80" when `MaxLength` is set, and just "12" when it is not. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowRevealButton` | `bool` | Shows a Show and Hide button in a password field. Turn it off to reveal from your own control by binding `IsPasswordRevealed`. The default is `true`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowStepButtons` | `bool` | Shows a minus button before the number and a plus button after it, each moving the value by `Step`. With `IsTextEditable` off this is the compact counter used for quantities and guest counts. The buttons use the leading and trailing slots, so they replace any `LeadingContent` and `TrailingContent`. |
| `Size` | [`ControlSize`](/csharp/control-size) | Shared control size ramp. The default is `Medium`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Step` | `double` | How much the arrow keys, the step buttons, `Increase()` and `Decrease()` change the value. The default is `1`. |
| `SubmitOnEnter` | `bool` | Whether Enter invokes `Submit()` instead of being ignored. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TrailingContent` | `object?` | Content after the editor. Action controls retain their own keyboard focus. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TrailingContentTemplate` | `IDataTemplate?` | How the content at the end is drawn. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `UnmaskedText` | `string` | The characters typed into a masked field, without the mask's own punctuation: `5551234567` for `(555) 123-4567`. Read-only. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `UpdateTrigger` | [`NumericUpdateTrigger`](/csharp/numeric-update-trigger) | When text updates Value; Enter and CommitText always attempt a commit. The default is `PropertyChanged`. |
| `Value` | `double` | Two-way numeric value, constrained to `Minimum` through `Maximum`. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | Outlined or filled treatment. The default is `Outlined`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ClearText()` | `bool` | Clears the current text. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `CommitText()` | `bool` | Parses and commits the current text. |
| `Conceal()` | `bool` | Masks the password text. False when the field is not a password field or already masks it. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Decrease()` | `bool` | Subtracts `Step`. |
| `Increase()` | `bool` | Adds `Step`. |
| `OnParseFailed()` <span class="millwork-access">protected</span> | `void` | Raises `ParseFailed`. |
| `OnRevealChanged()` <span class="millwork-access">protected</span> | `void` | Raises `RevealChanged`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `OnSubmitted()` <span class="millwork-access">protected</span> | `void` | Raises `Submitted`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `OnTextCleared()` <span class="millwork-access">protected</span> | `void` | Raises `TextCleared`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `OnValueChanging(NumericValueChangingEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `ValueChanging`. |
| `OnValueCommitted()` <span class="millwork-access">protected</span> | `void` | Raises `ValueCommitted`. |
| `Reveal()` | `bool` | Shows the password text. False when the field is not a password field or already shows it. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `SetNumericValue(double)` | `bool` | Requests a bounded value while preserving the binding. |
| `SetText(string?)` | `void` | Replaces the text without replacing an existing binding. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Submit()` | `bool` | Commits the current text as an intent. Returns false when disabled or read-only. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ToggleReveal()` | `bool` | Toggles between masked and revealed display. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

::: details Declarations
```csharp
public bool CommitText();
public bool Decrease();
public bool Increase();
protected virtual void OnParseFailed();
protected virtual void OnValueChanging(NumericValueChangingEventArgs e);
protected virtual void OnValueCommitted();
public bool SetNumericValue(double value);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ParseFailed` | `EventArgs` | Raised when submitted text cannot be parsed in the current culture. |
| `RevealChanged` | `EventArgs` | Raised after the reveal state changes. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Submitted` | `EventArgs` | Raised when `Submit()` is invoked. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TextCleared` | `EventArgs` | Raised after non-empty text is cleared through `ClearText()`. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ValueChanging` | [`NumericValueChangingEventArgs`](/csharp/numeric-value-changing-event-args) | Raised before a method or a step button changes the value. Set Cancel to keep the old one. |
| `ValueCommitted` | `EventArgs` | Raised once when a change is finished: on Enter or on leaving the field after typing, and after a step or a method changes the value. With the default `UpdateTrigger`, `Value` itself follows each keystroke. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnParseFailed()` | Raises `ParseFailed`. |
| `void OnRevealChanged()` | Raises `RevealChanged`. |
| `void OnSubmitted()` | Raises `Submitted`. |
| `void OnTextCleared()` | Raises `TextCleared`. |
| `void OnValueChanging(NumericValueChangingEventArgs e)` | Raises `ValueChanging`. |
| `void OnValueCommitted()` | Raises `ValueCommitted`. |

## See also

- [NumericField component](/components/numeric-field)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
