# Context Menu and Menu Flyout

## Overview

A menu. `ContextMenu` opens where people right-click, or press and hold on a touch screen. `MenuFlyout` opens from a button. Both
hold `MenuItem`s.

People do not see that something has a context menu, so offer its actions somewhere else too. On a phone, an
[Action Sheet](/components/action-sheet) is easier to use.

## Examples

### Basic use

```xml
<Border>
  <Border.ContextMenu>
    <mw:ContextMenu>
      <mw:MenuItem Header="Copy" Icon="⧉" InputGesture="Ctrl+C"
                   Command="{Binding CopyCommand}" />
      <mw:MenuItem Header="-" />
      <mw:MenuItem Header="Delete" IsDestructive="True"
                   Command="{Binding DeleteCommand}" />
    </mw:ContextMenu>
  </Border.ContextMenu>
</Border>
```

<Example example="context-menu" poster="/snapshots/fig-context-menu-light.png" posterDark="/snapshots/fig-context-menu-dark.png" :height="480" caption="Right-click or press and hold the surface in the live example." />

A header of `-` is a line between items. `IsDestructive` makes an item red. `InputGesture` only shows the shortcut. To make it work, add a
`KeyBinding` to the window.

### From a button

```xml
<mw:Button Content="More">
  <mw:Button.Flyout>
    <mw:MenuFlyout Placement="BottomEdgeAlignedLeft">
      <mw:MenuItem Header="Rename" Command="{Binding RenameCommand}" />
      <mw:MenuItem Header="Move to">
        <mw:MenuItem Header="Archive" Command="{Binding ArchiveCommand}" />
      </mw:MenuItem>
    </mw:MenuFlyout>
  </mw:Button.Flyout>
</mw:Button>
```

A `MenuItem` inside another makes a submenu.

## Usage notes

- **For an item that can be on or off**, set `ToggleType` and bind `IsChecked`. With a `GroupName`, only one item of the group is on.
- **To keep the menu open after a press**, set `StaysOpenOnClick="True"`.
- **To create the items from a list**, set `ItemsSource`.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`ContextMenu`](/csharp/context-menu), [`MenuFlyout`](/csharp/menu-flyout) and [`MenuItem`](/csharp/menu-item) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | `null` | The collection of menu items. Use it instead of writing them in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `MenuFlyout.ItemsSource` | `IEnumerable?` | `null` | Data items used to build the menu. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.MenuFlyout](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_MenuFlyout))</span> |
| `MenuFlyout.ItemTemplate` | `IDataTemplate?` | `null` | Template used to present menu items. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.MenuFlyout](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_MenuFlyout))</span> |
| `MenuItem.Command` | `ICommand?` | `null` | Action executed when the menu item is invoked. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.MenuItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_MenuItem))</span> |
| `MenuItem.CommandParameter` | `object?` | `null` | Value passed to Command when the action runs. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.MenuItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_MenuItem))</span> |
| `MenuItem.GestureText` | `string?` | `—` | InputGesture as the menu writes it, such as Ctrl+S. |
| `MenuItem.IsChecked` | `bool` | `false` | Current checked state of a selectable menu item. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.MenuItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_MenuItem))</span> |
| `MenuItem.IsDestructive` | `bool` | `false` | Marks an entry that deletes or cannot be undone. |
| `MenuItem.ItemsSource` | `IEnumerable?` | `null` | The collection of items in the submenu. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `MenuItem.ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `MenuItem.SelectedIndex` | `int` | `—` | The position of the selected item, counting from 0. It is -1 when nothing is selected. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `MenuItem.SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SelectedIndex` | `int` | `—` | The position of the selected item, counting from 0. It is -1 when nothing is selected. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `MenuItem.Click` | `RoutedEventArgs` | Raised when the button is activated by pointer, keyboard, or its invocation method. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.MenuItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_MenuItem))</span> |
| `MenuItem.SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|ContextMenu`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `ContextMenu`, `MenuFlyoutPresenter`, `MenuItem` | Style these visual controls or replace their control themes. MenuFlyout uses MenuFlyoutPresenter to display its items. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `MenuItem:destructive` | `IsDestructive` is true. |
| `MenuItem:open` | Its submenu is open. |
| `MenuItem:separator` | It is a separator line, written as a header of `-`. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDangerText` | Text of `MenuItem:destructive`. |
| `MillworkBrushDisabledForeground` | Text of `MenuItem:disabled`. |
| `MillworkBrushForeground` | Text of `MenuItem`. |
| `MillworkBrushForegroundMuted` | Line of the chevron in `MenuItem`. |
| `MillworkBrushForegroundSubtle` | Text of the gesture text in `MenuItem`. |
| `MillworkBrushHover` | Background of the layout root in `MenuItem:selected`, `MenuItem:open`. |
| `MillworkBrushOutline` | Background of the frame in `MenuItem:separator`. |
| `MillworkBrushPopupBackground` | Background of `ContextMenu`; background of `MenuFlyoutPresenter`; background of the frame in `MenuItem`. |
| `MillworkBrushPopupBorder` | Border of `ContextMenu`; border of `MenuFlyoutPresenter`; border of the frame in `MenuItem`. |
| `MillworkBrushPressed` | Background of the layout root in `MenuItem:pressed`. |
| `MillworkBorderThin` | Border thickness of `ContextMenu`; border thickness of `MenuFlyoutPresenter`; border thickness of the frame in `MenuItem`. |
| `MillworkFontSizeMd` | Text size of `MenuItem`. |
| `MillworkFontSizeSm` | Text size of the gesture text in `MenuItem`. |
| `MillworkRadiusMd` | Corners of `ContextMenu`; corners of `MenuFlyoutPresenter`; corners of the frame in `MenuItem`. |
| `MillworkRadiusSm` | Corners of `MenuItem`. |
| `MillworkShadow3` | Shadow of the frame in `ContextMenu`; shadow of the frame in `MenuFlyoutPresenter`; shadow of the frame in `MenuItem`. |
| `MillworkTouchTargetMin` | Touch min height of `MenuItem`. |
