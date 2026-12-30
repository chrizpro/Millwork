# Appearance Enum

How strongly a control is colored, independent of which color it is.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum Appearance
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [Appearance](/csharp/appearance)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new CheckBox { Appearance = Appearance.Subtle };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Solid` | 0 | A solid primary fill. The default, and the strongest. |
| `Subtle` | 1 | A soft primary tint, with the mark in the primary text color. |
| `Outline` | 2 | A neutral surface with only the border and the mark in the primary color. |

## Used by

- [`Alert.Appearance`](/csharp/alert)
- [`Badge.Appearance`](/csharp/badge)
- [`CheckBox.Appearance`](/csharp/check-box)
- [`RadioButton.Appearance`](/csharp/radio-button)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
