# Skeleton

## Overview

A gray shape that holds the place of content while it loads. It keeps the page from jumping when the content arrives. For
work whose progress you know, use [Progress](/components/progress). A [Card](/components/card) draws its own skeleton while
`IsLoading` is on.

## Examples

### Basic use

```xml
<StackPanel Orientation="Horizontal" Spacing="12">
  <mw:Skeleton Width="44" Height="44" CornerRadius="22" />
  <StackPanel Spacing="8">
    <mw:Skeleton Width="200" Height="14" />
    <mw:Skeleton Width="130" Height="12" />
  </StackPanel>
</StackPanel>
```

<Example example="skeleton" poster="/snapshots/fig-skeleton-light.png" posterDark="/snapshots/fig-skeleton-dark.png" :height="360" caption="Text lines and a person-shaped loading placeholder." />

Give each block the size of what it stands for, and replace the whole group when the data arrives.

### Shape and animation

<Example example="skeleton-options" poster="/snapshots/fig-skeleton-options-light.png" posterDark="/snapshots/fig-skeleton-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<mw:Skeleton Width="64" Height="64" Variant="Circular" IsAnimated="False" />
```

`Variant` is `Rounded`, `Rectangular` or `Circular`. A circle needs an equal width and height. `IsAnimated` turns the
shimmer off.

## Usage notes

- Turn the animation off for people who prefer reduced motion. [`MillworkPreferences.ReduceMotion`](/guide/advanced-controls#language-and-motion)
  does that for a whole window.
- A skeleton cannot be focused and is not read aloud. Say that the page is loading in text if it takes more than a moment.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Skeleton`](/csharp/skeleton) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Animation` | [`SkeletonAnimation`](/csharp/skeleton-animation) | `Wave` | Wave, pulse, or static presentation. Reduced motion disables both animated modes. |
| `CornerRadius` | `CornerRadius` | `—` | How round the corners are. Half the size makes a circle. <span class="millwork-from millwork-from--avalonia">(Inherited from [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl))</span> |
| `IsAnimated` | `bool` | `true` | Runs the shimmer sweep when enabled. |
| `Variant` | [`SkeletonVariant`](/csharp/skeleton-variant) | `Rounded` | Placeholder shape: Rounded, Rectangular, or Circular. |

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

Style the control through its type, `mw|Skeleton`. A name with a colon is a state: add it to the type, as in `mw|Skeleton:animated`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

Use the properties above for presentation options and [theme tokens](/guide/theming) for application-wide appearance.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:animated` | The wave animation is on and motion is not reduced. |
| `:circular`, `:rectangular` | `Variant` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushSkeletonBase` | Background. |
| `MillworkColorSkeletonHighlight` | Color of the gradient stop. |
| `MillworkRadiusSm` | Corners. |
