# MillworkAdaptive Class

Provides attached properties and helpers that configure inherited adaptive overrides without XAML, or
report which values a control currently resolves.

**Namespace:** `Millwork.Adaptive`  
**Assembly:** `Millwork.dll`

```csharp
public static class MillworkAdaptive
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [MillworkAdaptive](/csharp/millwork-adaptive)

## Examples

```csharp
using Avalonia.Controls;
using Millwork.Adaptive;

var root = new StackPanel();
MillworkAdaptive.SetFormFactor(root, FormFactor.Compact);
MillworkAdaptive.SetInputMode(root, InputMode.Touch);

// Descendants inherit the overrides.
var effective = MillworkAdaptive.ResolveFormFactor(root);

// Return this subtree to automatic detection.
MillworkAdaptive.SetFormFactor(root, null);
MillworkAdaptive.SetInputMode(root, null);
```

## Remarks

An override changes adaptive behavior, not the actual window size or your application's layout. Widths
at a boundary belong to the smaller category.

`CompactMaxWidth` and `MediumMaxWidth` are static. Configure them at application startup; changing them
is not itself a notification that refreshes existing controls.

`FormFactor` has the values `Compact`, `Medium` and `Expanded`. `InputMode` has `Pointer` and `Touch`.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FormFactorProperty` | `AttachedProperty<FormFactor?>` | Identifies the `FormFactor` property. |
| `InputModeProperty` | `AttachedProperty<InputMode?>` | Identifies the `InputMode` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CompactMaxWidth` <span class="millwork-access">static</span> | `double` | Widest window still treated as `Compact`, in device-independent pixels. Set it before the first control is created; changing it later does not re-notify. |
| `MediumMaxWidth` <span class="millwork-access">static</span> | `double` | Widest window still treated as `Medium`, in device-independent pixels. |

## Attached properties

| Name | Type | Description |
| --- | --- | --- |
| `FormFactor` | [`FormFactor`](/csharp/form-factor)`?` | Forces the form factor for a subtree, overriding the measured window width. Inherited. |
| `InputMode` | [`InputMode`](/csharp/input-mode)`?` | Forces the input mode for a subtree, overriding what the last pointer event reported. Inherited. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `FromWidth(double)` <span class="millwork-access">static</span> | [`FormFactor`](/csharp/form-factor) | Classifies a window width against the breakpoints. |
| `GetFormFactor(StyledElement)` <span class="millwork-access">static</span> | [`FormFactor`](/csharp/form-factor)`?` | Reads the `FormFactorProperty` override. Null means "measure instead". |
| `GetInputMode(StyledElement)` <span class="millwork-access">static</span> | [`InputMode`](/csharp/input-mode)`?` | Reads the `InputModeProperty` override. Null means "detect instead". |
| `ResolveFormFactor(StyledElement)` <span class="millwork-access">static</span> | [`FormFactor`](/csharp/form-factor) | The form factor in force for `element`: the nearest override if there is one, otherwise the width of the window it is in. |
| `ResolveInputMode(StyledElement)` <span class="millwork-access">static</span> | [`InputMode`](/csharp/input-mode) | The input mode in force for `element`: the nearest override if there is one, otherwise what the last pointer event on its window reported. |
| `SetFormFactor(StyledElement, FormFactor?)` <span class="millwork-access">static</span> | `void` | Forces the form factor for `element` and everything beneath it. |
| `SetInputMode(StyledElement, InputMode?)` <span class="millwork-access">static</span> | `void` | Forces the input mode for `element` and everything beneath it. |

::: details Declarations
```csharp
public static FormFactor FromWidth(double width);
public static FormFactor? GetFormFactor(StyledElement element);
public static InputMode? GetInputMode(StyledElement element);
public static FormFactor ResolveFormFactor(StyledElement element);
public static InputMode ResolveInputMode(StyledElement element);
public static void SetFormFactor(StyledElement element, FormFactor? value);
public static void SetInputMode(StyledElement element, InputMode? value);
```
:::

## See also

- [Adaptive axis](/guide/adaptive)
- [Touch-friendly layout](/recipes/touch-layout)
- [Class index](/csharp/classes)
- [Millwork.Adaptive namespace](/csharp/namespaces/adaptive)
