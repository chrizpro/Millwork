# Avatar

## Overview

A person, a team or another entity, shown as a picture or as initials. Use it beside a name in a list, a comment or an app
bar. For several people in one place use an [Avatar Group](/components/composition-helpers).

## Examples

### Basic use

```xml
<mw:Avatar Initials="CW" Status="Success" />
```

<Example example="avatar"
  poster="/snapshots/fig-avatar-light.png"
  posterDark="/snapshots/fig-avatar-dark.png"
  :height="500"
  caption="Change initials, shape, status and size in the live control." />

An avatar shows the first of these that it has: the picture in `Source`, the content in `FallbackContent`, the `Initials`.
Give every avatar initials, so that there is something to show when there is no picture.

### A color for each person

<Figure src="/snapshots/fig-avatar-colors-light.png" dark="/snapshots/fig-avatar-colors-dark.png" alt="Avatars with a different color for each person, and avatars at diameters from 24 to 112 pixels" />

```xml
<mw:Avatar Initials="GH" AutoColor="True" ColorSeed="Grace Hopper" />
<mw:Avatar Initials="AL" Diameter="80" />
```

`AutoColor` picks a color from the person, so a list without pictures is not a row of identical circles. The same person
gets the same color every time and on every device. The color comes from `ColorSeed`, such as a full name or an id, or from
the initials when that is not set.

### An exact size

`Diameter` sets the width and height in pixels and fits the text to it. Use it when `Small`, `Medium` and `Large` do not
fit your layout.

### A picture and its fallback

<Example example="avatar-options" poster="/snapshots/fig-avatar-options-light.png" posterDark="/snapshots/fig-avatar-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<mw:Avatar Initials="AM" ImageStretch="Uniform" FallbackContent="●" />
```

`Source` takes an `IImage` that your app has loaded. If loading fails, leave `Source` empty and the fallback appears.
`ImageStretch` says how the picture fills the shape, and `FallbackContentTemplate` draws the fallback from your own data.

## Usage notes

- `Status` adds a dot in the corner. The dot is a color only, so say the status in text as well when it matters.
- Write the person's name next to the avatar, or set `AutomationProperties.Name`. A screen reader cannot tell who "CW" is.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Avatar`](/csharp/avatar) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AutoColor` | `bool` | `false` | Picks the colors from the person. |
| `ColorSeed` | `string?` | `null` | What `AutoColor` chooses from. Unset, it uses `Initials`. |
| `Content` | `object?` | `null` | Drawn in place of the image and the initials. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Diameter` | `double` | `NaN` | Exact size in pixels. Not a number uses `Size`. |
| `FallbackContent` | `object?` | `null` | Content used instead of initials when there is no image. |
| `FallbackContentTemplate` | `IDataTemplate?` | `null` | Template for fallback content. |
| `ImageStretch` | `Stretch` | `UniformToFill` | Scaling applied to the avatar image. |
| `Initials` | `string?` | `null` | Short textual fallback, normally one or two initials. |
| `Shape` | [`AvatarShape`](/csharp/avatar-shape) | `Circle` | Circle or rounded Square. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small (30px), Medium (38px) or Large (46px). |
| `Source` | `IImage?` | `null` | Image shown when present. |
| `Status` | [`AvatarStatus`](/csharp/avatar-status) | `None` | None, Success, Warning or Danger presence indicator. |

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

Style the control through its type, `mw|Avatar`. A name with a colon is a state: add it to the type, as in `mw|Avatar:circle`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

The fallback surface uses `MillworkBrushPrimarySubtle`; status dots use `MillworkBrushSuccess`, `MillworkBrushWarning` and `MillworkBrushDanger` and remain legible against `MillworkBrushSurface`.

| Token or style target | Purpose |
| --- | --- |
| `:tone-1` to `:tone-4` | Pseudo-classes set by `AutoColor`. The default tone uses the primary tint. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:circle`, `:square` | `Shape` has this value. |
| `:has-content` | `Content` is set. |
| `:has-fallback` | `FallbackContent` is set. |
| `:has-source` | `Source` is set. |
| `:has-status` | `Status` is anything but `None`. |
| `:large`, `:medium`, `:small` | `Size` has this value. |
| `:status-danger`, `:status-success`, `:status-warning` | `Status` has this value. |
| `:tone-1`, `:tone-2`, `:tone-3`, `:tone-4` | `AutoColor` picked this one of its colors. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Background of the status in `:status-danger`. |
| `MillworkBrushDangerSubtle` | Background in `:tone-3`. |
| `MillworkBrushDangerText` | Text in `:tone-3`. |
| `MillworkBrushForeground` | Text in `:tone-2`. |
| `MillworkBrushForegroundMuted` | Text in `:tone-4`. |
| `MillworkBrushPrimarySubtle` | Background. |
| `MillworkBrushPrimaryText` | Text. |
| `MillworkBrushSuccess` | Background of the status in `:status-success`. |
| `MillworkBrushSuccessSubtle` | Background in `:tone-1`. |
| `MillworkBrushSuccessText` | Text in `:tone-1`. |
| `MillworkBrushSurface` | Border of the status. |
| `MillworkBrushSurfaceVariant` | Background in `:tone-4`. |
| `MillworkBrushWarning` | Background of the status in `:status-warning`. |
| `MillworkBrushWarningSubtle` | Background in `:tone-2`. |
| `MillworkFontSizeLg` | Text size in `:large`. |
| `MillworkFontSizeMd` | Text size. |
| `MillworkFontSizeSm` | Text size in `:small`. |
| `MillworkRadiusMd` | Corners in `:square`. |
| `MillworkRadiusPill` | Corners; corners of the status. |
