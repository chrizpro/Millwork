# Avatar Groups, Badges and Button Groups

## Overview

Three small controls that arrange others:

- `AvatarGroup` overlaps avatars and turns the ones that do not fit into a count.
- `BadgeDecorator` pins a badge to a corner of anything.
- `ButtonGroup` joins buttons into one strip with a shared size and look.

## Examples

<Example example="composition-examples" poster="/snapshots/fig-composition-helpers-light.png" posterDark="/snapshots/fig-composition-helpers-dark.png" :height="760" caption="All three in the live example, with the popover and the paginator." />

### Avatar group

List the avatars inside it, or bind `ItemsSource` and draw each person with a template.

```xml
<kit:AvatarGroup MaxVisible="3">
    <kit:Avatar Initials="AL" />
    <kit:Avatar Initials="GH" />
    <kit:Avatar Initials="AT" />
    <kit:Avatar Initials="BL" />
</kit:AvatarGroup>
```

```xml
<kit:AvatarGroup ItemsSource="{Binding Members}" MaxVisible="5" TotalCount="{Binding MemberCount}">
    <kit:AvatarGroup.ItemTemplate>
        <DataTemplate>
            <kit:Avatar Initials="{Binding Initials}" ColorSeed="{Binding Name}" AutoColor="True" />
        </DataTemplate>
    </kit:AvatarGroup.ItemTemplate>
</kit:AvatarGroup>
```

Set `TotalCount` when you loaded only the first few people: with three shown and a total of 128, the last circle reads
`+125`. `SurplusFormatter` changes what it says. `Overlap` is how many pixels each avatar covers of the one before it, and
0 sets them side by side.

### Badge on anything

The child is what the badge sits on. `BadgeContent` takes a number, text, or a whole [Badge](/components/badge) when you
want its variants, its `99+` limit or a plain dot.

```xml
<kit:BadgeDecorator>
    <kit:BadgeDecorator.BadgeContent>
        <kit:Badge Count="{Binding Unread}" MaxCount="99" />
    </kit:BadgeDecorator.BadgeContent>
    <kit:Button Content="Inbox" Variant="Tonal" />
</kit:BadgeDecorator>
```

`BadgeHorizontalAlignment` and `BadgeVerticalAlignment` move it to another corner. The badge never takes the pointer, so
the control under it stays easy to press.

### Button group

```xml
<kit:ButtonGroup Variant="Outlined" Size="Small">
    <kit:Button Content="Copy" Command="{Binding CopyCommand}" />
    <kit:Button Content="Paste" Command="{Binding PasteCommand}" />
    <kit:Button Content="Delete" Command="{Binding DeleteCommand}" />
</kit:ButtonGroup>
```

The group sets `Size`, `Variant` and the corners of every button in it, so set those on the group. `Orientation` stacks
the buttons, all as wide as the widest.

## Usage notes

A button group holds actions, and nothing in it stays pressed. To choose one of several options, use
[Segmented Control](/components/segmented-control). For one main action with a few related ones, use
[Split Button](/components/split-button).

A badge adds nothing for someone who cannot see it. Say the count in the name of the control it sits on, for example
`AutomationProperties.Name="Inbox, 4 unread"`.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`ButtonGroup`](/csharp/button-group), [`AvatarGroup`](/csharp/avatar-group), [`BadgeDecorator`](/csharp/badge-decorator) and [`CompositionItemsControl`](/csharp/composition-items-control) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AvatarGroup.MaxVisible` | `int` | `4` | How many avatars are shown before the rest become a count. |
| `AvatarGroup.Overlap` | `double` | `10` | How far each avatar covers the one before it, in device-independent pixels. |
| `AvatarGroup.SurplusFormatter` | `Func<int, object>?` | `null` | Turns the number of people who did not fit into the content of the last circle. Unset, it reads `+3`. |
| `AvatarGroup.TotalCount` | `int?` | `null` | How many people there are in all, when only some of them are loaded. The count at the end uses it. |
| `BadgeDecorator.BadgeContent` | `object?` | `null` | What the badge shows: a number, text, or a control of your own. |
| `BadgeDecorator.BadgeHorizontalAlignment` | `HorizontalAlignment` | `Right` | Which side of the content the badge sits on. |
| `BadgeDecorator.BadgeVerticalAlignment` | `VerticalAlignment` | `Top` | Whether the badge sits at the top or the bottom of the content. |
| `BadgeDecorator.ChildContent` | `object?` | `null` | The content the badge sits on. |
| `BadgeDecorator.IsBadgeVisible` | `bool` | `true` | Whether the badge is shown. |
| `ButtonGroup.Orientation` | `Orientation` | `Horizontal` | Whether the buttons run across or down. |
| `ButtonGroup.Size` | [`ControlSize`](/csharp/control-size) | `Medium` | The size of every button in the group. |
| `ButtonGroup.Variant` | [`ButtonVariant`](/csharp/button-variant) | `Outlined` | How every button in the group looks. |
| `CompositionItemsControl.Items` | `ObservableCollection<object>` | `—` | The items, when they are listed in XAML or added in code. |
| `CompositionItemsControl.ItemsSource` | `IEnumerable?` | `—` | The items to show. When null, `Items` is used. |
| `CompositionItemsControl.ItemTemplate` | `IDataTemplate?` | `—` | How each item is drawn. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No additional members. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No additional members. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|AvatarGroup`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| Kit surface, foreground, primary and outline resources | Shared colors used by the composed/native controls. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `KitBrushSurface` | The ring that keeps overlapping avatars apart. |
