# Theming

For practical examples of applying these tokens, sharing styles, and customizing individual
controls, start with the [Styling guide](/guide/styling).

No control template in this library contains a literal color. Every value a control draws resolves
through a named token, which means restyling the whole set is a matter of redefining a handful of
resources rather than forking a template.

::: tip Every swatch below is live
The values are read from the resolved CSS custom properties, which the test suite generates from
the library's own resource dictionaries. Toggle the site theme and watch them change.
:::

## Surfaces and outlines

<Tokens :tokens="[
  { name: 'millwork-brush-surface', desc: 'Page background' },
  { name: 'millwork-brush-surface-raised', desc: 'Cards, popups, anything lifted off the page' },
  { name: 'millwork-brush-surface-sunken', desc: 'Wells and inset areas' },
  { name: 'millwork-brush-surface-variant', desc: 'Tinted fills and filled fields' },
  { name: 'millwork-brush-outline', desc: 'Hairline borders' },
  { name: 'millwork-brush-outline-strong', desc: 'Borders that need to carry weight' },
  { name: 'millwork-brush-popup-background', desc: 'Dropdown popup surface' },
  { name: 'millwork-brush-popup-border', desc: 'Dropdown popup border' },
]" />

## Foreground

<Tokens :tokens="[
  { name: 'millwork-brush-foreground', desc: 'Body and heading text' },
  { name: 'millwork-brush-foreground-muted', desc: 'Secondary text' },
  { name: 'millwork-brush-foreground-subtle', desc: 'Placeholders and captions' },
  { name: 'millwork-brush-foreground-on-accent', desc: 'Text on a filled accent surface' },
]" />

## Accent and status

<Tokens :tokens="[
  { name: 'millwork-brush-primary', desc: 'Filled buttons, active borders' },
  { name: 'millwork-brush-primary-hover', desc: 'Hover step' },
  { name: 'millwork-brush-primary-pressed', desc: 'Pressed step' },
  { name: 'millwork-brush-primary-subtle', desc: 'Tonal fills, selected rows' },
  { name: 'millwork-brush-primary-text', desc: 'Accent-colored text and outlines' },
  { name: 'millwork-brush-danger', desc: 'Destructive fills' },
  { name: 'millwork-brush-danger-subtle', desc: 'Destructive tints' },
  { name: 'millwork-brush-danger-text', desc: 'Error messages' },
  { name: 'millwork-brush-success', desc: 'Confirmation' },
  { name: 'millwork-brush-warning', desc: 'Caution' },
  { name: 'millwork-brush-info', desc: 'Neutral status, and the fifth series of a chart' },
]" />

## States

<Tokens :tokens="[
  { name: 'millwork-brush-hover', desc: 'Neutral hover overlay' },
  { name: 'millwork-brush-pressed', desc: 'Neutral pressed overlay' },
  { name: 'millwork-brush-focus-ring', desc: 'Keyboard focus' },
  { name: 'millwork-brush-selection-ring', desc: 'Selected card' },
  { name: 'millwork-brush-disabled-background', desc: 'Disabled fill' },
  { name: 'millwork-brush-disabled-foreground', desc: 'Disabled text' },
  { name: 'millwork-brush-scrim', desc: 'Busy overlay' },
  { name: 'millwork-brush-skeleton-base', desc: 'Loading placeholder' },
]" />

## Metrics

Spacing, radii, type sizes, control heights, elevation and motion follow the same rule and use the
same override mechanism.

| Family | Keys |
| --- | --- |
| Spacing | `MillworkSpacing1`–`MillworkSpacing8` (2px to 32px) |
| Padding | `MillworkPaddingCompact`, `MillworkPaddingDefault`, `MillworkPaddingComfortable`, `MillworkCardPadding` |
| Radii | `MillworkRadiusNone`, `Sm`, `Md`, `Lg`, `Xl`, `Pill` |
| Type | `MillworkFontSizeXs`–`MillworkFontSize2Xl` |
| Heights | `MillworkControlHeightSm` (30), `Md` (38), `Lg` (46) |
| Elevation | `MillworkShadow0`–`MillworkShadow4` |
| Motion | `MillworkDurationInstant`, `Fast`, `Normal`, `Slow`, `Shimmer` |

`MillworkControlHeightLg` is the only size that clears the 44px touch-target floor, which is why
`Size="Large"` is the recommendation for primary actions on mobile.

## Overriding a token

Declare a resource with the same key in your application resources. Because the control themes
resolve tokens dynamically, the change applies everywhere at once.

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.ThemeDictionaries>
            <ResourceDictionary x:Key="Light">
                <SolidColorBrush x:Key="MillworkBrushPrimary" Color="#FF0E7C66" />
                <SolidColorBrush x:Key="MillworkBrushPrimaryHover" Color="#FF0B6754" />
                <SolidColorBrush x:Key="MillworkBrushPrimaryText" Color="#FF0B6754" />
            </ResourceDictionary>
            <ResourceDictionary x:Key="Dark">
                <SolidColorBrush x:Key="MillworkBrushPrimary" Color="#FF2AA189" />
                <SolidColorBrush x:Key="MillworkBrushPrimaryHover" Color="#FF3FB89F" />
                <SolidColorBrush x:Key="MillworkBrushPrimaryText" Color="#FF3FB89F" />
            </ResourceDictionary>
        </ResourceDictionary.ThemeDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

::: warning Two tokens, not one
`MillworkBrushPrimary` is a *fill* and `MillworkBrushPrimaryText` is a *text and outline* color. They differ
because a hue readable as text on a page background is usually too light to carry white label text,
and the reverse. Override both, and check the contrast of each in its own role.
:::

## Where the site's palette comes from

The colors on this page are not transcribed from the AXAML. A test resolves every token through
the live theme — the same lookup a running control uses — and writes them out as CSS custom
properties. The site's palette is a projection of the library's, so the two cannot drift.
