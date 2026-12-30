# Divider

## Overview

A line between groups of content, across or down, with an optional label. If two groups only need to look separate, more
space between them is often enough.

## Examples

### Basic use

```xml
<mw:Divider />
<mw:Divider Label="OR" />
<mw:Divider Orientation="Vertical" Height="20" />
```

<Figure src="/snapshots/fig-divider-light.png" dark="/snapshots/fig-divider-dark.png" alt="Dividers between groups, with a label, vertical between actions, and as a date in a thread" />

A vertical divider needs a height, or a parent that gives it one.

### Label and thickness

<Example example="divider-options" poster="/snapshots/fig-divider-options-light.png" posterDark="/snapshots/fig-divider-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<mw:Divider Label="OR" LineThickness="2" LabelAlignment="Left" />
```

`Label` puts a short text in the line, such as *or* between two ways to sign in, or a date between messages.
`LabelAlignment` puts it on the left, in the center or on the right. A vertical divider has no label.

`Background` is the color of the line.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Divider`](/csharp/divider) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Label` | `string?` | `null` | Text in a break in the middle of a horizontal divider. |
| `LabelAlignment` | `HorizontalAlignment` | `Center` | Positions the label at the left, center, or right of the line. |
| `LineThickness` | `double` | `1` | Thickness of the separator in device-independent pixels. |
| `Orientation` | `Orientation` | `Horizontal` | Horizontal stretches across its container; Vertical down it. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Divider`. A name with a colon is a state: add it to the type, as in `mw|Divider:has-label`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:has-label` | `Label` is set. |
| `:horizontal`, `:vertical` | `Orientation` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForegroundMuted` | Text of the label in `:has-label`. |
| `MillworkBrushOutline` | Background. |
| `MillworkFontSizeSm` | Text size of the label in `:has-label`. |
