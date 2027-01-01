# ResponsiveGrid Class

Puts its children in equal columns, as many as fit: four beside each other in a wide window, one on a phone.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class ResponsiveGrid : Panel
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [Panel](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Panel) → [ResponsiveGrid](/csharp/responsive-grid)

<!-- inherits Avalonia.Controls.Panel -->

## Remarks

It counts the room it has itself, not the width of the window, so it also works inside a dialog or beside a sidebar. The children of a row are equally tall.

## Constructors

| Name | Description |
| --- | --- |
| `ResponsiveGrid()` | Creates a `ResponsiveGrid`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ColumnSpacingProperty` | `StyledProperty<double>` | Identifies the `ColumnSpacing` property. |
| `MaxColumnsProperty` | `StyledProperty<int>` | Identifies the `MaxColumns` property. |
| `MinColumnWidthProperty` | `StyledProperty<double>` | Identifies the `MinColumnWidth` property. |
| `RowSpacingProperty` | `StyledProperty<double>` | Identifies the `RowSpacing` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ColumnSpacing` | `double` | The room between two columns. The default is `16`. |
| `MaxColumns` | `int` | The most columns there can be, however wide it gets. The default is `12`. |
| `MinColumnWidth` | `double` | The least width of a column. Another column is added when all of them can be at least this wide. The default is `240`. |
| `RowSpacing` | `double` | The room between two rows. The default is `16`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `GetColumnCount(double)` <span class="millwork-access">protected</span> | `int` | How many columns fit in a width. |

::: details Declarations
```csharp
protected virtual int GetColumnCount(double width);
```
:::

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `int GetColumnCount(double width)` | How many columns fit in a width. |

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
