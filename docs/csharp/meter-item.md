# MeterItem Class

One labeled share of a `MeterGroup`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class MeterItem : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [MeterItem](/csharp/meter-item)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `MeterItem()` | Creates an empty item. |
| `MeterItem(string, double, IBrush?)` | Creates an item with a label and a value. |

::: details Declarations
```csharp
public MeterItem();
public MeterItem(string label, double value, IBrush? brush = null);
```
:::

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `BrushProperty` | `StyledProperty<IBrush?>` | Identifies the `Brush` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `ValueProperty` | `StyledProperty<double>` | Identifies the `Value` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Brush` | `IBrush?` | The color of the segment and its legend dot. Unset, the group picks the next color from its palette. |
| `Label` | `string?` | What the share is, such as "Documents". Shown in the legend. |
| `Value` | `double` | How much of the whole this is, in the same unit as the group's `Maximum`. Negative values count as zero. |

## Used by

- [`MeterGroup.Items`](/csharp/meter-group)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
