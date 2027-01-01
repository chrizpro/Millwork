---
title: Frontrunner
description: "A demo search ranking tool built with Millwork, with a custom chart, data grids and a site check."
sidebar: false
aside: false
pageClass: demo-page
prev: false
next: false
---

# Frontrunner

A tool for people who want their shop to be found. It shows twelve weeks of search rankings as a horse race. The shops are made up, and so are the numbers.

<DemoFrame app="frontrunner" />

## Things to try

- Press “Run it again”, or drag the slider to go back to any week.
- Point at the race, or press Tab until you are on it and use the arrow keys.
- Open Keywords, sort a column, and open a row to see who else wants that word.
- Open Site check, open a fence and tick it off. The score goes up.

## How it got its look

The race is a chart that Millwork does not have. It is built on the class that Millwork's own charts are built on, so pointing,
the keyboard, the tooltip and what a screen reader hears were there from the start. [Draw your own chart](/csharp/own-chart) shows how that works.

```csharp
public sealed class Race : CartesianChartBase
{
    protected override double EffectiveMinimum => 1;
    protected override string FormatValue(double value) => $"Place {value:0}";
}
```

- **The jackets** are drawn from a pattern and two colors, and each shop wears its own on every page. Nobody has to read a legend.
- **The keyword table** is a [DataGrid](/components/data-grid) whose cells hold other controls: a [Sparkline](/components/sparkline), an arrow, a small [Progress](/components/progress) bar.
- **When Google came by** is a [HeatMap](/components/heat-map) with a week of hours in it.
- **The green** is only where the race is. In the white pages below it, what you can press is blue.

<div class="demo-pair">
<DemoFrame app="frontrunner" picture="frontrunner-2" still />
</div>

The whole app is in [`showcase/Frontrunner`](https://github.com/chrizpro/Millwork/tree/main/showcase/Frontrunner). It uses the `Millwork` package as any other app would.

[All seven apps](/showcase/)
