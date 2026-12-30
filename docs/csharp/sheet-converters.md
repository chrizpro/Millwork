# SheetConverters Class

Detent heights, derived from the space the sheet has to work with.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public static class SheetConverters
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [SheetConverters](/csharp/sheet-converters)

## Remarks

Fractions of the sheet's own bounds rather than fixed pixel heights: a half-height sheet on a 640pt tablet and on a 390pt phone are different numbers and the same idea.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Half` | `IValueConverter` | Half the available height. |
| `Large` | `IValueConverter` | Most of the available height. Not all of it — a sheet that reaches the top edge stops reading as a sheet and starts reading as a page that failed to navigate. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
