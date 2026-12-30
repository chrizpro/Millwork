# Contributing

Bug reports are the most useful thing you can send. The [bug form](https://github.com/chrizpro/Millwork/issues/new/choose) asks for
what is needed to find the problem: the version, the platform, and the smallest XAML or C# that shows it.

For anything larger than a small fix, open an issue before you write code, so that we agree on it first.

## What a change needs

- A test that fails without it. Tests that use a control the way a person does are in `Millwork.Tests/Usage`.
- No literal colors or sizes in a template. Use the tokens in `Millwork/Themes/Tokens`.
- Nothing that asks which operating system it runs on. Use `MillworkAdaptive`.
- XML comments on public members, in plain English. After changing them, run the tests in `Documentation` with `UPDATE_DOCS=1`.
- A look at the pictures. When a test in `Snapshots` or `DocsFigures` fails, compare the images in `artifacts/golden-failures` before
  you replace the one in `Millwork.Tests/Golden`. The pictures were recorded on Windows, and other systems may draw text slightly
  differently.

By sending a change you agree that it is published under the MIT license.

## Building and testing

```sh
dotnet build Millwork.slnx -c Release
dotnet test                                        # all tests, and regenerates every figure
dotnet run --project Millwork.Playground.Desktop   # the playground
dotnet pack Millwork -c Release                    # the nupkg
```

Figures land in `docs/public/snapshots`; review-only images in `artifacts/snapshots`.

### What the tests actually cover

Not assertions about pixels. They cover the things that break silently:

- **Pure logic**, with no UI at all — every markdown formatting command, including toggling off,
  empty selections and multi-line prefixes.
- **Behavior a screenshot cannot show** — `IsLoading` swallowing activation, a press on a button
  inside a card not activating the card, the dropdown opening a sheet instead of a popup below
  600px, the sheet springing back from a short drag and leaving on a long one (driven by synthetic
  mouse input, end to end).
- **The documentation.** Every type has a page, every documented member exists, and every XAML and C#
  sample loads or compiles. After changing the public API, run the tests in `Documentation` with
  `UPDATE_DOCS=1` to rewrite the generated pages and tables.
- **Regressions with a story.** A vertical slider is asserted to have a track *and* a fill with
  non-zero bounds at all three sizes, because two separate bugs during its build both rendered as
  "a thumb floating in space". The editor's preview is asserted to fit inside its own pane, because
  it once measured against the full width and was then arranged into half of it. The data grid's
  header cells are asserted to share their left edge and width with the cells under them, because
  a header laid out by one panel and rows by another drift apart the moment either rounds
  differently.

## Test as a local NuGet package

Run `.\scripts\pack-local.ps1` in PowerShell to pack the library, register a local NuGet feed,
and verify the desktop playground builds against the package. Add `-RunPlayground` to launch it.
The normal playground workflow continues to use a project reference for quick development.
See [the local NuGet guide](docs/guide/local-nuget.md) for Rider installation, `.csproj` references,
and testing from a separate consumer app.

## Three solutions in this repository

- **`Millwork.slnx`** (or its legacy `Millwork.sln`): develop the library, run the
  tests, and use the documentation playground with project references.
- **`Millwork.Verification.slnx`**: manually verify the actual NuGet package using a separate
  consumer app with desktop, browser, Android, and iOS hosts. Includes one page per component,
  editable property examples, event logging, and property checklists with results for each platform.
- **`Fairweather.slnx`**: a showcase app built only from the NuGet package. It uses most of the
  controls and overrides many of them. See [its README](showcase/README.md).

Run `.\scripts\refresh-verification.ps1 -Run` to build a local package and launch the desktop
consumer. See [the verification solution guide](verification/README.md) for setup, example files,
and the manual testing workflow. Community contributors can use either solution according to
whether they are developing the library or checking package-consumer behavior.

## Repository layout

```
Millwork/                      the library
  Adaptive/                    FormFactor, InputMode, the attached properties
  Controls/                    Button, Card, Dropdown, Slider, Sheet, RichTextEditor, DataGrid,
                               and the navigation, list and input controls a phone screen is built from
  Primitives/                  Skeleton, SelectionSheet, PanTracker
  Text/                        MarkdownSyntax, MarkdownRenderer
  Validation/                  rules, interaction modes, and the attached properties that run them
  Themes/Tokens/               colors, metrics, elevation, motion
  Themes/Controls/             one ControlTheme per control

Millwork.Playground/           the playground application, shared by every head
Millwork.Playground.Desktop/   \
Millwork.Playground.Browser/    |  the four heads
Millwork.Playground.Android/    |
Millwork.Playground.iOS/       /

Millwork.Inspector/            the desktop inspector, a package of its own

Millwork.Tests/                behavior tests and the figure renderer
docs/                          the VitePress site
```

The library never references the playground. The playground references the library by project
reference, so editing a control is immediately visible in it.

## Four ideas the library is built on

### 1. No control template contains a literal color

Every visual value resolves through a named token. Restyling the whole set is a matter of
redefining a handful of resources, not forking a template.

```xml
<ResourceDictionary.ThemeDictionaries>
    <ResourceDictionary x:Key="Light">
        <SolidColorBrush x:Key="MillworkBrushPrimary" Color="#FF0E7C66" />
    </ResourceDictionary>
</ResourceDictionary.ThemeDictionaries>
```

The documentation site's CSS palette is **generated from those same resource dictionaries** by a
test that asks the live theme for each value. The site's colors cannot drift from the library's,
because there is one source and the site is a projection of it.

### 2. Controls adapt on window width and input, never on the operating system

`OperatingSystem.IsAndroid()` is the obvious thing to reach for and it is wrong in more cases than
it is right: a snapped desktop window is 700px wide and wants the compact layout; a Windows tablet
wants 44px targets; a WebAssembly build reports its platform as *the browser* whatever size it is.

So every adaptive control switches on two values instead — `FormFactor` (from the window's width)
and `InputMode` (from the last pointer event). Both are inherited attached properties, so an
application, a test, or the device frame on the documentation site can force either one.

Two things hang off it that are not cosmetic:

- **Hover stops being an affordance.** Every hover style is gated on `:pointer`, so a tap never
  fires one. A hover state that never runs on the device it was meant for is an affordance you
  think you have and do not.
- **Targets clear the touch floor.** `:touch` raises every interactive control to 44px, overriding
  the size ramp — and the slider's *knob itself* grows, not an invisible box behind it.

### 3. Derive from the framework wherever it already has the hard part

`Button`, `Dropdown`, `Slider`, `CheckBox` and `RadioButton` derive from Avalonia's own controls, so commands, selection,
 keyboard navigation, virtualization, snapping and drag handling are the framework's rather than a
reimplementation. `Card` and `Sheet` are new because there was nothing to derive from.

`DataGrid` is the in-between case. Avalonia's own grid ships in a separate package, and this library
references only the core one, so the grid is new — but its rows are a `ListBox`, which is where
selection, keyboard navigation and virtualization come from. Only the columns, the header and the
filter-sort-page view in front of the rows are this library's.

The rich text editor is the clearest case. A true what-you-see editor needs a document model of
formatted runs and a caret that moves through them, and Avalonia has no `RichTextBox`. Storing
**markdown** instead means caret, selection, undo, clipboard, input methods and accessibility all
come from `TextBox`. What you give up is seeing bold as bold while you type it; what you get is a
document that is a `string`. That trade is stated at the top of its documentation page, not buried.

### 4. Every figure is a frame the real controls painted

The images on the site are rendered by the test suite from the actual controls, in both theme
variants, on every run. A figure cannot show something the library no longer does.

Each figure shows **one component**, in the configurations its page talks about: no option panels,
no neighboring controls. They are composed in `DocsFigures` rather than taken from the playground
views, because a playground is the right shape for trying a control and the wrong one for a picture
of it. Drawing them that way found four bugs the playground screenshots had been hiding: charts that
never picked up the theme color, rating stars that did not render, a checkmark that overflowed the
small checkbox, and a snackbar action drawn dark on dark.

This is also how the visual review happens. Rendering to PNG and *looking at the result* caught
things that reading AXAML never would: a busy scrim that did not dim because `Opacity` on a shared
brush does not composite, white-on-red at 4.37:1, a footer divider hanging over nothing, and a
selection sheet that opened showing one list row out of four.

## The documentation site

Static HTML with the Avalonia app embedded only where interaction is the point.

An Avalonia application renders to a `<canvas>`, which means the browser cannot see inside it: text
is not selectable, `Ctrl+F` finds nothing, and screen readers get nothing from the DOM. So the prose,
tables and figures are documents, and only the playgrounds are a canvas.

The site is split into sections, each with its own sidebar: **Guide**, **Components**, **Inspector**, **Validation**
(rules, modes, forms, async, testing and an API reference), **C# API**, **Recipes**, **Release notes**
(per-version notes, changelog, compatibility, versioning, roadmap) and a **Blog**. A blog post is a
markdown file in `docs/blog/` with `title`, `date`, `description` and `tags` frontmatter; the index
and the home page's latest posts are generated from them.

Each component page is **overview → examples → API**, and each example section carries only its own
properties rather than one panel with everything on it. Press **Try it** and the real controls start
running in place, compiled to WebAssembly. **Desktop / Tablet / Phone** runs that same example at
real device dimensions with the touch code path forced.

Only one example runs at a time per page — each live one is a whole WebAssembly runtime, and several
idling behind scrolled-past headings would make the page worse than the figures it replaced.

`docs:playground` versions the otherwise stable Browser bootstrap URLs on every publish. The runtime
assets themselves are fingerprinted, so this prevents a cached older loader from requesting WASM
files replaced by a newer deploy.

Two examples prove a documented claim rather than asserting it: the button's states example counts
command runs, so turning `IsLoading` on visibly stops the count; the card's does the same for
"a button inside the card does not activate the card".

```sh
npm run docs:dev          # the documentation site
npm run docs:playground   # republish the WebAssembly app the site embeds
```
