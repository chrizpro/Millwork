# Millwork

70+ components for [Avalonia](https://avaloniaui.net): form fields and validation, a data grid, charts, dialogs, navigation and
mobile controls. They share one set of design tokens for light and dark, and run on desktop, mobile and in the browser.

**Early release.** The API may change between versions. Desktop is the most tested; mobile is experimental.

## Install

```sh
dotnet add package Millwork
```

You need .NET 10 and Avalonia 11.3. Add the theme in `App.axaml`, after the theme you already have:

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:mw="urn:millwork">
    <Application.Styles>
        <FluentTheme />
        <mw:MillworkTheme />
    </Application.Styles>
</Application>
```

Millwork styles only its own controls, so nothing else in your app changes.

## Use

```xml
<mw:Form Command="{Binding SaveCommand}">
    <StackPanel Spacing="16">
        <mw:TextField Label="Email" Text="{Binding Email}" mw:Validation.Rule="required|email" />
        <mw:Dropdown Label="Plan" ItemsSource="{Binding Plans}" SelectedItem="{Binding Plan}" />
        <mw:Button Content="Save" Command="{Binding $parent[mw:Form].SubmitCommand}" />
    </StackPanel>
</mw:Form>
```

Documentation, source and bug reports: <https://github.com/chrizpro/Millwork>

MIT license. Avalonia is a registered trademark of AvaloniaUI OÜ. Millwork is an independent project.
