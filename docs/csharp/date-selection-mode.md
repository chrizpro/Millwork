# DateSelectionMode Enum

How many days a `Calendar` lets a person choose, and how.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum DateSelectionMode
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DateSelectionMode](/csharp/date-selection-mode)

## Examples

```csharp
using Millwork.Controls;

var control = new Calendar { SelectionMode = DateSelectionMode.Single };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Single` | 0 | One day at a time, in `SelectedDate`. The default. |
| `Multiple` | 1 | Any number of separate days, in `SelectedDates`. Pressing a chosen day clears it. |
| `Range` | 2 | A run of days: press the first day, then the last. The range is in `RangeStart` and `RangeEnd`. |
| `None` | 3 | Days cannot be chosen. The calendar only shows dates and markers. |

## Used by

- [`Calendar.SelectionMode`](/csharp/calendar)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
