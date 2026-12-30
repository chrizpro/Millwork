# Top App Bar

## Overview

The bar at the top of a screen: a back or menu button, the title, and a few actions.

## Examples

### Basic use

<Example example="top-app-bar" poster="/snapshots/fig-top-app-bar-light.png" posterDark="/snapshots/fig-top-app-bar-dark.png" :height="560" phoneOnly />

```xml
<mw:TopAppBar IsElevated="True" NavigationContent="←" Actions="⋮">Inbox</mw:TopAppBar>
```

The content is the title. Without `NavigationContent`, the title moves to the edge.

### Buttons

```xml
<mw:TopAppBar Content="Design review">
    <mw:TopAppBar.NavigationContent>
        <mw:Button Icon="‹" Variant="Text" Shape="Pill" Command="{Binding Stack.BackCommand}" />
    </mw:TopAppBar.NavigationContent>
    <mw:TopAppBar.Actions>
        <StackPanel Orientation="Horizontal">
            <mw:Button Icon="☆" Variant="Text" Shape="Pill" />
            <mw:Button Icon="⋮" Variant="Text" Shape="Pill" />
        </StackPanel>
    </mw:TopAppBar.Actions>
</mw:TopAppBar>
```

Bind the back button to the `BackCommand` of a [Navigation Stack](/components/navigation-stack), and it disables itself on
the first page. Keep to two or three actions, and put the rest in a [menu](/components/context-menu) or an
[Action Sheet](/components/action-sheet).

### Following the scrolling

```xml
<DockPanel>
    <mw:TopAppBar DockPanel.Dock="Top" Content="Inbox" ScrollSource="{Binding #Page}" />
    <ScrollViewer x:Name="Page">
        <views:MessageList />
    </ScrollViewer>
</DockPanel>
```

With a `ScrollSource`, the bar gets its shadow once the page has scrolled. Set `HideOnScroll="True"` to hide
the bar while people scroll down and bring it back when they scroll up. The space it stood in stays, so lay the bar over
the page if you use this.

To set the shadow yourself, use `IsElevated`.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`TopAppBar`](/csharp/top-app-bar) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Actions` | `object?` | `null` | Trailing action content, commonly icon buttons. |
| `Content` | `object?` | `null` | Shown in place of `Title`, when a line of text is not enough. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `ElevateOnScroll` | `bool` | `true` | Draws the shadow only after `ScrollSource` has been scrolled. |
| `HideOnScroll` | `bool` | `false` | Hides the bar while scrolling down and shows it again when scrolling up. Its space stays. |
| `IsElevated` | `bool` | `false` | Adds the theme elevation treatment to the app bar. |
| `NavigationContent` | `object?` | `null` | Leading navigation content, commonly a back or menu button. |
| `ScrollSource` | `ScrollViewer?` | `null` | The scroll viewer to follow for `ElevateOnScroll` and `HideOnScroll`. |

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

Style the control through its type, `mw|TopAppBar`. A name with a colon is a state: add it to the type, as in `mw|TopAppBar:elevated`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:elevated` | `IsElevated` is true. |
| `:has-actions` | `Actions` is set. |
| `:has-navigation` | `NavigationContent` is set. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushSurfaceRaised` | Background. |
| `MillworkFontSizeLg` | Text size. |
| `MillworkFontSizeMd` | Text size of the nav; text size of the actions. |
| `MillworkShadow2` | Shadow in `:elevated`. |
