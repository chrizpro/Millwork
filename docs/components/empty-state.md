# Empty State

## Overview

What a screen shows when there is nothing to show: why it is empty, and what to do next. Use it in place of an empty list,
grid or search result. While content is still loading, use a [Skeleton](/components/skeleton) instead.

## Examples

### Basic use

```xml
<mw:EmptyState Icon="▤" Title="No projects yet"
               Description="Create a project to organize your work.">
  <mw:Button Content="Create project" Command="{Binding CreateProjectCommand}" />
</mw:EmptyState>
```

<Example example="empty-state" poster="/snapshots/fig-empty-state-light.png" posterDark="/snapshots/fig-empty-state-dark.png" :height="400" caption="A specific explanation and a direct next action." />

The content of the control is the place for an action. The icon, description and action are all optional, and the layout
closes up around the ones you leave out.

### Icon and spacing

<Example example="empty-state-options" poster="/snapshots/fig-empty-state-options-light.png" posterDark="/snapshots/fig-empty-state-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<mw:EmptyState Title="No documents" Description="Create your first document."
               Icon="▤" IconSize="80" ContentSpacing="16">
  <mw:Button Content="Create document" Command="{Binding CreateCommand}" />
</mw:EmptyState>
```

`IconTemplate` draws an illustration instead of a character. `IconSize` is the size of the surface behind it, and
`ContentSpacing` the space between the parts.

## Usage notes

- Say which kind of empty it is. *No projects yet* needs a create button. *Nothing matches "alpha"* needs a way to clear the
  search.
- Name the action after what it does, such as *Create project*.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`EmptyState`](/csharp/empty-state) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Content` | `object?` | `null` | Optional action region. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `ContentSpacing` | `double` | `8` | Gap between the empty-state content sections. |
| `Description` | `string?` | `null` | Explanation and direction. |
| `Icon` | `object?` | `null` | Optional glyph or image above the title. |
| `IconSize` | `double` | `64` | Size of the illustration surface. |
| `IconTemplate` | `IDataTemplate?` | `null` | Template for the illustration or icon. |
| `Title` | `string?` | `null` | Short statement of what is missing. |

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

Style the control through its type, `mw|EmptyState`. A name with a colon is a state: add it to the type, as in `mw|EmptyState:has-action`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:has-action` | `Content` or `ActionText` is set. |
| `:has-description` | `Description` is set. |
| `:has-icon` | `Icon` is set. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushForegroundMuted` | Text of the description. |
| `MillworkBrushPrimarySubtle` | Background of the icon. |
| `MillworkBrushPrimaryText` | Text of the icon. |
| `MillworkFontSizeLg` | Text size of the title. |
