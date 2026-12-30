# Badge Class

A compact count or status label used to annotate another element.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Badge : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Badge](/csharp/badge)

<!-- inherits Avalonia.Controls.ContentControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var unread = new Badge { Count = 120, MaxCount = 99 };
```

## Remarks

Set `Count` for a number. It is capped at `MaxCount` and hidden at zero. Set the content for anything else, or `IsDot` for a dot.

## Constructors

| Name | Description |
| --- | --- |
| `Badge()` | Creates a content badge. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AppearanceProperty` | `StyledProperty<Appearance>` | Identifies the `Appearance` property. |
| `CountFormatterProperty` | `StyledProperty<Func<int, string>?>` | Identifies the `CountFormatter` property. |
| `CountProperty` | `StyledProperty<int?>` | Identifies the `Count` property. |
| `IsDotProperty` | `StyledProperty<bool>` | Identifies the `IsDot` property. |
| `IsInvisibleProperty` | `StyledProperty<bool>` | Identifies the `IsInvisible` property. |
| `MaxCountProperty` | `StyledProperty<int>` | Identifies the `MaxCount` property. |
| `ShowZeroProperty` | `StyledProperty<bool>` | Identifies the `ShowZero` property. |
| `VariantProperty` | `StyledProperty<BadgeVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Appearance` | [`Appearance`](/csharp/appearance) | How the `Variant` color is used: `Solid`, the default, fills the badge; `Subtle` tints it with the color in the text; and `Outline` draws a border and the text. A dot is always solid. |
| `Count` | `int?` | Gets or sets a number to show. Above `MaxCount` it reads as `99+`; at zero the badge hides unless `ShowZero` is set. Takes precedence over `Content`. |
| `CountFormatter` | `Func<int, string>?` | Optional formatter for counts, including values above MaxCount. |
| `IsDot` | `bool` | Gets or sets whether this badge is rendered as a content-free status dot. |
| `IsInvisible` | `bool` | Hides the badge without changing its count. |
| `MaxCount` | `int` | Gets or sets the largest count shown exactly. Defaults to 99. |
| `ShowZero` | `bool` | Gets or sets whether a `Count` of zero is shown rather than hidden. |
| `Variant` | [`BadgeVariant`](/csharp/badge-variant) | Gets or sets the color treatment. Defaults to `Danger`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `FormatCount(int, int)` <span class="kit-access">static</span> | `string` | The text a `Count` is shown as: the number, or the cap followed by a plus. |

::: details Declarations
```csharp
public static string FormatCount(int count, int maxCount);
```
:::

## See also

- [Badge component](/components/badge)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
