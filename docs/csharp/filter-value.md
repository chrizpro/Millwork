# FilterValue Record

A serializable typed operand. Use Parse to validate invariant text.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record FilterValue
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [FilterValue](/csharp/filter-value)

## Constructors

| Name | Description |
| --- | --- |
| `FilterValue(FilterValueKind, string?, double?, bool?)` | A serializable typed operand. Use Parse to validate invariant text. |

::: details Declarations
```csharp
public FilterValue(FilterValueKind Kind, string? Text = null, double? Number = null, bool? Boolean = null);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Boolean` | `bool?` | The value of a true or false. |
| `Kind` | [`FilterValueKind`](/csharp/filter-value-kind) | What type the value is. |
| `Number` | `double?` | The value of a number. |
| `Text` | `string?` | The value of a text, date, timestamp or time, written the same way in every culture. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Parse(FilterValueKind, string)` <span class="kit-access">static</span> | [`FilterValue`](/csharp/filter-value) | Reads a value from text, such as "2026-03-09" for a date. Throws `FormatException` when it does not fit the kind. |

::: details Declarations
```csharp
public static FilterValue Parse(FilterValueKind kind, string text);
```
:::

## Used by

- [`FilterChoice.Value`](/csharp/filter-choice)
- [`FilterRule.Value`](/csharp/filter-rule)
- [`FilterRule.UpperBound`](/csharp/filter-rule)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
