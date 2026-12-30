# Accordion

## Overview

Sections that open and close under their headers. `Accordion` is a group that keeps one section open at a time, or several
if you allow it. Each section is an `AccordionItem`, which also works by itself.

Use it for content that most people can skip, such as an FAQ or advanced settings. When people need to compare the
sections, show them all, or use [Tabs](/components/tabs).

## Examples

### Basic use

```xml
<mw:Accordion>
  <mw:AccordionItem Header="What is included?" IsExpanded="True">
    Every plan includes desktop, mobile and browser support.
  </mw:AccordionItem>
  <mw:AccordionItem Header="Can I change plans?">
    Yes. Changes take effect at the next billing cycle.
  </mw:AccordionItem>
</mw:Accordion>
```

<Example example="accordion" poster="/snapshots/fig-accordion-light.png" posterDark="/snapshots/fig-accordion-dark.png" :height="460" caption="Opening one item closes the previous item." />

Opening a section closes the one that was open. Set `AllowMultiple="True"` to let several stay open.

### A single section

```xml
<mw:AccordionItem Header="Advanced settings" Subtitle="Optional controls"
                  IsExpanded="{Binding ShowAdvanced, Mode=TwoWay}">
  <mw:Switch Content="Use compact spacing" />
</mw:AccordionItem>
```

<Example example="accordion-item" poster="/snapshots/fig-accordion-item-light.png" posterDark="/snapshots/fig-accordion-item-dark.png" :height="380" caption="An open panel and a closed panel share the same header treatment." />

`IsExpanded` binds two-way. `Subtitle` is a second line under the header, and the content can be anything.

### Border and background

<Figure src="/snapshots/fig-accordion-variants-light.png" dark="/snapshots/fig-accordion-variants-dark.png" alt="Accordions in the outlined, plain and filled variants" />

```xml
<mw:Accordion Variant="Plain">...</mw:Accordion>
```

`Variant` is `Outlined`, with a border around each section, `Plain`, with a line between them, or `Filled`, with a tinted
surface. Set it on the accordion and all of its sections follow.

### Icon and spacing

```xml
<mw:AccordionItem Header="Advanced" HeaderPadding="12,6"
                  ContentPadding="12,4,12,8" ShowDivider="False"
                  ExpandIcon="+" CollapseIcon="−">
  <TextBox Watermark="Optional setting" />
</mw:AccordionItem>
```

`ExpandIcon` and `CollapseIcon` take text or a control. `ShowExpandIcon="False"` removes the icon, and `ShowDivider` the line
under an open header.

## Usage notes

- **To stop a section from opening or closing**, handle `Expanding` or `Collapsing` and set `e.Cancel`. If the open section
  refuses to close, the new one stays closed.
- **To keep a section as it is** but leave its content usable, set `IsHeaderEnabled="False"`. Your code can still open it.
- The header is a button, so <kbd>Tab</kbd>, <kbd>Enter</kbd> and <kbd>Space</kbd> work.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`Accordion`](/csharp/accordion) and [`AccordionItem`](/csharp/accordion-item) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AccordionItem.CollapseIcon` | `object?` | `null` | Indicator content when expanded, used together with `ExpandIcon`. |
| `AccordionItem.Content` | `object?` | `null` | Body content and its template. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `AccordionItem.ContentPadding` | `Thickness` | `16,4,16,16` | Padding around the disclosed content. |
| `AccordionItem.ExpandIcon` | `object?` | `null` | Indicator content when collapsed. Unset, an arrow is drawn that turns over when the panel opens. |
| `AccordionItem.HeaderPadding` | `Thickness` | `16,12,16,12` | Padding around the header. |
| `AccordionItem.IndicatorTemplate` | `IDataTemplate?` | `null` | Template for the expansion indicator. |
| `AccordionItem.IsExpanded` | `bool` | `false` | Two-way disclosure state. |
| `AccordionItem.IsHeaderEnabled` | `bool` | `true` | Allows header activation. The body and programmatic methods remain available. |
| `AccordionItem.ShowDivider` | `bool` | `true` | Shows the rule between the header and body. |
| `AccordionItem.ShowExpandIcon` | `bool` | `true` | Shows the expansion indicator. |
| `AccordionItem.Subtitle` | `string?` | `null` | Optional supporting line in the header. |
| `AllowMultiple` | `bool` | `false` | Allows several panels to remain open. |
| `ExpandedIndex` | `int` | `-1` | Two-way index of the first open panel. Set -1 to collapse all; in multiple mode selecting another index leaves existing panels open. |
| `IsCollapsible` | `bool` | `true` | When false, requests to collapse the last open panel are rejected. Switching panels remains allowed. |
| `Items` | `ItemCollection` | `empty` | AccordionItem controls in disclosure order. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemSpacing` | `double` | `8` | Nonnegative gap between panels; zero creates a joined group. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `Variant` | [`AccordionVariant`](/csharp/accordion-variant) | `Outlined` | Outlined, Plain or Filled items. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `AccordionItem.Collapse()` | `void` | Closes the body while preserving an existing binding. |
| `AccordionItem.Expand()` | `void` | Opens the body while preserving an existing binding. |
| `AccordionItem.Toggle()` | `void` | Changes the disclosure state. |
| `Collapse(int index)` | `bool` | Closes an item by index. Returns false for an invalid index. |
| `CollapseAll()` | `void` | Closes every realized item. |
| `Expand(int index)` | `bool` | Opens an item by index. Returns false for an invalid index. |
| `ExpandAll()` | `void` | Opens every item when AllowMultiple is true. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `AccordionItem.Expanding` | `CancelEventArgs` | Raised before opening. Set Cancel to keep the panel closed. |
| `AccordionItem.Collapsing` | `CancelEventArgs` | Raised before closing. Set Cancel to keep the panel open. |
| `AccordionItem.Expanded` | `EventArgs` | Raised after the body opens. |
| `AccordionItem.Collapsed` | `EventArgs` | Raised after the body closes. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Accordion`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:plain`, `:filled` | Pseudo-classes on `AccordionItem`, set from `Variant`. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `AccordionItem:expanded` | `IsExpanded` is true. |
| `AccordionItem:filled`, `AccordionItem:plain` | `Variant` has this value. |
| `AccordionItem:has-subtitle` | `Subtitle` is set. |
| `AccordionItem:no-divider` | `ShowDivider` is false. |
| `AccordionItem:no-indicator` | `ShowExpandIcon` is false. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForeground` | Text of `AccordionItem`. |
| `MillworkBrushForegroundMuted` | Text of the subtitle in `AccordionItem`; text of the chevron in `AccordionItem`; line of the arrow in `AccordionItem`. |
| `MillworkBrushOutline` | Border of `AccordionItem`. |
| `MillworkBrushSurfaceRaised` | Background of `AccordionItem`. |
| `MillworkBrushSurfaceVariant` | Background of `AccordionItem:filled`. |
| `MillworkFontSizeSm` | Text size of the subtitle in `AccordionItem`. |
| `MillworkRadiusMd` | Corners of `AccordionItem`. |
