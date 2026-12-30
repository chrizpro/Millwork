# OTP Field

## Overview

A row of boxes for a one-time code from a text message or an app, or for a PIN.

## Examples

### Basic use

<Example
  example="otp-field"
  poster="/snapshots/fig-otp-field-light.png"
  posterDark="/snapshots/fig-otp-field-dark.png"
  :height="600"
  caption="Type, paste a code with spaces in it, or turn masking on." />

```xml
<mw:OtpField Length="6" Text="{Binding Code}" Completed="OnCodeCompleted" />
```

`Completed` is raised when the last box is filled, so you can check the code without a button.

People can paste the code. Spaces and dashes are removed, so `123 456` fills six boxes. Phones show the number keyboard. For
codes with letters, set `DigitsOnly="False"`.

### Without boxes

```xml
<mw:OtpField Length="6" Variant="Flushed" />
```

`Variant` is `Outlined`, `Filled`, or `Flushed` with only a line under each digit.

## Usage notes

- **When the code is wrong**, set `HasError="True"` and empty `Text`. Focus stays in the field, so people can try again.
- **For a PIN**, set `IsMasked="True"` to hide the digits.
- **To send the code as soon as it is complete**, set `AutoSubmit="True"` and handle `Submitted`.
- **To close the phone's keyboard** when the code is complete, set `BlurOnComplete="True"`.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`OtpField`](/csharp/otp-field) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AutoSubmit` | `bool` | `false` | Submits a completed code while the field has focus. Restoring a value without focus does not submit. |
| `BlurOnComplete` | `bool` | `false` | Removes focus after completion, letting the platform dismiss its input keyboard. |
| `Cells` | `IReadOnlyList<`[`OtpCell`](/csharp/otp-cell)`>` | `—` | The boxes as the template draws them. |
| `DigitsOnly` | `bool` | `true` | Accepts digits alone, and asks for the numeric keyboard. |
| `HasError` | `bool` | `false` | Switches the boxes to their error appearance. |
| `IsComplete` | `bool` | `—` | Whether every box is filled. |
| `IsMasked` | `bool` | `false` | Shows a dot in place of each character. |
| `Length` | `int` | `6` | How many boxes, from 1 to 12. |
| `Text` | `string?` | `null` | The code typed so far. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox))</span> |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | `Outlined` | The surface of each digit box. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearCode(bool clearError = true)` | `void` | Clears the code and optionally HasError without replacing bindings. |
| `SetCode(string? code)` | `void` | Sets a code through normal sanitization. |
| `TrySubmit()` | `bool` | Raises Submitted only when every box is filled. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Completed` | `EventArgs` | The last box was filled. |
| `Submitted` | `EventArgs` | TrySubmit accepted a complete code. |
| `TextChanged` | `TextChangedEventArgs` | Raised as the text changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|OtpField`. A name with a colon is a state: add it to the type, as in `mw|OtpField:complete`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:field-outlined`, `:field-filled`, `:field-flushed` | Pseudo-classes set from `Variant`. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:complete` | Every cell is filled. |
| `:error` | `HasError` is true. |
| `:field-filled`, `:field-flushed`, `:field-outlined` | `Variant` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Border of the cell. |
| `MillworkBrushFocusRing` | Border of the items control. |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushOutlineStrong` | Border. |
| `MillworkBrushSurfaceRaised` | Background. |
| `MillworkBrushSurfaceVariant` | Background in `:field-filled`. |
| `MillworkFontSizeXl` | Text size. |
| `MillworkRadiusMd` | Corners. |
