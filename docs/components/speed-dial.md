# Speed Dial

## Overview

A round button that opens a few related actions around it. Use it for two to five ways to create something, on a canvas
or a phone screen.

For a single action, use a [Floating Action Button](/components/floating-action-button). In a desktop form or toolbar, use a
[Split Button](/components/split-button) or a [Menu Flyout](/components/context-menu).

## Examples

### Basic use

```xml
<mw:SpeedDial IsOpen="{Binding IsCreateOpen, Mode=TwoWay}" Direction="Up">
  <mw:SpeedDialAction Icon="▣" Content="Photo" Command="{Binding AddPhotoCommand}" />
  <mw:SpeedDialAction Icon="▤" Content="Document" Command="{Binding AddDocumentCommand}" />
</mw:SpeedDial>
```

<Example example="speed-dial" poster="/snapshots/fig-speed-dial-light.png" posterDark="/snapshots/fig-speed-dial-dark.png" :height="520" caption="Open upward with labels, left without labels, or keep the dial closed." />

`Direction` is `Up`, `Down`, `Left` or `Right`. The labels show when the actions are above each other. In a row there is no
room for them, so choose icons that people know.

## Usage notes

- **To keep it open after an action**, set `CloseOnAction="False"`.
- **To change the icon while it is open**, for example to a cross, set `OpenIcon`.
- `OpenOnHover` and `OpenOnFocus` open it without a press.
- The arrow keys move between the actions. <kbd>Escape</kbd> closes it and returns to the button.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`SpeedDial`](/csharp/speed-dial) and [`SpeedDialAction`](/csharp/speed-dial-action) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CloseOnAction` | `bool` | `true` | Closes after a SpeedDialAction is invoked. |
| `Direction` | [`SpeedDialDirection`](/csharp/speed-dial-direction) | `Up` | Up, Down, Left or Right. |
| `Icon` | `object?` | `"+"` | Trigger content. |
| `IsOpen` | `bool` | `false` | Whether actions are revealed; binds two-way. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `OpenIcon` | `object?` | `null` | The icon on the button while the actions are shown. When null, the icon stays the same. |
| `OpenOnFocus` | `bool` | `false` | Shows the actions when the button gets the keyboard focus. |
| `OpenOnHover` | `bool` | `false` | Shows the actions when the pointer is over the button. |
| `SpeedDialAction.Command` | `ICommand?` | `null` | Runs when the control is pressed. The control is disabled while the command cannot run. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `SpeedDialAction.CommandParameter` | `object?` | `null` | Passed to `Command`. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `SpeedDialAction.Content` | `object?` | `null` | The label of the action. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `SpeedDialAction.Icon` | `object?` | `null` | The glyph in the round button. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close()` | `void` | Hides the actions without replacing an IsOpen binding. |
| `Open()` | `void` | Reveals the actions without replacing an IsOpen binding. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SpeedDialAction.Click` | `RoutedEventArgs` | Raised when the control is pressed, by pointer or keyboard. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|SpeedDial`. A name with a colon is a state: add it to the type, as in `mw|SpeedDial:at-left`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `SpeedDial:at-left` | It is at the left (`HorizontalAlignment`) and opens up or down. |
| `SpeedDial:down`, `SpeedDial:left`, `SpeedDial:right`, `SpeedDial:up` | `Direction` has this value. |
| `SpeedDial:horizontal` | `Direction` is `Left` or `Right`. |
| `SpeedDial:open` | `IsOpen` is true. |
| `SpeedDialAction:at-left` | The dial is at the left, so the label comes after the round button. |
| `SpeedDialAction:labeled` | It has a label beside it. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushFocusRing` | Border of the round in `SpeedDialAction:focus-visible`. |
| `MillworkBrushForeground` | Text of `SpeedDialAction`. |
| `MillworkBrushHover` | Background of the state in `SpeedDialAction:pointerover`. |
| `MillworkBrushPressed` | Background of the state in `SpeedDialAction:pressed`. |
| `MillworkBrushPrimary` | Background of `SpeedDial`. |
| `MillworkBrushPrimaryText` | Text of the icon in `SpeedDialAction`. |
| `MillworkBrushSurfaceRaised` | Background of `SpeedDialAction`; background of the label in `SpeedDialAction`. |
| `MillworkFontSizeSm` | Text size of the content in `SpeedDialAction`. |
| `MillworkRadiusSm` | Corners of the label in `SpeedDialAction`. |
| `MillworkShadow1` | Shadow of the label in `SpeedDialAction`. |
| `MillworkShadow2` | Shadow of the round in `SpeedDialAction`. |
