# MillworkSymbols Class

The font behind the arrows and marks in Millwork's own templates: ‹ › « » ⌃ ⌄ ↑ ↓ ↔ ↕ ✓ ● … and play and pause.

**Namespace:** `Millwork.Primitives`  
**Assembly:** `Millwork.dll`

```csharp
public static class MillworkSymbols
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [MillworkSymbols](/csharp/millwork-symbols)

## Remarks

Few text fonts have these symbols, and a browser has no other font to take them from. Set this font on text that uses one.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ForMask` | `IValueConverter` | Gives this font to a mask dot and leaves any other text in the font around it. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Font` <span class="millwork-access">static</span> | `FontFamily` | The symbol font. |

## See also

- [Millwork.Primitives namespace](/csharp/namespaces/primitives)
