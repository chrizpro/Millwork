# Derive from a control

A subclass gives a control a behavior of your own while it keeps its look, keyboard support, touch presentation and
accessibility. This page builds a `Dropdown` for customers that refuses archived ones.

## Try a property or an event first

A subclass is worth it when several screens need the same behavior. For one screen, the control usually has a property or
an event that does the same thing:

```csharp
picker.CanSelectItem = item => item is Customer { IsArchived: false };
```

| Use | When |
| --- | --- |
| A delegate property such as `CanSelectItem` | One control needs its own rule |
| An event such as `Closing` | The view has to react, or decide with something it knows |
| A subclass | The rule belongs to a *kind* of control that you use in several places |

## Write the subclass

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/CustomerPicker.cs#customer

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/CustomerPicker.cs#picker

`CanCommitSelection` is asked for every change of the selection: a click, a key, a binding or code. When it returns false
the dropdown goes back to the item it had.

- **Override the decision, not the input.** Overriding `OnKeyDown` would stop the keyboard and miss the mouse.
- **Call the base method.** Here it asks `CanSelectItem`, so the delegate property still works on your control.
- **Add settings as styled properties**, so that they can be bound and styled. Use `StyledProperty` as above, not a plain
  C# property.

In XAML it is used like any control:

```xml
<local:CustomerPicker Label="Customer" ItemsSource="{Binding Customers}"
                      SelectedItem="{Binding Customer}"
                      AllowsArchived="{Binding IsReportingView}" />
```

[Overridable members](/csharp/overridable-members) lists every decision you can take over.

## Add a visual state

Set a pseudo-class when a property changes, and let a style decide what it looks like:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/NoteField.cs#note

```xml
<Style Selector="kit|TextArea:nearly-full">
  <Setter Property="Foreground" Value="{DynamicResource KitBrushWarningText}" />
</Style>
```

## How it finds its theme

A class derived from a Kit control uses the theme of that control. You do not need a `ControlTheme` or a
`StyleKeyOverride`.

This also decides which styles apply. A selector matches the *style key*, which is still the Kit control:

| Selector | Matches a `CustomerPicker` |
| --- | --- |
| `kit\|Dropdown` | Yes |
| `local\|CustomerPicker` | No |
| `:is(local\|CustomerPicker)` | No |

To style only your own control, give it a class (`Classes="customer"`) or its own style key:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/CustomerPicker.cs#own-theme

It then needs a theme under that key. Base it on the original:

```xml
<ControlTheme x:Key="{x:Type local:CompactCustomerPicker}"
              TargetType="local:CompactCustomerPicker"
              BasedOn="{StaticResource {x:Type kit:Dropdown}}">
  <Setter Property="Size" Value="Small" />
</ControlTheme>
```

## Work with the template

Override `OnApplyTemplate` to reach a named part, after calling the base method. Each class page lists the parts under
**Template parts**; other elements in the template can change between versions.

## What cannot be derived from

The finished charts (`LineChart`, `BarChart`, `PieChart` and the others) and the models (`DataCollectionModel`,
`HierarchyModel`) are sealed. A new chart starts from a chart base class: see [Draw your own chart](/csharp/own-chart).
A class page shows `sealed` in its declaration.

## Test it

The rule can be tested without showing a window:

```csharp
var picker = new CustomerPicker { ItemsSource = new[] { ada, archived } };

picker.SelectedItem = ada;
picker.SelectedItem = archived;

Assert.Same(ada, picker.SelectedItem);
```

## See also

- [Compose behavior or create a subclass](/recipes/behavior-overrides): the same choice for a dialog that is saving.
- [Extending controls](/guide/extending-controls): all the ways to change a control, from a color to a template.
