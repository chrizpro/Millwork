# KitConverters Class

Small converters used by the control themes.

**Namespace:** `AvaloniaControls.Kit.Converters`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public static class KitConverters
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [KitConverters](/csharp/kit-converters)

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CornerRadiusToRadius` | `IValueConverter` | The corner of a rectangle that draws the control's border. A rectangle has one radius, so the top left decides. |
| `PaddingToOutset` | `IValueConverter` | A margin that lets a child reach back over its parent's left, top and bottom padding. |
| `PaddingToScrollInset` | `IValueConverter` | The part of the right padding that a scroll bar can run in. See `ScrollGutter`. |
| `RectToLeftMargin` | `IValueConverter` | Turns a child's bounds into a left margin, so an element outside that child can be lined up with it. |
| `RectToTopMargin` | `IValueConverter` | The same, for a vertical track. |
| `ThicknessToStroke` | `IValueConverter` | The stroke width of a shape that draws the control's border. A shape has one width, so the left side decides. |

## See also

- [AvaloniaControls.Kit.Converters namespace](/csharp/namespaces/converters)
