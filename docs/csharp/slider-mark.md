# SliderMark Record

A named stop on a `Slider`.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public sealed record SliderMark
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [SliderMark](/csharp/slider-mark)

## Constructors

| Name | Description |
| --- | --- |
| `SliderMark()` | Creates a mark at zero, for XAML, where the properties are set next. |
| `SliderMark(double, string?)` | A named stop on a `Slider`. |

::: details Declarations
```csharp
public SliderMark();
public SliderMark(double Value, string? Label = null);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Label` | `string?` | Text under the mark. |
| `Value` | `double` | Where the mark is. |

## Used by

- [`Slider.Marks`](/csharp/slider)

## See also

- [Slider component](/components/slider)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
