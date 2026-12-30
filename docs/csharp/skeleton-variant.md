# SkeletonVariant Enum

Shape of a skeleton placeholder.

**Namespace:** `AvaloniaControls.Kit.Primitives`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum SkeletonVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [SkeletonVariant](/csharp/skeleton-variant)

## Examples

```csharp
using AvaloniaControls.Kit.Primitives;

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

- [AvaloniaControls.Kit.Primitives namespace](/csharp/namespaces/primitives)
