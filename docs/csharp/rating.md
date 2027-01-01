# Rating Class

An accessible, keyboard-operable rating selector rendered as a row of stars.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Rating : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Rating](/csharp/rating)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Examples

```csharp
using Avalonia.Controls;
using Millwork.Controls;

var rating = new Rating
{
    Maximum = 5,
    Value = 3,
    AllowClear = true,
};

rating.RatingCommitted += (_, _) => System.Diagnostics.Debug.WriteLine(rating.Value);
```

## Constructors

| Name | Description |
| --- | --- |
| `Rating()` | Creates a five-step rating control. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ActiveBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ActiveBrush` property. |
| `AllowClearProperty` | `StyledProperty<bool>` | Identifies the `AllowClear` property. |
| `AllowHalfProperty` | `StyledProperty<bool>` | Identifies the `AllowHalf` property. |
| `CanRateProperty` | `StyledProperty<Func<double, bool>?>` | Identifies the `CanRate` property. |
| `EmptySymbolGeometryProperty` | `StyledProperty<Geometry?>` | Identifies the `EmptySymbolGeometry` property. |
| `HighlightSelectedOnlyProperty` | `StyledProperty<bool>` | Identifies the `HighlightSelectedOnly` property. |
| `HoverValueProperty` | `DirectProperty<Rating, double?>` | Identifies the `HoverValue` property. |
| `InactiveBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `InactiveBrush` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `MaximumProperty` | `StyledProperty<int>` | Identifies the `Maximum` property. |
| `PrecisionProperty` | `StyledProperty<double>` | Identifies the `Precision` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `SymbolGeometryProperty` | `StyledProperty<Geometry?>` | Identifies the `SymbolGeometry` property. |
| `ToggleOnClickProperty` | `StyledProperty<bool>` | Identifies the `ToggleOnClick` property. |
| `ValueProperty` | `StyledProperty<double>` | Identifies the `Value` property. |
| `ValueTextFormatterProperty` | `StyledProperty<Func<double, string>?>` | Identifies the `ValueTextFormatter` property. |
| `ValueTextProperty` | `DirectProperty<Rating, string>` | Identifies the `ValueText` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActiveBrush` | `IBrush?` | Custom brush for selected symbols. |
| `AllowClear` | `bool` | Allows interaction to clear the rating to zero. The default is `true`. |
| `AllowHalf` | `bool` | Lets people choose half stars. |
| `CanRate` | `Func<double, bool>?` | Decides whether a rating can be given. |
| `EmptySymbolGeometry` | `Geometry?` | The shape of an empty star. When null, the same shape as a filled one. |
| `HighlightSelectedOnly` | `bool` | Fills only the chosen star, not the ones before it. |
| `HoverValue` | `double?` | The score under the pointer, or null. Read-only. |
| `InactiveBrush` | `IBrush?` | Custom brush for unselected symbols. |
| `IsReadOnly` | `bool` | Whether the control is display-only. |
| `Maximum` | `int` | Number of available rating steps. Defaults to five. |
| `Precision` | `double` | The smallest step people can choose, between zero and one. A value set by the app is not rounded to it. The default is `1`. |
| `Size` | [`ControlSize`](/csharp/control-size) | Visual size of the stars. Defaults to `Medium`. |
| `SymbolGeometry` | `Geometry?` | Custom vector geometry replacing the star. |
| `ToggleOnClick` | `bool` | Clicking the selected rating clears it when AllowClear is enabled. |
| `Value` | `double` | The selected value, constrained from zero through `Maximum`. |
| `ValueText` | `string` | The score as text, such as "4 of 5". Read-only. |
| `ValueTextFormatter` | `Func<double, string>?` | Writes the score as words, such as "Good", for the label and for screen readers. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ClearRating()` | `bool` | Clears the rating to zero. |
| `OnRatingCommitted()` <span class="millwork-access">protected</span> | `void` | Raises `RatingCommitted`. |
| `SetRating(double)` | `bool` | Requests a rating between zero and `Maximum`. |

::: details Declarations
```csharp
public bool ClearRating();
protected virtual void OnRatingCommitted();
public bool SetRating(double value);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `HoverChanged` | `EventArgs` | Raised when the pointer moves to another score. |
| `RatingCommitted` | `EventArgs` | Raised after a rating request commits. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnRatingCommitted()` | Raises `RatingCommitted`. |

## See also

- [Rating component](/components/rating)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
