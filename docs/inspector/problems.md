# Track down a problem

Five common questions, each from the first look to the answer.

## Why is this button disabled?

1. Press <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>C</kbd> and click the button.
2. Filter the properties by `enabled` and compare `IsEnabled` with `IsEffectivelyEnabled`.
3. If only the second is `False`, the button itself is not the cause. Either its command's `CanExecute` says no, or a
   parent is disabled: select the parents in the tree, one at a time.
4. If `IsEnabled` is `False` as well, open **Diagnostics** and choose **Inspect bindings** to see which view-model
   property drives it.
5. Open the **DataContext** tab and check that property. Change the value it depends on and see whether the button
   follows.

If the view model is right and the button does not follow, the view model did not raise `PropertyChanged`, or the
command did not raise `CanExecuteChanged`. The [timeline](./timeline) confirms it: the entry is missing.

To catch a button that becomes disabled now and then, record with
[**Becomes disabled**](./diagnostics#record-until-it-happens).

## Why does my style have no effect?

1. Select the control and open **Styles**. If your selector is not in the list, it does not target this control. Check
   the type, the class name, and that the file is included in the app's styles.
2. If it is listed as **Inactive**, the state in the selector is not on right now. Switch it on with **Force state**.
3. If it is **Active**, select the property in **Properties** and expand **Value sources**. Whatever is marked effective
   is what won. A local value in XAML or in code beats a style.
4. If the property has your value but the control looks the same, the template draws that part with another property.
   Change the tree to **Visual** and select the part itself.

[Styling](/guide/styling) explains which parts and states each control offers.

## Why does nothing happen when I click?

1. Click, then look at the timeline with the **Input** filter. The entry names the control the press reached.
2. If it reached a different control, something lies on top. Select your control and use
   [**Hit-test center**](./diagnostics#test-a-click) to find out what.
3. If it says **Handled**, a control used the press. That is normal for a button or a check box. On a control of your
   own it means that another handler got there first: look at **Handlers & commands** on it and its parents.
4. If there is no entry at all, `IsHitTestVisible` is `False`, or the control has no background to hit. An empty
   `Panel` receives clicks only with a background, for which `Transparent` is enough.

## Why is this text empty?

1. Select the text block and check `Text`.
2. If it has the right value, the text is there and you cannot see it: look at `Foreground`, `Opacity`, and the size
   with **Layout Overlay**.
3. If it is empty, use **Inspect bindings**. A failed part of the path is a wrong name or a wrong `DataContext`.
4. Look at the type below the control's name. If it is not the view model you expected, select the parents to find where
   it changes.

## Why is this in the wrong place?

1. Turn on **Layout Overlay** and select the control. Amber is margin and green is padding.
2. If the blue outline is larger than what you see, the control is stretched. Check `HorizontalAlignment` and
   `VerticalAlignment`.
3. If the space is outside the outline, select the parent. It is the parent's padding, its `Spacing`, or the size of a
   grid row or column.
4. Edit the value in **Properties** until it looks right, then right-click and choose **Copy as XAML attribute**.
