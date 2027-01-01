# The adaptive axis

Every control in this library that behaves differently on a phone switches on two values, and
neither of them is the operating system.

| | What it measures | Where it comes from |
| --- | --- | --- |
| `FormFactor` | How much horizontal room the control has | The width of the window it is in |
| `InputMode` | What the person is driving the app with | The type of the last pointer event |

## Why not the operating system

`OperatingSystem.IsAndroid()` is the obvious thing to reach for, and it is wrong in more cases than
it is right:

- A **desktop window snapped to half a screen** is 700px wide and wants the compact layout. It is
  not Android.
- A **Windows tablet** held in two hands wants 44px targets and no hover affordances. It is not iOS.
- A **WebAssembly build** reports its platform as the browser, whatever size the frame is. That
  includes this site's own playground — a device frame keyed off the OS would show a squashed
  desktop layout and call it a phone.

Window width and input modality get all three right, and they are what the control actually cares
about. Nothing in this library asks which OS it is running on.

## Form factor

| Value | Window width | Typical |
| --- | --- | --- |
| `Compact` | ≤ 600px | Phones, snapped windows, narrow frames |
| `Medium` | 601–1024px | Tablets in portrait, half-screen windows |
| `Expanded` | > 1024px | Desktop windows. The default when there is nothing to measure |

The breakpoints are `MillworkAdaptive.CompactMaxWidth` and `MillworkAdaptive.MediumMaxWidth`. Set them before
the first control is created; changing them later does not re-notify.

The controls whose own look depends on the width carry the current value as a pseudo-class: `:width-compact`,
`:width-medium` or `:width-expanded`. They are `Button`, `Card`, `CheckBox`, `Dropdown`, `RadioButton`,
`RichTextEditor` and `Slider`. Your own styles can select on it:

```xml
<Style Selector="mw|Card:width-compact">
    <Setter Property="Margin" Value="0,8" />
</Style>
```

To show a control only in some windows, set `MillworkAdaptive.VisibleFrom` or `VisibleUpTo` on it.
[Pages that fit a phone](/guide/responsive-pages) has examples, and two panels that arrange a page by its width.

For everything else, use Avalonia's container queries. They work on any control:

```xml
<Panel Container.Name="page" Container.Sizing="Width">
    <Panel.Styles>
        <ContainerQuery Name="page" Query="max-width:600">
            <Style Selector="mw|Tabs">
                <Setter Property="IsVisible" Value="False" />
            </Style>
        </ContainerQuery>
    </Panel.Styles>
</Panel>
```

## Input mode

`InputMode` is `Pointer` or `Touch`, tracked **per window** from the last pointer event. A press
from a finger switches it to `Touch`; a mouse move with no button down switches it back. A
touchscreen laptop is both, and which one matters is whichever was used last — so this is a live
value, not a capability check made at startup.

Before the first press there is nothing to go by, so Millwork starts with the likely answer: `Touch` on Android and iOS and in a
browser whose main pointer is a finger, and `Pointer` everywhere else. The first event corrects it.

Two things hang off it, and they are the two that matter most:

**Hover stops being an affordance.** Every hover style in this library is gated on `:pointer`, so on
touch it simply does not apply. This is not cosmetic: a hover state that never fires on the device
it was meant for is an affordance you think you have and do not.

**Targets clear the touch floor.** With a finger, the controls people tap are at least `MillworkTouchTargetMin` (44px)
high, whatever their `Size`. A `Size="Small"` button in a dense toolbar is correct with a mouse and unusable with a thumb.
Small parts, such as the × in a field, keep their look and take a finger that lands beside them.

It is a floor and nothing else: a button you made 56 high stays 56. The floor of a control is
`MillworkAdaptive.TouchMinHeight`, and `TouchMinWidth` for a button with only an icon. Set it to 0 to keep one control small, or use it on a control of
your own:

```xml
<StackPanel>
    <mw:Button Content="Dense" Size="Small" mw:MillworkAdaptive.TouchMinHeight="0" />
    <TextBox mw:MillworkAdaptive.TouchMinHeight="44" />
</StackPanel>
```

The `:touch` state is on every control in the window, including Avalonia's own and yours, so any style can use it. `:pointer` is only
on the controls named under [Form factor](#form-factor).

```xml
<!-- Your own control, following the same rule -->
<Style Selector="Button:pointer:pointerover">
    <Setter Property="Background" Value="{DynamicResource MillworkBrushHover}" />
</Style>
```

## Forcing either value

`MillworkAdaptive.FormFactor` and `MillworkAdaptive.InputMode` are **inherited attached properties**. Set
either on a window, a page or a panel and every Millwork control beneath it follows.

```xml
<Border mw:MillworkAdaptive.FormFactor="Compact"
        mw:MillworkAdaptive.InputMode="Touch">
    <!-- everything in here lays out as if it were on a phone -->
</Border>
```

```csharp
MillworkAdaptive.SetFormFactor(root, FormFactor.Compact);
MillworkAdaptive.SetInputMode(root, InputMode.Touch);
```

This is not a testing hook bolted on the side — it is how the device frame on this site works, and
how the mobile figures in these pages are rendered. There is one code path, and forcing the axis is
part of it.

Setting the property to `null` returns that value to being measured.

## What adapts

| Control | In a compact window | With touch |
| --- | --- | --- |
| `Button` | Roomier padding | At least 44px tall; no hover style |
| `Breadcrumb`, `Steps`, `Tree`, `PickList` | `Steps` and `PickList` go under each other when they have no room | Items at least 44px tall |
| `Card` | Less padding and a smaller radius | A card that can be pressed shows its border, since it cannot show hover |
| `CheckBox`, `RadioButton`, `Chip`, `Switch`, `Rating`, `SplitButton` | | At least 44px tall |
| `ColorField` | Opens in a sheet | At least 44px tall, with swatches of 44px |
| `DataGrid` | | Rows at least 44px tall; no hover style |
| `Dropdown` | Fills the width and opens in a [sheet](/components/dropdown#choosing-on-a-phone) | At least 44px tall; no hover style |
| `ListItem`, `MenuItem` | | At least 44px tall |
| `RichTextEditor` | | Toolbar buttons of 44px |
| `SegmentedControl` | | 44px tall, with the segments reaching the edge |
| `Slider` | | A larger thumb and a 44px track to grab |
| `Splitter` | | A strip of 32px to grab |
| `TextField`, `SearchBar`, `NumericField` | | At least 44px tall |

## Building your own on top

If you add controls to an application that uses this library, hold to the same three rules:

1. **Never make hover the only signal.** Pair it with a border, a fill, a focus ring — something a
   finger can see.
2. **Gate hover styles on `:pointer`.** The controls named under [Form factor](#form-factor) carry the
   pseudo-class. Put the same rule on yours by reading `MillworkAdaptive.ResolveInputMode(this)`.
3. **Switch on width, not on OS.** If you find yourself writing `#if ANDROID` in a view, the thing
   you actually mean is almost always `Compact`.
