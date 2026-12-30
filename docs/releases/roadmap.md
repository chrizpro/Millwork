# Roadmap and known gaps

What the library does not do yet, why, and what comes next. Nothing here is a promise with a date. The
[Advanced controls](/guide/advanced-controls#limits) guide has the smaller limits, control by control.

## Known gaps, with the reason

### Text

| Gap | Why it is not there |
| --- | --- |
| **`RichTextEditor` edits Markdown and does not show bold as bold while you type.** | Avalonia has no `RichTextBox`, and building a formatted document means owning caret movement, selection, input methods, undo, clipboard and accessibility, all of which come free from `TextBox`. [The reasoning, in full](/blog/markdown-not-wysiwyg) |
| **Its preview renders a subset of Markdown.** | No tables, nested lists, footnotes or inline HTML. |

### Lists and grids

| Gap | Why it is not there |
| --- | --- |
| **`DataGrid` cannot fold groups of rows or reorder columns by dragging.** | Groups are headers and subtotals over a flat list. Columns move from the keyboard in the column chooser, or with `MoveColumn`. [Data Grid](/components/data-grid#not-in-this-version) |
| **`SectionedList` has no sticky headers and no virtualization.** | Every row is created, which is right for settings and wrong for ten thousand contacts. Use a `ListBox` or the grid for those. |

### Gestures

The controls react when a finger lifts, and most do not follow it while it moves. Following it means deciding, in the
middle of a gesture, whether the person is scrolling the content or moving the page, and that decision has to be shared
by every control involved.

| Gap | Where |
| --- | --- |
| No edge swipe that drags the page back | [`NavigationStack`](/components/navigation-stack#usage-notes) |
| The page changes when the swipe ends | [`Tabs`](/components/tabs#usage-notes), [`Carousel`](/components/carousel) |
| The drawer opens when the swipe ends | [`NavigationDrawer`](/components/navigation-drawer#usage-notes) |
| One resting height at a time, dragged from its handle | [`Sheet`](/components/sheet#usage-notes) |
| No swipe to dismiss, and no entrance animation | [`ToastHost`](/components/toast-host#not-in-this-version) |
| Charts zoom with the wheel and keys, not by pinching | [Charts](/guide/advanced-controls#charts) |

### Pickers

| Gap | Where |
| --- | --- |
| Date and time wheels open in a popup on a phone, not in a sheet | [`DateTimeField`](/components/date-time-field#not-in-this-version), [`TimeField`](/components/time-field#not-in-this-version) |
| No RGB or HSL number fields, eyedropper or recent colors | [`ColorPicker`](/components/color-picker#not-in-this-version) |
| No fine adjustment, and no second thumb | [`Dial`](/components/dial) |

## What comes next

In this order:

1. **Safe areas on phones.** Nothing keeps clear of a notch, a home indicator or the screen keyboard yet.
   `TopAppBar`, `BottomNavigation`, `Sheet`, snackbars and `ToastHost` sit at the edges of the screen and need it most.
   Give a control at the bottom a margin for now.
2. **Shared gestures**, so pages, drawers and sheets can follow the finger without fighting over the scroll.
3. **The published 0.1.0 package.** See [Versioning](/releases/versioning#releasing).
4. **A graph of nodes and edges**, with pan, zoom, selection and layouts, once there is a concrete use for one.

## What belongs in the library

A feature belongs in the library when it owns a value, keyboard behavior, selection or layout that every app would
otherwise write again. The rest is composition:

| You need | Build it from |
| --- | --- |
| A button with an icon, a count or a custom label | The button's content and icon slots, with a badge |
| A user menu or an account switcher | An avatar, menu items and an item template |
| A status or an action menu in a table | `DataGridColumn.CellTemplate` and bound commands |
| Filtering or ordering that only your domain has | `DataGrid.Filter`, a column `Comparer`, and `Refresh()` when what they depend on changes |
| A group of settings, or a summary | Card, list rows and dividers |
| Your brand | [Tokens](/guide/theming) and [control themes](/recipes/control-themes) |
| A business rule | [A validation rule of your own](/validation/custom-rules) |

## What will not happen

Some absences are principles rather than gaps.

- **An operating-system switch.** Nothing in the library asks which OS it runs on, and nothing will.
  [The adaptive axis](/guide/adaptive).
- **A literal color in a template.** Every value resolves through a token.
- **A validation schema.** Rules live on controls; rules that belong to a model use
  `INotifyDataErrorInfo`. [Validation](/validation/).
- **A second implementation of what the framework already does.** Where Avalonia has the hard part —
  selection, virtualization, popups, tabs, trees — the control derives from it. [A blog post on why](/blog/derive-dont-rewrite).

## Asking for something

If you need something on this list, or something not on it, the most useful thing to say is what you
were trying to build. A missing model is a much better reason to add a control than a missing
property.
