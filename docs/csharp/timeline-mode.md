# TimelineMode Enum

What a `Timeline` shows.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum TimelineMode
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [TimelineMode](/csharp/timeline-mode)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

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

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
