# Millwork

**[Documentation](https://chrizpro.github.io/Millwork/)** · [Components](https://chrizpro.github.io/Millwork/components/) ·
[Demo apps](https://chrizpro.github.io/Millwork/showcase/)

70+ components for [Avalonia](https://avaloniaui.net): form fields and validation, a data grid, charts, dialogs, navigation and
mobile controls. They share one set of design tokens for light and dark, and run on desktop, mobile and in the browser.

![Fairweather, an app built with Millwork](.github/images/fairweather.png)

> [!NOTE]
> **Early release.** The API may change between versions. Desktop is the most tested; mobile is experimental.

## Install

```sh
dotnet add package Millwork
```

You need .NET 10 and Avalonia 11.3. The first version is not on nuget.org yet. Until it is, run `scripts/pack-local.ps1` to build
the package yourself, as described in [Testing a local NuGet package](docs/guide/local-nuget.md).

Add the theme in `App.axaml`, after the theme you already have:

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

The command runs when every field is right. Until then, each field shows its own message, and the first one gets the focus.

## What is in it

| | |
| --- | --- |
| **Forms** | Text, number, date, time, color, code and file fields, dropdown, autocomplete, slider, rating, switch, [validation rules](docs/validation/index.md) |
| **Data** | [Data grid](docs/components/data-grid.md) with sorting, filters, paging and editing, tree grid, lists, pick list, calendar |
| **Charts** | Line, area, bar, pie, scatter, radar, heat map, histogram, box plot, sparkline |
| **Feedback** | Dialog, sheet, alert, toast, tooltip, popover, progress, skeleton |
| **Navigation** | Tabs, steps, breadcrumb, drawer, page stack, bottom navigation, command palette |
| **Tools** | The [Inspector](docs/inspector/index.md), which opens beside your running app and shows why a control looks the way it does |

Start with [Getting started](docs/guide/getting-started.md), or go to the [list of components](docs/components/index.md). Every one has
a page with examples and its API. Fairweather, in the picture above, is an app built from the package.

## What it can look like

![Seven demo apps: a shop, a photo editor, a hiking app, a social network, a drum machine, a pocket money app and a search ranking tool](.github/images/showcase.webp)

Millwork's controls do not all have to look the same. These seven apps are made of them, and all seven
[run in the browser](https://chrizpro.github.io/Millwork/showcase/). Their source is in [showcase](showcase/README.md), with a note on
how each got its look.

## A note from the author

Getting a library of this size properly polished takes a lot of time, and I would hate to do all of that for something nobody
uses. So I am putting Millwork out early, to see whether it is useful to you.

**If you find a bug, tell me.** I aim to look at every report within 48 hours. When I approve one, a bug bot
([Claude](https://claude.com/claude-code), an AI) writes the fix, and I review it before it goes in. That is how one person can keep
up with a library this big, and it means that a clear report can turn into a fix quickly.

**If you like it, let me know that too.** A star is enough. If the project gets stars and interest, I will put more time into it.

## If you cannot wait for a fix

Many problems, above all ones with styling, can be worked around in your own app. Start at the top:

| Try | For example |
| --- | --- |
| **Set a property** on the control | `CornerRadius`, `Padding`, `Background`, or one of the control's own |
| **Change a token** for the whole app or one page | [`MillworkBrushPrimary`](docs/guide/styling.md#change-colors-with-design-tokens) |
| **Style a part inside the control** | [`mw\|Button.roomy /template/ StackPanel#PART_Layout`](docs/guide/styling.md#change-a-part-inside-a-control). It needs a class or a state before `/template/`. |
| **Replace the template** | Copy the control's file from [Themes/Controls](Millwork/Themes/Controls) and change it. Your copy does not get later fixes. |
| **Derive a control** and override what it does | [Extending controls](docs/guide/extending-controls.md) |
| **Build your own package** with the fix | [Testing a local NuGet package](docs/guide/local-nuget.md). The MIT license allows it. |

Charts are harder to change this way, because they are drawn in code. Please report the bug as well, so that it gets fixed for
everybody, and say which workaround you used. The next person can use it too.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) for how to build and test, and how the repository is organized. What is missing on purpose, and
what comes next, is in the [roadmap](docs/releases/roadmap.md).

## License

[MIT](LICENSE). What other people made, such as the fonts and photographs of the demo apps, is listed in
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). Avalonia is a registered trademark of AvaloniaUI OÜ. Millwork is an independent project.
