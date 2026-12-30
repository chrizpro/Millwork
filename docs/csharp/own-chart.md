# Draw your own chart

The chart base classes supply what every chart needs: values and labels, axes, grid lines, tooltips, keyboard movement
between values, and descriptions for screen readers. A chart of your own supplies the drawing and the position of each
value.

<Figure src="/snapshots/fig-own-chart-light.png" dark="/snapshots/fig-own-chart-dark.png" alt="A lollipop chart with a value axis and weekday labels, and a waffle chart that shares a hundred squares between four values" />

## Choose a base class

| Base class | Gives you | Use it for |
| --- | --- | --- |
| [`ChartBase`](/csharp/chart-base) | `Values`, `CategoryLabels`, the plot area, tooltips, keyboard, `Accent` | A chart without axes |
| [`CartesianChartBase`](/csharp/cartesian-chart-base) | The above, with a value axis, grid lines, reference lines, zoom | One set of values on an axis |
| [`CategoryChartBase`](/csharp/category-chart-base) | The above, with `Series`, a color for each, and support for `ChartLegend` | Several named series |

## A chart with an axis

Each value is a stem with a dot on the end:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/LollipopChart.cs#chart

```xml
<local:LollipopChart Height="220" ShowAxisLabels="True" PlotPadding="36,14,12,28"
                     Values="{Binding Orders}" CategoryLabels="{Binding Days}" />
```

The two parts that matter:

- **`GetDataItems`** says what a person can point at. Tooltips, the arrow keys, `Highlight`, `ItemActivated` and the text
  for screen readers all read it. Drawing from the same items keeps the picture and the tooltips together.
- **`Render`** draws in a fixed order. `base.Render` draws the axis labels and reference lines, `DrawGrid` the lines behind
  the data, and `DrawInteractionOverlay` the ring around the highlighted value, so call that last.

`Plot` is the area for the data, inside `PlotPadding`. `Normalize` turns a value into a fraction of the axis, and takes
`Minimum`, `Maximum` and a logarithmic `ValueAxis` into account.

### Colors

`Primary` is the chart's `Accent`, or the primary color of the theme. For another theme color use
`ResourceBrush("KitBrushSuccess", fallback)`. Both follow a change between light and dark.

### Zoom

A `CartesianChartBase` zooms when `EnableZoom` is on, unless `SupportsZoom` returns false as it does here. To support it,
keep `SupportsZoom` and clip what you draw to the visible area:

```csharp
public class ZoomableChart : CartesianChartBase
{
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        using (context.PushClip(ViewportPlot))
        {
            DrawGrid(context);
            // Draw with Plot, PointAt and Normalize. While zoomed in, Plot is wider than ViewportPlot.
        }
        DrawInteractionOverlay(context);
    }
}
```

## A chart without an axis

This one shares a hundred squares between the values. It overrides `HitTestItem`, because pointing at any square of a
value should find that value, not only the point nearest its center:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/WaffleChart.cs#chart

## Redraw when something changes

`Values`, `CategoryLabels` and the other base properties redraw the chart. List your own styled properties in
`AffectsRender`, as `LollipopChart` does with `HeadSize`. If your chart has its own kind of data, call `OnDataChanged()`
when it is replaced, so that the tooltip closes and the description for screen readers is updated.

## See also

- [Chart data types](/csharp/chart-data)
- [`ChartBase`](/csharp/chart-base), [`CartesianChartBase`](/csharp/cartesian-chart-base) and [`CategoryChartBase`](/csharp/category-chart-base):
  the members marked *protected* are there for your subclass.
