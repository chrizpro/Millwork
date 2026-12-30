# How the API is organized

The controls follow the same conventions, so what you learn from one applies to the next. They are ordinary Avalonia
controls: everything you know about binding, styles and templates works here.

<div class="millwork-api-path" role="list" aria-label="The five parts of a control's API">
  <div class="millwork-api-path__item" role="listitem"><strong>Properties</strong><span>what a control is or has</span></div>
  <div class="millwork-api-path__item" role="listitem"><strong>Methods</strong><span>do something now</span></div>
  <div class="millwork-api-path__item" role="listitem"><strong>Events</strong><span>what happened, or is about to</span></div>
  <div class="millwork-api-path__item" role="listitem"><strong>Templates</strong><span>what is drawn</span></div>
  <div class="millwork-api-path__item" role="listitem"><strong>Overrides</strong><span>how a subclass decides</span></div>
</div>

## Properties

State that lasts is a property, so it can be bound, styled and animated:

```xml
<mw:Sheet IsOpen="{Binding IsFiltersOpen}" Detent="Half" IsDismissable="True" />
```

A property that a person can change through the control, such as a selection, a value or `IsOpen`, binds two-way unless you
say otherwise. The others bind one-way.

### Names that repeat

| Property | Meaning | On |
| --- | --- | --- |
| `Variant` | How much a control stands out, or how it is drawn | Buttons, chips, cards, badges |
| `Size` | `Small`, `Medium` or `Large` | Most controls |
| `Label`, `HelperText`, `ErrorText` | The text around a field | Every field |
| `IsReadOnly` | The value can be read and copied, not changed | Every field |
| `IsLoading` | Work is in progress | Buttons, cards, dropdowns, grids |
| `Header`, `Footer`, `Icon` and the same name with `Template` | A region you can fill | Containers and items |

## Methods

A method does something at once, and is for code in a view or a test:

```csharp
grid.Refresh();
grid.ScrollIntoView(order);
navigation.Push(new OrderDetailViewModel(order));
toasts.Show("Order saved.", AlertSeverity.Success);
```

- A method that can be refused returns whether it worked: `bool closed = dialog.Close();`
- A method that waits for something returns a `Task`, such as `grid.ReloadAsync()`.
- Methods change properties without replacing a binding on them. After `dialog.Close()`, a two-way binding on `IsOpen` is
  still there and has been updated.

Opening a dialog with `IsOpen`, with `Open()` or with a command gives the same result: the same focus, animation and
events.

## Commands

Controls publish a command where a button in your view would need one. It disables that button by itself:

```xml
<mw:Button Content="Back" Command="{Binding #Stack.BackCommand}" />
```

## Events

| Name | Raised | Can be stopped |
| --- | --- | --- |
| `Opening`, `Closing`, `Expanding` | Before the change | Yes, with `e.Cancel = true` |
| `Opened`, `Closed`, `Expanded` | After the change | No |
| `…Committed`, `Accepted` | When a person has decided on a value | No |

A closing event has a `Reason`, such as `EscapeKey` or `ScrimPressed`, so you can ask about unsaved changes without
handling keys yourself.

`…Changed` and `…Committed` are different. A slider raises its value change for every step of a drag, and
`ValueCommitted` once, at the end. Save or search on the second. The lists of choices, such as `Dropdown` and `Tabs`, also raise
`SelectionCommitted` when your code changes the selection.

## Templates

A region takes a control, or data with a template for it:

```xml
<mw:Card>
    <mw:Card.Header>
        <views:AccountSummary />
    </mw:Card.Header>
</mw:Card>
```

The controls have no fixed look. Behavior is in C#, and the look is in a `ControlTheme` that you can adjust or replace. The
two are connected by named parts and by states such as `:loading`, which are listed on each page.

## Overrides

A subclass can take over a decision (`CanCommitSelection`) or a moment (`OnClosing`) without handling input. See
[Extending controls](/guide/extending-controls) for the alternatives, and [Derive from a control](/csharp/derive) for how.

## Base classes

Controls derive from the Avalonia control they specialize: `TextField` is a `TextBox`, `Dropdown` is a `ComboBox`, and
`Tabs` is a `TabControl`. Code that works with the Avalonia control also works with Millwork's.

This is why there is no `Field` base class. The fields share their properties instead: `TextField.LabelProperty` and
`Dropdown.LabelProperty` are the same property, defined by [`FieldProperties`](/csharp/field-properties). The charts, and
the date and time fields, do have base classes: [`ChartBase`](/csharp/chart-base) and
[`PickerField`](/csharp/picker-field).

## Where to look things up

- A **component page** has the members you are most likely to need, next to examples.
- The **[C# API](/csharp/)** has every member of every class, including the ones that come from Avalonia.
