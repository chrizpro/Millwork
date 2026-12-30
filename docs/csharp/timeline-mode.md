# TimelineMode Enum

What a `Timeline` shows.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum TimelineMode
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [TimelineMode](/csharp/timeline-mode)

## Examples

```csharp
using Millwork.Controls;

var control = new Timeline { Mode = TimelineMode.Events };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Events` | 0 | Things that happened, in order: a history with times, dots and details. The default. |
| `Stepper` | 1 | Steps toward a goal: numbered markers, a current step, and the steps before it marked done. |

## Used by

- [`Timeline.Mode`](/csharp/timeline)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
