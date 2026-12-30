# BadgeVariant Enum

Color treatment of a `Badge`.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum BadgeVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [BadgeVariant](/csharp/badge-variant)

## Examples

```csharp
using Millwork.Controls;

var control = new Badge { Variant = BadgeVariant.Danger };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Danger` | 0 | Solid danger fill: unread counts and errors. The default. |
| `Primary` | 1 | Solid primary fill: new or highlighted items. |
| `Neutral` | 2 | Subtle neutral fill: counts that inform rather than demand attention. |
| `Success` | 3 | Solid success fill: online, complete, passing. |
| `Warning` | 4 | Solid warning fill: pending or degraded. |

## Used by

- [`Badge.Variant`](/csharp/badge)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
