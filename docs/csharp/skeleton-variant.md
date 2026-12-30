# SkeletonVariant Enum

Shape of a skeleton placeholder.

**Namespace:** `Millwork.Primitives`  
**Assembly:** `Millwork.dll`

```csharp
public enum SkeletonVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [SkeletonVariant](/csharp/skeleton-variant)

## Examples

```csharp
using Millwork.Primitives;

var control = new Skeleton { Variant = SkeletonVariant.Rounded };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Rounded` | 0 | A rectangle with theme-rounded corners. |
| `Rectangular` | 1 | A rectangle with square corners. |
| `Circular` | 2 | An ellipse; use equal width and height for a circle. |

## Used by

- [`Skeleton.Variant`](/csharp/skeleton)

## See also

- [Millwork.Primitives namespace](/csharp/namespaces/primitives)
