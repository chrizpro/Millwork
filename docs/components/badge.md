# Badge

## Overview

A small count, word or dot that marks something as new, unread or in a certain state. To place one on the corner of another
control, use [`BadgeDecorator`](/components/composition-helpers). For something people can press or remove, use a
[Chip](/components/chip).

## Examples

### Basic use

```xml
<mw:Badge Count="{Binding UnreadCount}" />
<mw:Badge Content="New" Variant="Primary" />
<mw:Badge IsDot="True" Variant="Success" />
```

<Figure src="/snapshots/fig-badge-light.png" dark="/snapshots/fig-badge-dark.png" alt="Badges showing counts, color variants, dots, and badges beside labels" />

- `Count` shows a number. It takes precedence over `Content`.
- `Content` shows a short word, such as *New* or *Beta*.
- `IsDot` shows a dot without text.

### Counts

```xml
<mw:Badge Count="{Binding Notifications}" MaxCount="9" />
```

A count above `MaxCount` is shown as *9+* or *99+*. At zero the badge hides itself. Set `ShowZero` when zero means something.

### Color and emphasis

<Figure src="/snapshots/fig-badge-appearance-light.png" dark="/snapshots/fig-badge-appearance-dark.png" alt="Badges and chips in the solid, subtle and outline appearances across the semantic colors" />

```xml
<mw:Badge Variant="Success" Appearance="Subtle" Content="Paid" />
<mw:Badge Variant="Danger" Appearance="Outline" Content="Overdue" />
```

`Variant` chooses the color. `Danger` is the default, because most badges are unread counts. `Primary` suits something new,
`Neutral` a number that needs no action, and `Success` and `Warning` a status.

`Appearance` chooses how strong it is: `Solid`, a `Subtle` tint, or an `Outline`. A dot is always solid.

### Hide it, or write the number yourself

<Example example="badge-options" poster="/snapshots/fig-badge-options-light.png" posterDark="/snapshots/fig-badge-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<mw:Badge Count="{Binding UnreadCount}" IsInvisible="{Binding HideBadge}" />
```

`IsInvisible` hides the badge and keeps its count. `CountFormatter`, set in code, turns the number into text of your own;
return null for the usual text.

## Usage notes

- A badge is not announced when it changes. If the new count is important, say it somewhere else too.
- Do not rely on the color alone. *Overdue* in red is clear; a red dot by itself is not.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Badge`](/csharp/badge) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Appearance` | [`Appearance`](/csharp/appearance) | `Solid` | Solid fill, subtle tint or outline. |
| `Content` | `object?` | `null` | Short text, shown when `Count` is not set. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Count` | `int?` | `null` | A number to show, capped at MaxCount and hidden at zero. |
| `CountFormatter` | `Func<int, string>?` | `null` | Optional formatter for counts, including values above MaxCount. |
| `IsDot` | `bool` | `false` | A small dot with no text. |
| `IsInvisible` | `bool` | `false` | Hides the badge without changing its count. |
| `MaxCount` | `int` | `99` | The largest count shown exactly; above it the badge reads 99+. |
| `ShowZero` | `bool` | `false` | Shows a count of zero rather than hiding. |
| `Variant` | [`BadgeVariant`](/csharp/badge-variant) | `Danger` | Danger, Primary, Neutral, Success or Warning. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `FormatCount(int count, int maxCount)` | `string` | The text a Count is shown as: the number, or the cap followed by a plus. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Badge`. A name with a colon is a state: add it to the type, as in `mw|Badge:danger`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:subtle`, `:outline` | Pseudo-classes set from `Appearance`. |
| `MillworkBrushForegroundOnStatus` | Text and icons on solid success and danger fills. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:danger`, `:neutral`, `:primary`, `:success`, `:warning` | `Variant` has this value. |
| `:dot` | `IsDot` is true. |
| `:hidden` | `IsInvisible` is true, or the count is zero and `ShowZero` is false. |
| `:outline`, `:subtle` | `Appearance` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Background; border in `:outline`. |
| `MillworkBrushDangerSubtle` | Background in `:subtle`. |
| `MillworkBrushDangerText` | Text in `:subtle`, `:outline`. |
| `MillworkBrushForeground` | Text in `:warning`, `:neutral`, `:subtle:warning` and 1 more states. |
| `MillworkBrushForegroundMuted` | Text in `:subtle:neutral`, `:outline:neutral`. |
| `MillworkBrushForegroundOnAccent` | Text in `:primary`. |
| `MillworkBrushForegroundOnStatus` | Text. |
| `MillworkBrushOutlineStrong` | Border in `:outline:neutral`. |
| `MillworkBrushPrimary` | Background in `:primary`; border in `:outline:primary`. |
| `MillworkBrushPrimarySubtle` | Background in `:subtle:primary`. |
| `MillworkBrushPrimaryText` | Text in `:subtle:primary`, `:outline:primary`. |
| `MillworkBrushSuccess` | Background in `:success`; border in `:outline:success`. |
| `MillworkBrushSuccessSubtle` | Background in `:subtle:success`. |
| `MillworkBrushSuccessText` | Text in `:subtle:success`, `:outline:success`. |
| `MillworkBrushSurfaceVariant` | Background in `:neutral`, `:subtle:neutral`. |
| `MillworkBrushWarning` | Background in `:warning`; border in `:outline:warning`. |
| `MillworkBrushWarningSubtle` | Background in `:subtle:warning`. |
| `MillworkFontSizeXs` | Text size. |
