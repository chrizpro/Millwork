# Validation Class

Validation for any form control, as attached properties: rules, when they run, and where the message goes.

**Namespace:** `Millwork.Validation`  
**Assembly:** `Millwork.dll`

```csharp
public static class Validation
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [Validation](/csharp/validation)

## Remarks

A field is any control with rules attached.

**The value.** Each control is read from the property it is for: `Text` on a text field, `SelectedItem` on a dropdown, `IsChecked` on a checkbox and `Value` on a slider. Set `Validation.ValueProperty` to use another one.

**The message.** When a rule fails, the message appears in the `ErrorText` of the control. An `ErrorText` that you set yourself wins, so an error from your server stays visible. A control without `ErrorText` still gets the `invalid` class and `Validation.Error`. Show that with a `ValidationMessage`.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DependsOnProperty` | `AttachedProperty<string?>` | Identifies the `DependsOn` property. |
| `ErrorProperty` | `AttachedProperty<string?>` | Identifies the `Error` property. |
| `IsDirtyProperty` | `AttachedProperty<bool>` | Identifies the `IsDirty` property. |
| `IsTouchedProperty` | `AttachedProperty<bool>` | Identifies the `IsTouched` property. |
| `IsValidatingProperty` | `AttachedProperty<bool>` | Identifies the `IsValidating` property. |
| `IsValidProperty` | `AttachedProperty<bool>` | Identifies the `IsValid` property. |
| `ModeProperty` | `AttachedProperty<ValidationMode>` | Identifies the `Mode` property. |
| `NameProperty` | `AttachedProperty<string?>` | Identifies the `Name` property. |
| `RuleProperty` | `AttachedProperty<string?>` | Identifies the `Rule` property. |
| `RulesProperty` | `AttachedProperty<ValidationRuleCollection?>` | Identifies the `Rules` property. |
| `ValuePropertyProperty` | `AttachedProperty<AvaloniaProperty?>` | Identifies the `ValueProperty` property. |

## Attached properties

| Name | Type | Description |
| --- | --- | --- |
| `DependsOn` | `string?` | Defines the Validation.DependsOn attached property: other fields this field's rules read. |
| `Error` | `string?` | Defines the Validation.Error attached property: the current message, or null. |
| `IsDirty` | `bool` | Defines the Validation.IsDirty attached property: true once the value has changed. |
| `IsTouched` | `bool` | Defines the Validation.IsTouched attached property: true once the field has had focus and lost it. |
| `IsValidating` | `bool` | Defines the Validation.IsValidating attached property: true while an asynchronous rule is waiting. |
| `IsValid` | `bool` | Defines the Validation.IsValid attached property: whether the field passes its synchronous rules right now, shown or not. |
| `Mode` | [`ValidationMode`](/csharp/validation-mode) | Defines the Validation.Mode attached property. Inherited, so set it once on a form. |
| `Name` | `string?` | Defines the Validation.Name attached property: the field's name in messages. |
| `Rule` | `string?` | Defines the Validation.Rule attached property: rules in short form. |
| `Rules` | [`ValidationRuleCollection`](/csharp/validation-rule-collection)`?` | Defines the Validation.Rules attached property. |
| `ValueProperty` | `AvaloniaProperty?` | Defines the Validation.ValueProperty attached property: which property holds the value, when the default guess is wrong. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `AddRules<T>(T, ValidationRule[])` <span class="millwork-access">static</span> | `T` | Adds rules to a field from code. |
| `DisplayName(Control)` <span class="millwork-access">static</span> | `string` | The name a field goes by in messages: its `NameProperty`, its label, or its `Name`. |
| `FindField(Control, string)` <span class="millwork-access">static</span> | `Control?` | Finds another field by name: in the same `Form`, matching its `Name`, `NameProperty` or label without regard to case, or else any control of that `Name` in the same XAML name scope. |
| `GetDependsOn(Control)` <span class="millwork-access">static</span> | `string?` | Gets the other fields this field's rules read. |
| `GetError(Control)` <span class="millwork-access">static</span> | `string?` | The field's current message, or null when it is valid or has not been checked. |
| `GetIsDirty(Control)` <span class="millwork-access">static</span> | `bool` | Whether the field's value has changed. |
| `GetIsTouched(Control)` <span class="millwork-access">static</span> | `bool` | Whether the field has had focus and lost it. |
| `GetIsValid(Control)` <span class="millwork-access">static</span> | `bool` | Whether the field passes its synchronous rules right now, without having shown anything. False for a required field that is still empty, while `GetError()` is still null: use it to enable a Submit button. |
| `GetIsValidating(Control)` <span class="millwork-access">static</span> | `bool` | Whether an asynchronous rule on the field is still waiting. |
| `GetMode(Control)` <span class="millwork-access">static</span> | [`ValidationMode`](/csharp/validation-mode) | Gets when the field checks itself. |
| `GetName(Control)` <span class="millwork-access">static</span> | `string?` | Gets the field's name in messages. |
| `GetRule(Control)` <span class="millwork-access">static</span> | `string?` | Gets rules in short form. |
| `GetRules(Control)` <span class="millwork-access">static</span> | [`ValidationRuleCollection`](/csharp/validation-rule-collection) | The field's rules, created on first use. |
| `GetValueProperty(Control)` <span class="millwork-access">static</span> | `AvaloniaProperty?` | Gets the property validated. |
| `ReadValue(Control)` <span class="millwork-access">static</span> | `object?` | The value a field is judged on. |
| `Reset(Control)` <span class="millwork-access">static</span> | `void` | Clears a field's message and forgets that it was touched or changed. Its current value becomes the one it is compared with from now on. |
| `ResolveValueProperty(Control)` <span class="millwork-access">static</span> | `AvaloniaProperty?` | Which property holds a control's value: the override if set, otherwise the one its type is for. |
| `SetDependsOn(Control, string?)` <span class="millwork-access">static</span> | `void` | Names the other fields that a rule written as a function reads, separated by commas, so this field is checked again when one of them changes. The built-in rules that name another field need no help. |
| `SetMode(Control, ValidationMode)` <span class="millwork-access">static</span> | `void` | Sets when the field, or every field inside this control, checks itself. |
| `SetName(Control, string?)` <span class="millwork-access">static</span> | `void` | Sets the field's name in messages. Without it, the control's `Label` is used. |
| `SetRule(Control, string?)` <span class="millwork-access">static</span> | `void` | Sets rules in short form: `required\|email\|min:8`. |
| `SetRules(Control, ValidationRuleCollection?)` <span class="millwork-access">static</span> | `void` | Replaces the field's rules. |
| `SetValueProperty(Control, AvaloniaProperty?)` <span class="millwork-access">static</span> | `void` | Sets the property validated, for a control the default guess does not know. |
| `Validate(Control)` <span class="millwork-access">static</span> | `bool` | Checks a field's rules now, whatever its mode, and shows the result. Asynchronous rules are started but not awaited. |
| `ValidateAsync(Control)` <span class="millwork-access">static</span> | `Task<bool>` | Checks a field's rules now, waiting for any asynchronous ones, and shows the result. |

::: details Declarations
```csharp
public static T AddRules<T>(T control, params ValidationRule[] rules);
public static string DisplayName(Control control);
public static Control? FindField(Control from, string name);
public static string? GetDependsOn(Control control);
public static string? GetError(Control control);
public static bool GetIsDirty(Control control);
public static bool GetIsTouched(Control control);
public static bool GetIsValid(Control control);
public static bool GetIsValidating(Control control);
public static ValidationMode GetMode(Control control);
public static string? GetName(Control control);
public static string? GetRule(Control control);
public static ValidationRuleCollection GetRules(Control control);
public static AvaloniaProperty? GetValueProperty(Control control);
public static object? ReadValue(Control control);
public static void Reset(Control control);
public static AvaloniaProperty? ResolveValueProperty(Control control);
public static void SetDependsOn(Control control, string? value);
public static void SetMode(Control control, ValidationMode value);
public static void SetName(Control control, string? value);
public static void SetRule(Control control, string? value);
public static void SetRules(Control control, ValidationRuleCollection? value);
public static void SetValueProperty(Control control, AvaloniaProperty? value);
public static bool Validate(Control control);
public static Task<bool> ValidateAsync(Control control);
```
:::

## See also

- [Millwork.Validation namespace](/csharp/namespaces/validation)
