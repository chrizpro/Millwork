# Pages that fit a phone

People open a website on their phone and expect it to fit. Millwork's controls already change for a narrow window and for a
finger, as [the adaptive axis](/guide/adaptive) describes. This page is about the page around them. It works the same in a browser, in a
phone app and in a desktop window that somebody makes narrow.

## Which of this do I need?

| You are making | What to do |
| --- | --- |
| A desktop app | Nothing on this page is required. A window can still be made narrow, so set its `MinWidth`. |
| A phone app | Design for 390 pixels. The controls take care of the finger. |
| A website | Everything on this page. The same address opens on a phone and on a wide monitor. |
| One app for all of them | Everything on this page. |

The Avalonia template makes a project for the desktop, the browser, Android and iOS, and they all show the same views. So you can give one
of them a view of its own, but you do not have to. The browser is the case to watch: there is one build for every visitor, and it cannot
know from its project whether it is on a phone. It has to look at the width while it runs, which is what the tools below do.

There are three of them, and most pages need no more.

| To do this | Use |
| --- | --- |
| Show cards in four columns, then two, then one | `ResponsiveGrid` |
| Put filters or a summary beside the content, and under it on a phone | `SidebarLayout` |
| Show something only on a phone, or never there | `MillworkAdaptive.VisibleFrom` and `VisibleUpTo` |

## Columns that follow the width

You say how narrow a column may get. `ResponsiveGrid` adds another column whenever all of them can still be that wide.

```xml
<mw:ResponsiveGrid MinColumnWidth="220" MaxColumns="4" ColumnSpacing="18" RowSpacing="28">
    <mw:Card Title="Lamp" />
    <mw:Card Title="Teapot" />
    <mw:Card Title="Clock" />
</mw:ResponsiveGrid>
```

It is a panel, so it can also lay out the items of a list:

```xml
<ItemsControl ItemsSource="{Binding Products}">
    <ItemsControl.ItemsPanel>
        <ItemsPanelTemplate>
            <mw:ResponsiveGrid MinColumnWidth="160" />
        </ItemsPanelTemplate>
    </ItemsControl.ItemsPanel>
</ItemsControl>
```

It makes all of its children at once. For thousands of items, use a [List](/components/list) or a [Data View](/components/data-view).

A form works well with it too. Two short fields share a row when there is room, and get a row each when there is not:

```xml
<mw:ResponsiveGrid MinColumnWidth="180" MaxColumns="2" ColumnSpacing="14">
    <mw:TextField Label="Street" />
    <mw:TextField Label="Town" />
</mw:ResponsiveGrid>
```

## Something beside the content

```xml
<mw:SidebarLayout SidebarWidth="260" Spacing="32" StackBelow="720">
    <mw:SidebarLayout.Sidebar>
        <StackPanel Spacing="12">
            <mw:CheckBox Content="On sale" />
            <mw:CheckBox Content="Here tomorrow" />
        </StackPanel>
    </mw:SidebarLayout.Sidebar>

    <TextBlock Text="The products" />
</mw:SidebarLayout>
```

In less room than `StackBelow`, the two go under each other. A sidebar on the left ends up on top and one on the right ends up below,
so `SidebarPlacement` also says what people read first. `SidebarWidth` takes pixels, `Auto`, or a share such as `0.5*`.

Both panels look at the room they have themselves and not at the window. They still do the right thing inside a dialog.

## Something else on a phone

Some parts do not shrink. A row of links becomes a [bottom navigation](/components/bottom-navigation), and a column of filters becomes a
button that opens a [sheet](/components/sheet). Write both, and say where each belongs:

```xml
<DockPanel>
    <mw:BottomNavigation DockPanel.Dock="Bottom" mw:MillworkAdaptive.VisibleUpTo="Compact" SelectedIndex="{Binding Page}">
        <mw:BottomNavigationItem Label="Home" />
        <mw:BottomNavigationItem Label="Search" />
    </mw:BottomNavigation>

    <mw:SegmentedControl DockPanel.Dock="Top" mw:MillworkAdaptive.VisibleFrom="Medium" SelectedIndex="{Binding Page}">
        <mw:SegmentedControlItem Content="Home" />
        <mw:SegmentedControlItem Content="Search" />
    </mw:SegmentedControl>

    <TextBlock Text="The page" />
</DockPanel>
```

`Compact` is a window of up to 600 pixels, `Medium` goes to 1024, and `Expanded` is everything wider. A control that is hidden this way
takes no room. If your app hides the control itself, it stays hidden.

For any other difference, such as a smaller title or less padding, use a
[container query](/guide/adaptive#form-factor) in your styles.

## What the controls do for you

You do not have to do anything for these.

- **A finger gets 44 pixels.** Buttons, fields, switches, rows and the small buttons inside controls are at least that high to a finger, whatever
  their `Size`. [The adaptive axis](/guide/adaptive#input-mode) says how to change that.
- **A [Dropdown](/components/dropdown) and a [Color Field](/components/color-picker) open in a [sheet](/components/sheet)** and not in a small popup.
- **[Steps](/components/steps), a [Timeline](/components/timeline) across the page and a [Pick List](/components/pick-list)** put their parts under each other when they
  would be too narrow to read.

Every live example in this documentation is tested at 360 pixels wide and with a finger. A test fails when one is cut off or hard to hit.

## Check it

- **Make the window narrow.** 390 pixels is a common phone, and 360 a small one. Nothing should be cut off at the side.
- **Use a real phone.** Open the page over your network. A finger is wider than a pointer, and the keyboard takes half the screen.
- **Try a browser's device mode with care.** In Chrome's, an Avalonia page can be drawn too large when the pretend phone has more
  than one pixel per point. Set the device pixel ratio to 1. A real phone does not have this problem.

The [shop](/showcase/provenance), the [social network](/showcase/downlink) and the [ranking tool](/showcase/frontrunner) in the showcase are
built this way. Open one on your phone.

::: tip Is it a website?
An Avalonia page is drawn on a canvas. Search engines cannot read it, and it takes longer to open than plain HTML. It suits an app that
people use in a browser. For a page that has to be found in Google, use HTML. [Platforms](/guide/platforms#web) says more.
:::
