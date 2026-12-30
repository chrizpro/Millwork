# BubbleMapPoint Struct

One bubble of a `BubbleMap`: where it is and how much it stands for.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public readonly record struct BubbleMapPoint
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [BubbleMapPoint](/csharp/bubble-map-point)

## Constructors

| Name | Description |
| --- | --- |
| `BubbleMapPoint(double, double, double)` | One bubble of a `BubbleMap`: where it is and how much it stands for. |

::: details Declarations
```csharp
public BubbleMapPoint(double X, double Y, double Value);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Value` | `double` | How much the bubble stands for, which sets its size. |
| `X` | `double` | Where the bubble is along the horizontal axis. |
| `Y` | `double` | Where the bubble is along the vertical axis. |

## Used by

- [`BubbleMap.Points`](/csharp/bubble-map)

## See also

- [BubbleMap component](/components/bubble-map)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
