# Inspect controls

Select a control to see its size, its states, its state object and every property it has. Most values can be changed
while the app runs.

## Find a control

**From the app.** Press <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>C</kbd> or **Pick control**, then click it. Popups, menus
and flyouts can be picked as well. <kbd>Esc</kbd> cancels.

**From the tree.** <kbd>Ctrl</kbd>+<kbd>F</kbd> moves to the search box. Type a control type or `#name`; the parents of
each match stay visible, so you can see where it sits. Hovering over a row outlines that control in the app.

**Logical** shows the controls you wrote. **Visual** adds the parts their templates create, which is where to look when
you want to restyle a part of a control.

The list above the search box narrows the tree:

| Filter | Shows |
|---|---|
| All controls | Everything that exists |
| Active | Controls that are attached and visible |
| Inactive | Controls that exist but are hidden or detached |
| Not in view | Control types in your app that no open window uses at the moment |

The tree follows the app. It keeps your selection and open branches when controls come and go.

## Read and change properties

Filter by name, value, or owner, then select a property to edit it. Press <kbd>Enter</kbd> or **Apply**.

| Type | Write it like this |
|---|---|
| Text, numbers, `true` and `false` | As they are, with a point for decimals |
| Enums, including combined flags | `Center`, or `Left, Top` |
| `Thickness`, `CornerRadius` | `1,2,3,4` or `8` |
| Colors and solid brushes | `#FF336699` or `Red` |
| `GridLength`, `Size`, `Point`, `Rect`, `TimeSpan`, `FontFamily` | As in XAML |
| No value | `null` |

An edit keeps the binding or style behind the property. If the binding produces a new value later, that value replaces
your edit. **Undo**, or <kbd>Ctrl</kbd>+<kbd>Z</kbd>, takes back the last one.

When you have found the right value, right-click the property and choose **Copy as XAML attribute**.

## Where a value comes from

Below the list, each property says which kind of value won: local, style, template, inherited, animation or default.
Expand **Value sources** to see the others that were in play, with the selector that set each of them.

This is the quickest answer to "why is my style ignored": a local value beats a style setter, so if the source says
**Local**, look for the attribute in XAML or the line of code that sets it.

## Look at the state behind the view

The **DataContext** tab lists the public properties of the selected control's view model.

<Figure src="/snapshots/inspector-state-light.png" dark="/snapshots/inspector-state-dark.png"
        alt="The DataContext tab showing the customer inside an order view model, with the number of orders ready to edit" />

- **Open**, or a double-click, goes into an object, or into the first 200 items of a collection. The path at the top
  shows where you are and **Back** goes up one level.
- Values with a public setter can be edited. The setter runs, and the view follows if the property reports its change.
- A getter that throws shows its error in place of a value.

## Watch a value

**Pin** keeps a property or a view-model value in the **Pinned** tab while you look at other controls. Every change to
it goes into the timeline with the value before and after.

## Styles and forced states

The **Styles** tab lists the styles and control themes aimed at the selected control, whether each one applies right
now, and what it sets.

<Figure src="/snapshots/inspector-styles-light.png" dark="/snapshots/inspector-styles-dark.png"
        alt="The Styles tab for a button with the pointerover state forced on, listing each selector as active or inactive" />

**Force state** switches on `:pointerover`, `:pressed`, `:focus`, `:focus-visible`, `:checked` or `:selected`, so you
can study a hover style without holding the mouse still. Selecting another control restores what was there.

## See the layout

Turn on **Layout Overlay** to draw the selected control's layout over the app: its bounds in blue, margin in amber and
padding in green.

<Figure src="/snapshots/inspector-overlay-light.png" dark="/snapshots/inspector-overlay-dark.png" :width="460"
        alt="An order card in the app with its margin shaded amber, its bounds outlined in blue and its padding shaded green" />

## Handlers and commands

**Handlers & commands** lists the event handlers attached to the control, with the method, the routing phases, and
whether it also receives events that were already handled. Commands show their binding and their current value.
**Open handler source** goes to the method. Use **Refresh wiring** after your code adds or removes a handler.

Handlers declared on a class rather than on this control are not in the list.

## Copy and capture

Right-click a control in the tree:

| Command | Result |
|---|---|
| Copy selector | `Button#PlaceOrder`, ready for a style, a test or a [live inspection](./agents) |
| Copy type name | The full type name |
| Copy screenshot, Save screenshot… | A PNG of that control alone, at your screen's scaling |
| Go to control class, XAML declaration, DataContext class | [The source in your editor](./source) |
