---
title: Switchback
description: "A demo hiking app for a phone built with Millwork, with drawn contour maps, a height profile and a walk that runs."
sidebar: false
aside: false
pageClass: demo-page
prev: false
next: false
---

# Switchback

An app for day walks. The trails are made up. The land they cross is worked out by the app: one set of hills gives the contour lines, the shading and the height of the path, so they always agree.

<div class="demo-side">
<DemoFrame app="switchback" />
<div>

## Things to try

- Open a walk and drag a finger along its height. The dot on the map goes with you.
- Tick off what is in your pack.
- Slide to set off. A whole day passes in about half a minute.
- Rest a while on the way, then keep the walk when it is done.

</div>
<DemoFrame app="switchback" picture="switchback-2" still />
</div>

## How it got its look

Millwork's phone controls do the work here, in the green and yellow of painted trail marks.

```xml
<Style Selector="mw|SegmentedControl.onspruce mw|SegmentedControlItem:selected">
    <Setter Property="Background" Value="#F4C430" />
    <Setter Property="Foreground" Value="#12372A" />
</Style>
```

- **The height of the walk** is an [AreaChart](/components/area-chart) without axes. It says which point is under the finger, and the map puts the dot there.
- **What is on the way** is a [Timeline](/components/timeline), and the walks you have done are a [BarChart](/components/bar-chart).
- **Setting off** is a [SlideToConfirm](/components/slide-to-confirm). It cannot happen in a pocket.
- **The last page of a walk** is a [Sheet](/components/sheet) that cannot be swiped away before you decide to keep it.
- **The map, the contour lines behind the title and the painted marks** are drawn by the app.

The whole app is in [`showcase/Switchback`](https://github.com/chrizpro/Millwork/tree/main/showcase/Switchback). It uses the `Millwork` package as any other app would.

[All seven apps](/showcase/)
