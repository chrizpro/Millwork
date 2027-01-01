# The showcase

Apps that use Millwork the way a customer would: from the NuGet package, with nothing from this repository's source.

| App | Looks like | What it is |
| --- | --- | --- |
| [Provenance](Provenance) | a website | A department store that sells museum pieces |
| [Downlink](Downlink) | a website | A social network for spacecraft |
| [Frontrunner](Frontrunner) | a website | Search rankings as a horse race |
| [Switchback](Switchback) | a phone | Day walks with maps |
| [Tuppence](Tuppence) | a phone | Pocket money printed like banknotes |
| [Backbeat](Backbeat) | a desktop app | A drum machine |
| [Fixer](Fixer) | a desktop app | A darkroom for photos |
| [Fairweather](Fairweather) and [Mislaid](Mislaid) | desktop apps | Two larger apps, described below |

The first seven are small and share one host, so they can run in one page of the docs site.

```sh
pwsh scripts/pack-local.ps1 -SkipVerification                 # put the package in the local feed, from the repository root
dotnet run --project showcase/Gallery.Desktop -- Fixer
```

`Gallery.slnx` opens them all. Each app has a `Look.axaml` with everything that makes it look like itself, and a `Shell.axaml` with its
pages. In a browser, `npm run docs:showcase` publishes them for the docs site. Backbeat makes its sounds with the browser, so it is silent
on the desktop.

`Gallery.Shots` uses an app without a window and takes pictures of it. `npm run docs:showcase-pictures` makes the ones on the site.

The photos are in the public domain or free to use, and are listed in the `CREDITS.md` in each app's `Assets`. The icons are from Lucide.

# Fairweather

A company that makes weather to order. It does nothing useful. It exists to use Millwork the way a
customer would: from the NuGet package, with nothing from this repository's source.

Pick some weather and the sky, the giant word in it and every color in the interface follow. Drag the sun to change
the time of day.

## Run it

```sh
pwsh scripts/pack-local.ps1 -SkipVerification      # put the package in the local feed, from the repository root
dotnet run --project showcase/Fairweather.Desktop
dotnet run --project showcase/Fairweather.Browser
```

After changing Millwork, pack again and run `dotnet restore --force` on the project you start. `Fairweather.slnx` at
the repository root opens all four projects.

`Fairweather.Shots` takes pictures of pages without a window, after real clicks and typing if you ask for them. The
comment at the top of its `Program.cs` lists the steps it knows.

## Where to look

| To see | Open |
| --- | --- |
| The whole Millwork theme recomputed from the sky while the app runs | `Fairweather/Themes/Wardrobe.cs` |
| Millwork controls given a different look, with styles and with whole new templates | `Fairweather/Themes/Look.axaml`, `Costumes.axaml` |
| Controls that inherit from Millwork's and change how they behave | `Fairweather/Controls/Subclassed.cs` |
| A chart Millwork does not have, built on `CartesianChartBase` | `Fairweather/Controls/WindChart.cs` |
| Built-in, asynchronous and home-made validation rules in one form | `Fairweather/Pages/NewOrderDialog.axaml.cs` |
| The sky: one shader, and the same sky on the processor for machines without a GPU | `Fairweather/Sky` |

The fonts, Bagel Fat One and Hanken Grotesk, are under the SIL Open Font License.

# Mislaid

The lost property office of a railway station. It uses what Fairweather leaves out: remote tables, trees, filters, masks, drafts,
date and time fields, zoomable charts and a chip with corners.

```sh
dotnet run --project showcase/Mislaid.Desktop
dotnet run --project showcase/Mislaid.Browser
```

`Mislaid.slnx` opens its four projects. `Mislaid.Walk` uses the app the way a visitor does, with a pointer and a keyboard but without a
window, and says what did not go as it should:

```sh
dotnet run --project showcase/Mislaid.Walk -- check
```

| To see | Open |
| --- | --- |
| Five ways to make a chip rectangular, from one attribute to a control of your own | `Mislaid/Views/BenchView.axaml`, `Mislaid/Controls/ShapedChip.cs` |
| A table whose rows, sorting, filters and saving go through a service that can fail | `Mislaid/Views/ShelvesView.axaml.cs`, `Mislaid/ViewModels/ShelvesViewModel.cs` |
| A long form with groups of fields, drafts and rules that depend on each other | `Mislaid/Views/ClaimView.axaml` |
| Dialogs, sheets and popovers that sometimes refuse to close | `Mislaid/Views/OfficeView.axaml.cs` |

The icons are from Lucide; its license is beside the fonts in `Mislaid/Assets`.
