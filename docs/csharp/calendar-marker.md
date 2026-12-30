# CalendarMarker Class

A small mark under a day of a `Calendar`: an appointment, a deadline, a day with something on it.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class CalendarMarker : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [CalendarMarker](/csharp/calendar-marker)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `CalendarMarker()` | Creates an empty marker. |
| `CalendarMarker(DateTimeOffset, IBrush?, string?)` | Creates a marker for a day. |

::: details Declarations
```csharp
public CalendarMarker();
public CalendarMarker(DateTimeOffset date, IBrush? brush = null, string? label = null);
```
:::

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `BrushProperty` | `StyledProperty<IBrush?>` | Identifies the `Brush` property. |
| `DateProperty` | `StyledProperty<DateTimeOffset>` | Identifies the `Date` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Brush` | `IBrush?` | The color of the dot. Unset, it uses the primary color. |
| `Date` | `DateTimeOffset` | The day the marker belongs to. Only the date counts, not the time. |
| `Label` | `string?` | What is on that day, such as "Dentist". Read by screen readers. |

## Used by

- [`Calendar.Markers`](/csharp/calendar)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
