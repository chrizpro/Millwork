---
title: Tuppence
description: "A demo pocket money app for a phone built with Millwork, with generated banknotes and savings jars."
sidebar: false
aside: false
pageClass: demo-page
prev: false
next: false
---

# Tuppence

Pocket money for one child. The money looks like money: each amount is printed as a banknote, and no two amounts give the same pattern.

<div class="demo-side">
<DemoFrame app="tuppence" />
<div>

## Things to try

- Send some money. The keys are big, and nothing leaves before you slide.
- Put something in a jar and watch the note get printed a little further.
- Do a job, then press Done.
- Tilt the light on the foil strip by moving over the note.

</div>
<DemoFrame app="tuppence" picture="tuppence-2" still />
</div>

## How it got its look

The note is the only thing the app draws itself. Around it are ordinary Millwork controls in the colors of a banknote: mint paper, plum
ink, and magenta for what you can press.

```xml
<Style Selector="mw|Button.act">
    <Setter Property="Background" Value="{DynamicResource MillworkBrushForeground}" />
    <Setter Property="Foreground" Value="White" />
    <Setter Property="Shape" Value="Pill" />
    <Setter Property="Size" Value="Large" />
</Style>
```

- **The number keys** are [Buttons](/components/button) with `Variant="Text"`, a larger font and nothing else.
- **Where it went** is a [MeterGroup](/components/meter-group), and the days until Friday are a round [Progress](/components/progress).
- **Sending** is a [Sheet](/components/sheet) with a [SlideToConfirm](/components/slide-to-confirm) at the end.
- **The jars** use the same note with `Printed` set to how full the jar is.

The whole app is in [`showcase/Tuppence`](https://github.com/chrizpro/Millwork/tree/main/showcase/Tuppence). It uses the `Millwork` package as any other app would.

[All seven apps](/showcase/)
