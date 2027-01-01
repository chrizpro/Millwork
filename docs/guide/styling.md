# Styling

Millwork uses Avalonia properties, styles, and resources. Start with a control's appearance properties,
then share styles or override design tokens when you want the same treatment in several places.
Each component page ends with a **Styling** table identifying its tokens and supported state selectors.

## Choose the scope of your change

| What you want to change | Use | Where it goes |
| --- | --- | --- |
| One control's size, emphasis, or shape | Public properties | On the control |
| A group of controls with shared defaults | A class selector and setters | `UserControl.Styles`, `Window.Styles`, or `Application.Styles` |
| Colors or metrics throughout the application | Millwork design-token overrides | `Application.Resources` |
| Colors or metrics in one area | Scoped token overrides | That view or container's `Resources` |
| An explicitly selected reusable appearance | A `ControlTheme` based on Millwork's theme | `Resources`, selected with `Theme` |
| The control's visual structure | A replacement template | A control theme; see [Extending controls](/guide/extending-controls) |

The examples use this namespace on their enclosing application or view:

```xml
xmlns:mw="urn:millwork"
```

## Register the theme first

Keep your base Avalonia theme, add Millwork, then add your application styles:

```xml
<Application.Styles>
    <FluentTheme />
    <mw:MillworkTheme />
    <Style Selector="mw|Button.app-action">
        <Setter Property="FontWeight" Value="Bold" />
    </Style>
</Application.Styles>
```

Millwork themes its own controls. Your base theme still handles standard Avalonia controls. See
[Getting started](/guide/getting-started#register-the-theme) for the complete application setup.

## Style one control with properties

Use the appearance options already exposed by the component:

```xml
<mw:Button Content="Save changes"
           Variant="Filled" Size="Large" Shape="Pill" />

<mw:Button Content="Cancel"
           Variant="Outlined" Size="Large" />
```

`Variant`, `Size`, and `Shape` are Button options; other controls have their own properties. Check
the component's **Properties** table rather than assuming every control supports the same options.
Properties such as `Margin`, `HorizontalAlignment`, and `FontSize` use normal Avalonia rules where
the control supports them.

Setting a brush directly affects that property on that instance. A control may draw hover,
pressed, loading, or disabled states through separate template elements and tokens. For a complete
color change across states, override the relevant token family.

### The five box properties

Every Millwork control that has a box draws it from the standard Avalonia properties: `Background`,
`BorderBrush`, `BorderThickness`, `CornerRadius` and `Padding`. They apply to the control's main
surface:

| Control | Main surface |
| --- | --- |
| A field, such as `TextField`, `Dropdown` or `DateTimeField` | The input box, not the label or the message under it |
| An overlay, such as `Dialog`, `Sheet` or `NavigationDrawer` | The panel, not the scrim behind it |
| Anything else | The whole control |

```xml
<mw:Card Variant="Filled" Background="#FFF4E5" CornerRadius="20" Padding="28" />
```

A variant or a size only chooses defaults, so your own value wins over it and stays when `Variant`
changes. Focused, selected and error states still show on top of your colors. A `Button` with a `Background` of its own keeps
that color under the pointer and when it is pressed, and only gets a little lighter.

`Divider`, `TimeField` and `DateTimeField` ignore `Padding`: a line has nothing to pad, and the
pickers inside those two fields set their own spacing.

## Share styles with classes

Put styles in the view that owns the controls, and opt into them with `Classes`:

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:mw="urn:millwork">
    <UserControl.Styles>
        <Style Selector="mw|Button.settings-action">
            <Setter Property="Variant" Value="Outlined" />
            <Setter Property="Size" Value="Large" />
            <Setter Property="FontWeight" Value="Bold" />
        </Style>
        <Style Selector="mw|Button.settings-action:disabled">
            <Setter Property="Opacity" Value="0.65" />
        </Style>
    </UserControl.Styles>

    <StackPanel Orientation="Horizontal" Spacing="12">
        <mw:Button Classes="settings-action" Content="Reset" />
        <mw:Button Classes="settings-action" Content="Export" />
        <mw:Button Content="Save" Variant="Filled" Size="Large" />
    </StackPanel>
</UserControl>
```

The first two buttons share defaults. The third keeps its own appearance. Move the same styles to
`Application.Styles` to make the class available across the application.

| Selector | Matches |
| --- | --- |
| `mw\|Button` | Millwork buttons within the style's scope |
| `mw\|Button.settings-action` | Millwork buttons with that class |
| `mw\|Button.settings-action:disabled` | That class while disabled |
| `mw\|Button#SaveButton` | The Millwork button named `SaveButton` |

Use `mw:` in element names and `mw|` in selectors. `Classes` contains space-separated class names,
without the selector's dot. Pseudo-classes such as `:disabled`, `:pointerover`, or Millwork's `:loading`
describe state maintained by the control; set `IsEnabled` or `IsLoading` to change the state.
Consult the component's Styling table for the pseudo-classes it exposes.

## Style a Chip

The component table uses the same selector language. Its entries such as `Chip:checked` are not
properties; append the state to the selector. This local style gives a chip family its own surface
and keeps the selected state distinct:

```xml
<UserControl.Styles>
    <Style Selector="mw|Chip.urgent">
        <Setter Property="Background" Value="{DynamicResource MillworkBrushDangerSubtle}" />
        <Setter Property="BorderBrush" Value="{DynamicResource MillworkBrushDanger}" />
        <Setter Property="Foreground" Value="{DynamicResource MillworkBrushDangerText}" />
    </Style>
    <Style Selector="mw|Chip.urgent:checked">
        <Setter Property="Background" Value="{DynamicResource MillworkBrushDanger}" />
        <Setter Property="Foreground" Value="{DynamicResource MillworkBrushForegroundOnAccent}" />
    </Style>
</UserControl.Styles>

<mw:Chip Classes="urgent" Content="Overdue" />
```

`Classes="urgent"` opts into the style. `Background`, `BorderBrush`, and `Foreground` are normal
Avalonia properties inherited through `TemplatedControl`; `MillworkBrushDanger…` values are resources,
not property names. Use a `ControlTheme` only when the chip's visual structure must change—for
example, to replace its icon or remove-button layout.

A chip is a pill. For a rectangle, set `CornerRadius="0"` on it, or in a style for all of them:

```xml
<Style Selector="mw|Chip">
    <Setter Property="CornerRadius" Value="2" />
</Style>
```

## Change the focus ring

A control that is reached with the keyboard has a ring around it. Give `MillworkBrushFocusRing` another color to change it everywhere.

Controls of your own can use the same ring. Set it in their control theme:

```xml
<ControlTheme x:Key="Tile" TargetType="Button">
    <Setter Property="FocusAdorner" Value="{StaticResource MillworkFocusAdorner}" />
</ControlTheme>
```

When your template draws its own ring, set `FocusAdorner` to `{x:Null}`. Otherwise Avalonia draws a second one over it.

## Change colors with design tokens

Add overrides to `Application.Resources` for application-wide branding. Define brushes for both
Light and Dark so the same controls work in either theme:

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.ThemeDictionaries>
            <ResourceDictionary x:Key="Light">
                <SolidColorBrush x:Key="MillworkBrushPrimary" Color="#0B6754" />
                <SolidColorBrush x:Key="MillworkBrushPrimaryHover" Color="#095744" />
                <SolidColorBrush x:Key="MillworkBrushPrimaryPressed" Color="#074635" />
                <SolidColorBrush x:Key="MillworkBrushPrimaryText" Color="#0B6754" />
                <SolidColorBrush x:Key="MillworkBrushPrimarySubtle" Color="#E0F3EC" />
                <SolidColorBrush x:Key="MillworkBrushPrimarySubtleHover" Color="#CBEBDD" />
                <SolidColorBrush x:Key="MillworkBrushPrimarySubtlePressed" Color="#B4DFCD" />
            </ResourceDictionary>
            <ResourceDictionary x:Key="Dark">
                <SolidColorBrush x:Key="MillworkBrushPrimary" Color="#137F68" />
                <SolidColorBrush x:Key="MillworkBrushPrimaryHover" Color="#168970" />
                <SolidColorBrush x:Key="MillworkBrushPrimaryPressed" Color="#0B6754" />
                <SolidColorBrush x:Key="MillworkBrushPrimaryText" Color="#74DEC5" />
                <SolidColorBrush x:Key="MillworkBrushPrimarySubtle" Color="#173C33" />
                <SolidColorBrush x:Key="MillworkBrushPrimarySubtleHover" Color="#204B3F" />
                <SolidColorBrush x:Key="MillworkBrushPrimarySubtlePressed" Color="#285B4B" />
            </ResourceDictionary>
        </ResourceDictionary.ThemeDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

This changes the primary accent family; status colors and other tokens retain their Millwork defaults.
`MillworkBrushPrimary` fills surfaces, while `MillworkBrushPrimaryText` colors text and outlines. Check both
against their backgrounds, including the `MillworkBrushForegroundOnAccent` used on filled buttons.
Focus, disabled, and selection tokens have their own roles; see the [token catalog](/guide/theming).

Use `DynamicResource` when your own UI consumes theme-dependent tokens:

```xml
<Border Background="{DynamicResource MillworkBrushSurfaceRaised}"
        BorderBrush="{DynamicResource MillworkBrushOutline}"
        BorderThickness="1" Padding="16">
    <TextBlock Text="Account settings"
               Foreground="{DynamicResource MillworkBrushForeground}" />
</Border>
```

`DynamicResource` follows resource and theme changes. `StaticResource` is suitable for a named
control theme that stays the same; theme-dictionary colors should use `DynamicResource`.
Set `RequestedThemeVariant="Light"`, `"Dark"`, or `"Default"` on the application or window.
`Default` follows the system setting. You can also change it in code:

```csharp
using Avalonia;
using Avalonia.Styling;

Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
```

## Scope tokens to one area

Put the same token keys in a view or container's resources to change only that area. For example,
this panel gives its text-style buttons a local green accent:

```xml
<StackPanel Spacing="12">
    <StackPanel.Resources>
        <ResourceDictionary>
            <ResourceDictionary.ThemeDictionaries>
                <ResourceDictionary x:Key="Light">
                    <SolidColorBrush x:Key="MillworkBrushPrimaryText" Color="#0B6754" />
                </ResourceDictionary>
                <ResourceDictionary x:Key="Dark">
                    <SolidColorBrush x:Key="MillworkBrushPrimaryText" Color="#74DEC5" />
                </ResourceDictionary>
            </ResourceDictionary.ThemeDictionaries>
        </ResourceDictionary>
    </StackPanel.Resources>
    <mw:Button Content="Confirm" Variant="Text" />
    <mw:Button Content="Approve" Variant="Text" />
</StackPanel>
```

Controls outside the panel keep the normal accent text color. For a complete local brand palette,
put the Light/Dark dictionaries from the previous example in `UserControl.Resources` instead of
`Application.Resources`. Resource lookup uses the closest matching resource in scope.

Keep each token's type: brush tokens need `SolidColorBrush` (or another compatible brush), while
padding and radius tokens need `Thickness` and `CornerRadius`. For example, these resources in a
view's `Resources` change default padding and medium corners within that scope:

```xml
<Thickness x:Key="MillworkPaddingDefault">20,12</Thickness>
<CornerRadius x:Key="MillworkRadiusMd">14</CornerRadius>
```

Tokens affect the properties that reference them. A Small or Large control may reference a different
size token, and a property explicitly set on a control takes precedence over a theme default.

## Change a part inside a control

When there is no property or token for what you want, a style can reach a part of the control's template with
`/template/`. The names of the parts are in the control's file under
[Themes/Controls](https://github.com/chrizpro/Millwork/tree/main/Millwork/Themes/Controls), and the
[Inspector](/inspector/) shows them in a running app.

```xml
<UserControl.Styles>
    <Style Selector="mw|Button.roomy /template/ StackPanel#PART_Layout">
        <Setter Property="Spacing" Value="16" />
    </Style>
</UserControl.Styles>

<mw:Button Classes="roomy" Content="Save changes" />
```

**The selector needs a class or a state before `/template/`.** A value written in a template outranks a style without one, so
`mw|Button /template/ StackPanel#PART_Layout` matches and still changes nothing. To reach every button, use a state that is
always true, such as `mw|Button:not(.original)`.

Two kinds of parts cannot be changed this way: a value that the control sets from code while it runs, such as the length of a
progress bar, and charts, which are drawn instead of built from parts. A part can also be renamed in a later version, so
check these styles when you update.

## Reuse a named control theme

For controls that opt into a shared appearance, base a named theme on Millwork's existing theme.
Place this in your view's `Resources` after Millwork has been registered:

```xml
<ControlTheme x:Key="QuietAction"
              TargetType="mw:Button"
              BasedOn="{StaticResource {x:Type mw:Button}}">
    <Setter Property="Variant" Value="Outlined" />
    <Setter Property="Size" Value="Small" />
    <Setter Property="IsRippleEnabled" Value="False" />
</ControlTheme>
```

Apply it explicitly:

```xml
<mw:Button Content="Reset preferences" Theme="{StaticResource QuietAction}" />
<mw:Button Content="Save changes" />
```

`BasedOn` retains Millwork's template and interaction states while sharing your defaults. A named theme
without a base must supply its own visual structure. For the complete example, see
[A reusable local control theme](/recipes/control-themes).

## Style graphs through their drawing properties

Custom-drawn charts expose brushes and rendering options rather than a template part for every
mark. Style the chart itself or individual series:

```xml
<mw:RadarChart Values="{Binding Scores}" Labels="{Binding Categories}"
               Minimum="0" Maximum="100"
               Accent="{DynamicResource MillworkBrushSuccess}"
               GridShape="Circle" FillOpacity="0.5"
               StrokeThickness="3" MarkerSize="8" />
```

For multiple profiles, use `ChartSeries.Brush` and `ChartSeries.Fill`. For compact trends, use
Sparkline's appearance properties. Refer to each chart's API table for its supported options.

## When a style does not take effect

| Symptom | Check |
| --- | --- |
| A Millwork control has no visual presentation | Register `MillworkTheme` and retain the base theme. |
| A selector matches nothing | Use `mw\|Button` for a Millwork button; check its class/name and the style's scope. |
| A setter loses to a property on the element | Local property values override style setters; remove the local value if the style should control it. |
| A setter on a plain type selector, such as `mw\|Card`, loses to a variant | Add a class, such as `mw\|Card.promo`. Millwork chooses variants with pseudo-classes, which outrank a selector that has only a type. |
| A value changes only during hover or loading | Check pseudo-class styles and template elements for that state. |
| Colors stay fixed when switching themes | Use `DynamicResource` and supply the appropriate Light/Dark token resources. |
| A setter on a template part has no effect | Put a class or a state before `/template/`. See [Change a part inside a control](#change-a-part-inside-a-control). |
| A token override has no effect | Check its exact key, resource type, scope, and whether that control/property uses it. |
| A custom theme removes the control's presentation | Retain Millwork's theme with `BasedOn`, or supply a complete template. |

Styles are resolved by property priority, state, scope, and declaration order. Adding another setter
does not override a local value or necessarily override a state-specific style.

To see which of these it is, open the [Inspector](/inspector/) and select the control. **Styles** lists every selector
aimed at it and whether it matches, **Value sources** shows which setter won, and **Force state** holds a hover or
pressed state still while you look. [Why does my style have no effect?](/inspector/problems#why-does-my-style-have-no-effect)
goes through it step by step.

Before sharing a style, check light/dark themes, keyboard focus, hover, pressed, disabled, and any
loading or validation states the component supports. Template-part selectors are control-specific;
use the documented contract when customizing them.

For Avalonia's underlying rules, see [Style selectors](https://v11.docs.avaloniaui.net/docs/reference/styles/style-selector-syntax/),
[Setter precedence](https://v11.docs.avaloniaui.net/docs/guides/styles-and-resources/setter-precedence/),
and [Theme variants](https://v11.docs.avaloniaui.net/docs/guides/styles-and-resources/how-to-use-theme-variants/).
