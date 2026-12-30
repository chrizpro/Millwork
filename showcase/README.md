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
