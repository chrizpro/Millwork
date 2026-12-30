# Millwork.Themes Namespace

Contains the Millwork theme, which you add to the application styles.

## Classes

| Name | Description |
| --- | --- |
| [MillworkTheme](/csharp/millwork-theme) | The Millwork theme. Add it to your application's styles, after whichever base theme styles the built-in Avalonia controls: `<Application.Styles> <FluentTheme /> <mw:MillworkTheme /> </Application.Styles>` This brings in the design tokens and the control themes for every control in the library. Override any token by declaring a resource with the same key in your own application resources. |
