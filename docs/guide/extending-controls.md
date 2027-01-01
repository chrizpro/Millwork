# Extending controls

There are six ways to change a control. They are listed from the smallest to the largest; start at the top and stop at the
first one that does what you need.

| Way | Use it to | Example |
| --- | --- | --- |
| [Properties and tokens](#change-values) | Change a size, a color or a shape | A pill-shaped button, a green brand color |
| [Content and item templates](#replace-one-region) | Draw one part yourself | An avatar beside each name in a dropdown |
| [Delegates and events](#change-a-decision) | Decide something for one control | Archived customers cannot be chosen |
| [A control theme](#share-an-appearance) | Reuse an appearance, or replace the structure | A quiet button style for settings pages |
| [A subclass](#make-a-reusable-kind) | Reuse a behavior | A `CustomerPicker` that always refuses archived customers |
| [Base classes and models](#build-something-new) | Make a control Millwork does not have | A new kind of chart |

## Change values

A property changes one control:

```xml
<mw:Button Content="Save" Variant="Tonal" Size="Large" Shape="Pill" />
```

A token changes every control in its scope. Put it in the application's resources, or in those of one view:

```xml
<SolidColorBrush x:Key="MillworkBrushPrimary" Color="#FF006C67" />
<CornerRadius x:Key="MillworkRadiusMd">4</CornerRadius>
```

[Theming](/guide/theming) lists the tokens, and [Styling](/guide/styling) explains which scope to choose.

## Replace one region

Content such as a header, an icon or an item can be any control or template. The dropdown below keeps its keyboard support,
popup and phone sheet, and only draws its items differently:

```xml
<mw:Dropdown ItemsSource="{Binding People}" SelectedItem="{Binding Owner}">
    <mw:Dropdown.ItemTemplate>
        <DataTemplate DataType="vm:Person">
            <StackPanel Orientation="Horizontal" Spacing="10">
                <mw:Avatar Initials="{Binding Initials}" Size="Small" />
                <TextBlock Text="{Binding Name}" VerticalAlignment="Center" />
            </StackPanel>
        </DataTemplate>
    </mw:Dropdown.ItemTemplate>
</mw:Dropdown>
```

See [Custom dropdown items](/recipes/custom-items) for the whole recipe.

## Change a decision

Many controls ask your code a question through a delegate property:

```csharp
customerPicker.CanSelectItem = item => item is Customer { IsArchived: false };

grid.Filter = item => ((Order)item).Total > 1000;
```

Events whose name ends in *-ing* come before a change, and can stop it:

```csharp
dialog.Closing += (_, e) =>
{
    if (hasUnsavedChanges && e.Reason is DialogCloseReason.EscapeKey or DialogCloseReason.ScrimPressed)
        e.Cancel = true;
};
```

These apply however the change is made: with the mouse, the keyboard, a finger or a binding. Handling `KeyDown` instead
would cover only the keyboard.

## Share an appearance

A `ControlTheme` based on Millwork's own collects settings under a name:

```xml
<ControlTheme x:Key="QuietAction" TargetType="mw:Button"
              BasedOn="{StaticResource {x:Type mw:Button}}">
  <Setter Property="Variant" Value="Outlined" />
  <Setter Property="Size" Value="Small" />
</ControlTheme>
```

```xml
<mw:Button Content="Reset" Theme="{StaticResource QuietAction}" />
```

The same theme can set `Template` to replace the structure of the control. Then keep the elements whose names start with
`PART_`, because the control looks for them. Each class page lists them under **Template parts**, and each component page
lists the states you can style. See [A reusable local control theme](/recipes/control-themes).

## Make a reusable kind

When several screens need the same behavior, put it in a subclass. Methods named `Can…` make a decision and methods named
`On…` run at a moment:

```csharp
public class CustomerPicker : Dropdown
{
    protected override bool CanCommitSelection(object item) =>
        base.CanCommitSelection(item) && item is Customer { IsArchived: false };
}
```

The subclass keeps the theme of the control. [Derive from a control](/csharp/derive) covers properties, states and styles
of your own, and [Overridable members](/csharp/overridable-members) lists what can be overridden.

## Build something new

Parts of Millwork are made to be reused in controls of your own:

- [Draw your own chart](/csharp/own-chart), with the axes, tooltips and keyboard support already there.
- [Make a field of your own](/csharp/own-field) that has a label and an error, and works with validation.
- [Use the models on their own](/csharp/models): paging, trees, drafts and filters without their controls.

## Property, event or subclass?

| Situation | Choose |
| --- | --- |
| The rule is different on each screen | A delegate or an event |
| The rule needs something only the view model knows | A delegate or an event |
| The same rule is used in several places | A subclass |
| Only the appearance differs | A control theme |

If the only thing left to override is a raw input method such as `OnKeyDown`, a hook is missing. Please open an issue.
