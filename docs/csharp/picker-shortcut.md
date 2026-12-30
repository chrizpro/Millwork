# PickerShortcut&lt;T&gt; Record

A labeled, lazily computed picker shortcut. Null means clear.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record PickerShortcut<T>
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [PickerShortcut&lt;T&gt;](/csharp/picker-shortcut)

## Constructors

| Name | Description |
| --- | --- |
| `PickerShortcut(string, Func<T?>, bool)` | A labeled, lazily computed picker shortcut. Null means clear. |

::: details Declarations
```csharp
public PickerShortcut(string Label, Func<T?> GetValue, bool Accept = true);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Accept` | `bool` | Whether the value is accepted at once, or only put in the draft. |
| `GetValue` | `Func<T?>` | Works out the value when the button is pressed, so "Today" is always today. |
| `Label` | `string` | What the button says. |

## Used by

- [`DateTimeField.Shortcuts`](/csharp/date-time-field)
- [`TimeField.Shortcuts`](/csharp/time-field)

## See also

- [DateTimeField component](/components/date-time-field)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
