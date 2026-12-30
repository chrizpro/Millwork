# OtpCell Record

One box of a `OtpField`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record OtpCell
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [OtpCell](/csharp/otp-cell)

## Constructors

| Name | Description |
| --- | --- |
| `OtpCell(string, bool, bool)` | One box of a `OtpField`. |

::: details Declarations
```csharp
public OtpCell(string Text, bool IsActive, bool IsFilled);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `IsActive` | `bool` | Whether the next character typed lands here. |
| `IsFilled` | `bool` | Whether the box holds a character. |
| `Text` | `string` | What the box shows: the character, its mask, or nothing. |

## Used by

- [`OtpField.Cells`](/csharp/otp-field)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
