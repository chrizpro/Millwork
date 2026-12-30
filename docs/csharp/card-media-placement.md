# CardMediaPlacement Enum

Where a `Card`'s media sits relative to its body.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum CardMediaPlacement
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [CardMediaPlacement](/csharp/card-media-placement)

## Examples

```csharp
using Millwork.Controls;

var control = new Card { MediaPlacement = CardMediaPlacement.Top };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Top` | 0 | Above the header, bleeding to the card's edges. |
| `Left` | 1 | To the left of the body, for list-style cards. |
| `Right` | 2 | To the right of the body. |
| `Bottom` | 3 | Below the body, above the footer. |

## Used by

- [`Card.MediaPlacement`](/csharp/card)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
