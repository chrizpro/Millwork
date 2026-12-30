# TimelineVariant Enum

Color of a `TimelineItem`'s marker.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum TimelineVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [TimelineVariant](/csharp/timeline-variant)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new TimelineItem { Variant = TimelineVariant.Primary };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Primary` | 0 | The primary color. The default. |
| `Neutral` | 1 | A quiet outline, for routine entries. |
| `Success` | 2 | Something finished or passed. |
| `Warning` | 3 | Something that needs attention. |
| `Danger` | 4 | Something that failed. |

## Used by

- [`TimelineItem.Variant`](/csharp/timeline-item)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
