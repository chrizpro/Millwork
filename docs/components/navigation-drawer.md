# Navigation Drawer

## Overview

A panel at the edge of the window that holds the main destinations of the app. It can slide over the page, push the page aside,
stay open, or shrink to a strip of icons.

On a phone with three to five destinations, use [Bottom Navigation](/components/bottom-navigation). For a panel with details
or a form, use a [Sheet](/components/sheet).

## Examples

### Basic use

<Example
  example="navigation-drawer"
  poster="/snapshots/fig-navigation-drawer-light.png"
  posterDark="/snapshots/fig-navigation-drawer-dark.png"
  :height="600"
  caption="Press outside the drawer, or Escape, to close it. The menu button opens it again."
  />

```xml
<mw:NavigationDrawer IsOpen="{Binding IsMenuOpen}">
    <mw:NavigationDrawer.Drawer>
        <StackPanel>
            <mw:ListItem LeadingContent="⌂" IsSelected="True">Home</mw:ListItem>
            <mw:ListItem LeadingContent="✉">Inbox</mw:ListItem>
        </StackPanel>
    </mw:NavigationDrawer.Drawer>

    <views:HomeView />
</mw:NavigationDrawer>
```

The content is your page, and `Drawer` is the panel. Put the control at the root of the window, so that the panel can cover all
of it.

`IsOpen` binds two-way, so your view model also knows when someone closed the drawer by pressing beside it. For a menu
button, bind its command to the drawer's `OpenCommand`.

### Beside the page on a wide window

```xml
<mw:NavigationDrawer Mode="Rail" ResponsiveBreakpoint="800" IsOpen="{Binding IsMenuOpen}">
    <mw:NavigationDrawer.RailContent>
        <views:MenuIcons />
    </mw:NavigationDrawer.RailContent>
    <mw:NavigationDrawer.Drawer>
        <views:Menu />
    </mw:NavigationDrawer.Drawer>
    <views:HomeView />
</mw:NavigationDrawer>
```

`Mode` decides how the drawer shares the window with the page:

| `Mode` | What it does |
| --- | --- |
| `Overlay` | Slides over the page and dims it. The default. |
| `Persistent` | Opens beside the page, which moves over. |
| `Permanent` | Stays open beside the page. |
| `Rail` | Shrinks to a narrow strip, `RailContent`, when it is closed. |

Below the width in `ResponsiveBreakpoint`, the drawer slides over the page whatever `Mode` says. One drawer then works on a
desktop and on a phone.

## Usage notes

- **To open it with a swipe**, set `EnableSwipe="True"`. The drawer opens when the finger lifts. It does not follow the
  finger.
- **To keep it open until people choose**, set `IsDismissable="False"`. Pressing beside it and <kbd>Escape</kbd> then do
  nothing.
- **To refuse opening or closing**, handle `Opening` or `Closing` and set `e.Cancel`.
- `Placement` puts it at another side, and `DrawerWidth` and `DrawerHeight` set its size.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`NavigationDrawer`](/csharp/navigation-drawer) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CloseCommand` | `ICommand` | `—` | Closes the drawer from an MVVM command. |
| `Content` | `object?` | `null` | The page the drawer slides over. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Drawer` | `object?` | `null` | What the drawer holds. |
| `DrawerHeight` | `double` | `280` | How tall the drawer is when it opens from the top or the bottom. |
| `DrawerTemplate` | `IDataTemplate?` | `null` | Builds the drawer when Drawer is not a control. |
| `DrawerWidth` | `double` | `288` | Width of the panel. |
| `EnableSwipe` | `bool` | `false` | Whether a swipe from the edge opens the drawer and a swipe back closes it. |
| `FinalFocusControl` | `Control?` | `null` | Optional focus target when the surface closes. |
| `InitialFocusControl` | `Control?` | `null` | Optional first focus target inside the open surface. |
| `IsDismissable` | `bool` | `true` | Whether a press on the scrim, or Escape, closes it. |
| `IsOpen` | `bool` | `false` | Whether the drawer is showing. Binds two-way. |
| `Mode` | [`NavigationDrawerMode`](/csharp/navigation-drawer-mode) | `Overlay` | Whether the drawer covers the page, pushes it aside, stays open, or shrinks to a rail. |
| `OpenCommand` | `ICommand` | `—` | Opens the drawer from an MVVM command. |
| `Placement` | `Dock` | `Left` | Which side of the window the drawer opens from. |
| `RailContent` | `object?` | `null` | What the rail shows while the drawer is closed, usually icons. |
| `RailSize` | `double` | `64` | How wide the rail is, or how tall at the top or the bottom. |
| `ResponsiveBreakpoint` | `double?` | `null` | Below this control width the drawer slides over the page, whatever `Mode` says. Null, the default, always uses `Mode`. |
| `RestoreFocus` | `bool` | `true` | Returns focus to the trigger or FinalFocusControl when closed. |
| `TrapFocus` | `bool` | `true` | Cycles Tab and Shift+Tab within the open surface. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close()` | `bool` | Closes the drawer regardless of IsDismissable. |
| `Open()` | `bool` | Opens the drawer. |
| `Toggle()` | `bool` | Opens or closes the drawer, preserving an existing IsOpen binding. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Opening` | `CancelEventArgs` | Raised before opening or closing. Set Cancel to reject the transition. |
| `Closing` | `CancelEventArgs` | Cancelable notification before the drawer closes. |
| `Opened` | `EventArgs` | Raised after opening. |
| `Closed` | `EventArgs` | Raised after closing. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|NavigationDrawer`. A name with a colon is a state: add it to the type, as in `mw|NavigationDrawer:open`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:open` | `IsOpen` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushScrim` | Background of the scrim. |
| `MillworkBrushSurfaceRaised` | Background. |
| `MillworkShadow4` | Shadow of the drawer. |
