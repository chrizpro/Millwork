# Getting started

Install one package, add one line to your app's styles, and use the controls beside the ones you already have.

## Install

```sh
dotnet add package Millwork
```

You need .NET 10 and Avalonia 11.3. The first version is not on nuget.org yet. Until it is, build the package yourself
as described in [Testing a local NuGet package](/guide/local-nuget).

## Register the theme

Add `MillworkTheme` in `App.axaml`, **after** the theme that styles Avalonia's own controls:

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:mw="urn:millwork"
             x:Class="MyApp.App">
    <Application.Styles>
        <FluentTheme />
        <mw:MillworkTheme />
    </Application.Styles>
</Application>
```

Millwork styles its own controls and leaves everything else to your theme, so nothing in an existing app changes. Keep
the base theme: scroll bars, text boxes and popups inside Millwork's controls use it.

## Build your first screen

One XAML namespace covers every control in the library. This is a whole window:

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:mw="urn:millwork"
        x:Class="MyApp.MainWindow"
        Title="Report settings" Width="420" Height="420"
        Background="{DynamicResource MillworkBrushSurface}">
    <mw:Card Margin="24" Title="Report settings" Subtitle="Sent every Monday">
        <StackPanel Spacing="16">
            <mw:TextField Label="Report name" Text="{Binding Name}"
                          mw:Validation.Rule="required|max:40" />

            <mw:Dropdown Label="Environment"
                         PlaceholderText="Choose one"
                         ItemsSource="{Binding Environments}"
                         SelectedItem="{Binding Environment}"
                         IsClearable="True" />

            <mw:Switch Content="Send by email" IsChecked="{Binding SendByEmail}" />

            <mw:Button Content="Save changes" Command="{Binding SaveCommand}" />
        </StackPanel>
    </mw:Card>
</Window>
```

Everything here is ordinary Avalonia: properties bind, commands enable and disable the button, and your view model does
not need to know about Millwork. An empty name shows its message under the field, because the field has a
[validation rule](/validation/).

Prefer C#? [Code-first setup](/csharp/code-first) builds the same kind of view without XAML.

## Make it yours

Colors, corners and sizes come from named resources. Override one and every control follows, in the light and the dark
theme:

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.ThemeDictionaries>
            <ResourceDictionary x:Key="Light">
                <SolidColorBrush x:Key="MillworkBrushPrimary" Color="#0E7C66" />
            </ResourceDictionary>
            <ResourceDictionary x:Key="Dark">
                <SolidColorBrush x:Key="MillworkBrushPrimary" Color="#4FC3A8" />
            </ResourceDictionary>
        </ResourceDictionary.ThemeDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

[Theming](/guide/theming) lists the resources. [Styling](/guide/styling) covers one control or one screen at a time.

## Find the control you need

| You want to | Start with |
| --- | --- |
| Take input | [`TextField`](/components/text-field), [`Dropdown`](/components/dropdown), [`Autocomplete`](/components/autocomplete), [`Slider`](/components/slider), [`DateTimeField`](/components/date-time-field), [`ColorField`](/components/color-picker) |
| Show data | [`DataGrid`](/components/data-grid), [`Card`](/components/card), [`SectionedList`](/components/sectioned-list), [`TreeGrid`](/components/tree-grid) |
| Move between screens | [`NavigationStack`](/components/navigation-stack), [`NavigationDrawer`](/components/navigation-drawer), [`Tabs`](/components/tabs) |
| Ask or tell people something | [`Dialog`](/components/dialog), [`Sheet`](/components/sheet), [`Alert`](/components/alert), [`ToastHost`](/components/toast-host) |
| Draw numbers | [`LineChart`](/components/line-chart), [`BarChart`](/components/bar-chart), [`PieChart`](/components/pie-chart), [`ComposedChart`](/components/composed-chart) |

[All components](/components/) can be searched, also by the names other libraries use.

## When something does not work

**A control is invisible, or has no style.** `MillworkTheme` is missing from `Application.Styles`, or it is in the styles of
a window that a popup does not belong to. Put it in `App.axaml`.

**The compiler says `Button` is ambiguous.** Some controls share a name with Avalonia's. In XAML the `mw:` prefix keeps
them apart. In C#, name the one you mean:

```csharp
using MillworkButton = Millwork.Controls.Button;
```

**A color does not change with the theme.** Refer to it with `DynamicResource`. `StaticResource` reads it once.

**The controls look larger than expected.** After a touch they grow to finger size, and in a narrow window they use
their phone layout. [The adaptive axis](/guide/adaptive) explains this and how to fix it to one mode.

**A property seems to do nothing.** Open the [Inspector](/inspector/), select the control, and see what set the value.
[Track down a problem](/inspector/problems) goes through the common cases.

## Where to go next

- [Recipes](/recipes/): a settings form, a dialog from a view model, loading and error states.
- [API design](/guide/api-design): how properties, methods and events are divided, so you can guess a name and be right.
- [Extending controls](/guide/extending-controls): change one behavior without copying a control.
- [Platforms](/guide/platforms): what differs on phones and in the browser.
- The [seven demo apps](/showcase/), which run in the browser and say how each got its look.
- The [Fairweather showcase](https://github.com/chrizpro/Millwork/tree/main/showcase): an entire app built
  from the package, with most of the controls and a theme of its own.
