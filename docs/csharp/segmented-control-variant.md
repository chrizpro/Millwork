# SegmentedControlVariant Enum

How a `SegmentedControl` is drawn.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum SegmentedControlVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [SegmentedControlVariant](/csharp/segmented-control-variant)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new SegmentedControl { Variant = SegmentedControlVariant.Track };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Track` | 0 | One shared track, with the selected segment raised inside it. |
| `Outlined` | 1 | Separate outlined segments, the selected ones tinted. Suits toolbars and multi-select. |

## Used by

- [`SegmentedControl.Variant`](/csharp/segmented-control)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
