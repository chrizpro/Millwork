# CardActionsAlignment Enum

Horizontal arrangement of a `Card`'s action strip.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum CardActionsAlignment
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [CardActionsAlignment](/csharp/card-actions-alignment)

## Examples

```csharp
using Millwork.Controls;

var control = new Card { ActionsAlignment = CardActionsAlignment.Start };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Start` | 0 | Packed to the leading edge. |
| `Center` | 1 | Centered. |
| `End` | 2 | Packed to the trailing edge. The default, matching platform dialog convention. |
| `Stretch` | 3 | Stretched to fill the available width. |

## Used by

- [`Card.ActionsAlignment`](/csharp/card)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
